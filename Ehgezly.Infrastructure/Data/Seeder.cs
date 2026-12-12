using Ehgezly.Domain.Data;
using Ehgezly.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Infrastructure.Data
{
    public static class Seeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in new[] { RolesName.SuperAdmin, RolesName.Customer, RolesName.BusinessOwner })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
        public static async Task SeedSuperAdminAsync(UserManager<ApplicationUser> userManager , IConfiguration configuration)
        {
            var superAdminEmail = configuration["SeedAdmin:Email"];
            var superAdminPassword = configuration["SeedAdmin:Password"];
            if(await userManager.FindByEmailAsync(superAdminEmail) == null)
            {
                var superAdmin = new ApplicationUser
                {
                    FullName = "Super Admin",
                    Email = superAdminEmail,
                    UserName = "superadmin",
                    PhoneNumber = "0000000000"
                };
                var result = await userManager.CreateAsync(superAdmin, superAdminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(superAdmin, RolesName.SuperAdmin);
                }
            }
        }
    }
}
