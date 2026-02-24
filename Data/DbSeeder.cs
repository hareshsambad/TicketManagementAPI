using Microsoft.EntityFrameworkCore;
using TicketManagementAPI.Data;
using TicketManagementAPI.Models;
using TicketManagementAPI.Services;

namespace TicketManagementAPI.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context, IAuthService authService)
        {
            if (!await context.Roles.AnyAsync())
            {
                context.Roles.AddRange(
                    new Role { Name = "MANAGER" },
                    new Role { Name = "SUPPORT" },
                    new Role { Name = "USER" }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.Users.AnyAsync(u => u.Email == "admin@helpdesk.com"))
            {
                var managerRole = await context.Roles.FirstAsync(r => r.Name == "MANAGER");
                var admin = new User
                {
                    Name = "Application Admin",
                    Email = "admin@helpdesk.com",
                    Password = authService.HashPassword("Admin@123"),
                    RoleId = managerRole.Id,
                    CreatedAt = DateTime.UtcNow
                };
                context.Users.Add(admin);
                await context.SaveChangesAsync();
            }
        }
    }
}
