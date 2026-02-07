using KandyKaffe.Services.EmailAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace KandyKaffe.Services.EmailAPI.Data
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
        public DbSet<EmailLogger> emailLoggers { get; set; }

    }
}
