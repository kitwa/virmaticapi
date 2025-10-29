using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class Seed
    {
        public static async Task SeedUsers(UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager, DataContext context)
        {
            if (await userManager.Users.AnyAsync()) return;

            var roles = new List<AppRole>
            {
                new AppRole { Name = "SuperAdmin" },
                new AppRole { Name = "Admin" },
                new AppRole { Name = "Client" },
                new AppRole { Name = "Contractor" }
            };

            foreach (var role in roles)
            {
                await roleManager.CreateAsync(role);
            }

            await context.SaveChangesAsync();

            var admin = new AppUser
            {
                UserName = "admin",
                FirstName = "Admin",
                Email = "admin@virmantic.com",
                Phone = "0813516102"
            };

            var result = await userManager.CreateAsync(admin, "Virmantic2025@");

            if (!result.Succeeded)
            {
                Console.WriteLine(result.Errors);
            }
            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}
