using Hospital.Models;
using Hospital.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace hospitals.Utilities
{
    public class DbInitializer(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext context) : IDbInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<IdentityRole> _roleManager = roleManager;
        private readonly ApplicationDbContext _context = context;

        public void Initialize()
        {
            try
            {
                if (_context.Database.GetPendingMigrations().Any())
                {
                    _context.Database.Migrate();
                    Console.WriteLine("Migrations applied.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Migration failed: {ex.Message}");
                throw;
            }

            // -------------------------
            // Seed default departments if none exist
            // -------------------------
            if (!_context.Departments.Any())
            {
                _context.Departments.AddRange(
                    new Department { Number = "D001", Description = "General" },
                    new Department { Number = "D002", Description = "Cardiology" },
                    new Department { Number = "D003", Description = "Neurology" }
                );
                _context.SaveChanges();
                Console.WriteLine("Default departments seeded.");
            }

            // -------------------------
            // Ensure roles exist
            // -------------------------
            CreateRoleIfNotExists(WebsiteRoles.WebSite_Admin);
            CreateRoleIfNotExists(WebsiteRoles.WebSite_Patient);
            CreateRoleIfNotExists(WebsiteRoles.WebSite_Doctor);

            // -------------------------
            // Ensure admin user exists
            // -------------------------
            var existingUser = _userManager.FindByEmailAsync("tania@xyz.com").GetAwaiter().GetResult();
            if (existingUser == null)
            {
                var generalDept = _context.Departments.First();

                var newUser = new ApplicationUser
                {
                    UserName = "Tan",
                    Email = "tan@xyz.com",
                    EmailConfirmed = true,
                    DepartmentId = generalDept.Id
                };

                var result = _userManager.CreateAsync(newUser, "Tan@123").GetAwaiter().GetResult();

                if (!result.Succeeded)
                {
                    Console.WriteLine("Failed to create admin user:");
                    foreach (var error in result.Errors)
                        Console.WriteLine($" - {error.Description}");
                    return;
                }

                _userManager.AddToRoleAsync(newUser, WebsiteRoles.WebSite_Admin).GetAwaiter().GetResult();
                Console.WriteLine("Admin user created and assigned to role.");
            }
            else
            {
                Console.WriteLine("Admin user already exists.");
            }
        }

        private void CreateRoleIfNotExists(string roleName)
        {
            if (!_roleManager.RoleExistsAsync(roleName).GetAwaiter().GetResult())
            {
                var result = _roleManager.CreateAsync(new IdentityRole(roleName)).GetAwaiter().GetResult();
                if (result.Succeeded)
                    Console.WriteLine($"Role '{roleName}' created.");
            }
        }
    }
}
