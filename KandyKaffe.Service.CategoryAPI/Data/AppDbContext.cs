
using KandyKaffe.Service.CategoryAPI.Models;
using KandyKaffe.Services.CategoryAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace KandyKaffe.Services.Categoty.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        

        //public DbSet<Category> Categories { get; set; }
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<SubCategory> SubCategories => Set<SubCategory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
           .HasMany(c => c.SubCategories)
           .WithOne(sc => sc.Category)
           .HasForeignKey(sc => sc.CategoryId)
           .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.CategoryName).IsUnique();

            modelBuilder.Entity<SubCategory>()
                .HasIndex(sc => new { sc.CategoryId, sc.SubCategoryName }).IsUnique();
        }


    }
}
