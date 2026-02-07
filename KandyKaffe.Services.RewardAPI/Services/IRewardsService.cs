using KandyKaffe.Services.RewardAPI.Message;

namespace KandyKaffe.Services.RewardAPI.Services
{
    public interface IRewardsService
    {
        Task UpdateRewards(RewardsMessage rewardsMessage);
    }
}
