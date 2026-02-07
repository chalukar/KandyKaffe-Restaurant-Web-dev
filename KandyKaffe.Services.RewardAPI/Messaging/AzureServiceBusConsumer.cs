using Azure.Messaging.ServiceBus;
using KandyKaffe.Services.RewardAPI.Message;
using KandyKaffe.Services.RewardAPI.Services;
using Newtonsoft.Json;
using System.Text;

namespace KandyKaffe.Services.RewardAPI.Messaging
{

    public class AzureServiceBusConsumer : IAzureServiceBusConsumer
    {
        private readonly string serviceBusConnectionString;
        private readonly string orderCreatedRewardsSubscription;
        private readonly string orderCreationTopic;
        private readonly IConfiguration _configuration;
        private readonly RewardsService _rewardService;

        private ServiceBusProcessor _rewardProcessor;
     

        public AzureServiceBusConsumer(IConfiguration configuration, RewardsService rewardService)
        {
            _rewardService = rewardService;
            _configuration = configuration;

            serviceBusConnectionString = _configuration.GetValue<string>("ServiceBusConnectionString");

            orderCreationTopic = _configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic");
            orderCreatedRewardsSubscription = _configuration.GetValue<string>("TopicAndQueueNames:OrderCreated_Rewards_Subscription");

            var client = new ServiceBusClient(serviceBusConnectionString);
            _rewardProcessor = client.CreateProcessor(orderCreationTopic, orderCreatedRewardsSubscription);

        }

        public async Task Start()
        {
            _rewardProcessor.ProcessMessageAsync += OnNeworderRewardsRequestReceived;
            _rewardProcessor.ProcessErrorAsync += ErrorHandler;
            await _rewardProcessor.StartProcessingAsync();
        }

        public async Task Stop()
        {
            await _rewardProcessor.StopProcessingAsync();
            await _rewardProcessor.DisposeAsync();

        }

        private async Task OnNeworderRewardsRequestReceived(ProcessMessageEventArgs args)
        {
            var message = args.Message;
            var body = Encoding.UTF8.GetString(message.Body);

            RewardsMessage objMessage = JsonConvert.DeserializeObject<RewardsMessage>(body);
            try
            {
                // log email
                await _rewardService.UpdateRewards(objMessage);
                await args.CompleteMessageAsync(args.Message);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private Task ErrorHandler(ProcessErrorEventArgs args)
        {
            Console.WriteLine(args.Exception.ToString());
            return Task.CompletedTask;
        }

       
    }
     
}

