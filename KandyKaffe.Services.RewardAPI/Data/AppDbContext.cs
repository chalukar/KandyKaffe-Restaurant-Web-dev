
using KandyKaffe.Services.RewardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace KandyKaffe.Services.RewardAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Rewards> rewards { get; set; }

    }
}
