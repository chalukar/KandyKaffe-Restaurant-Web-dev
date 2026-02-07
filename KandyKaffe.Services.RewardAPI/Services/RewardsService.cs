
using KandyKaffe.Services.RewardAPI.Data;
using KandyKaffe.Services.RewardAPI.Message;
using KandyKaffe.Services.RewardAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace KandyKaffe.Services.RewardAPI.Services
{
    public class RewardsService : IRewardsService
    {
        private DbContextOptions<AppDbContext> _dbOptions;

        public RewardsService(DbContextOptions<AppDbContext> dbOptions)
        {
            _dbOptions = dbOptions;
        }

        public async Task UpdateRewards(RewardsMessage rewardsMessage)
        {
            try
            {
                Rewards rewards = new()
                {
                    OrderId = rewardsMessage.OrderId,
                    UserId = rewardsMessage.UserId,
                    RewardsActivity = rewardsMessage.RewardsActivity,
                    RewardsDate = DateTime.Now,
                };
                await using var _db = new AppDbContext(_dbOptions);
                await _db.rewards.AddAsync(rewards);
                await _db.SaveChangesAsync();
                
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}
