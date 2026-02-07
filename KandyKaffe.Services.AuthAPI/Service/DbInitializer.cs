using KandyKaffe.Services.AuthAPI.Data;
using KandyKaffe.Services.AuthAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KandyKaffe.Services.AuthAPI.Service
{
    public class DbInitializer
    {
        private readonly AppDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DbInitializer(AppDbContext db, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task Initialize()
        {
            try
            {
                // Apply pending migrations
                if (_db.Database.GetPendingMigrations().Any())
                {
                    await _db.Database.MigrateAsync();
                }

                // Create roles if they don't exist
                if (!await _roleManager.RoleExistsAsync("SuperAdmin"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("Customer"));
                }

                // Create super admin user if doesn't exist
                var superAdminEmail = "chalukar.se@gmail.com";
                var superAdminUser = await _userManager.FindByEmailAsync(superAdminEmail);

                if (superAdminUser == null)
                {
                    ApplicationUser superAdmin = new()
                    {
                        UserName = superAdminEmail,
                        Email = superAdminEmail,
                        NormalizedEmail = superAdminEmail.ToUpper(),
                        NormalizedUserName = superAdminEmail.ToUpper(),
                        Name = "Super Admin",
                        PhoneNumber = "1234567890",
                        EmailConfirmed = true
                    };

                    // Create user with password
                    var result = await _userManager.CreateAsync(superAdmin, "Dev@Admin123!");

                    if (result.Succeeded)
                    {
                        // Assign SuperAdmin role
                        await _userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
                        Console.WriteLine("Super Admin account created successfully!");
                        Console.WriteLine($"Email: {superAdminEmail}");
                        Console.WriteLine("Password: Dev@Admin123!");
                    }
                    else
                    {
                        Console.WriteLine("Failed to create Super Admin account:");
                        foreach (var error in result.Errors)
                        {
                            Console.WriteLine($"- {error.Description}");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Super Admin account already exists.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing database: {ex.Message}");
                throw;
            }
        }
    }
}
