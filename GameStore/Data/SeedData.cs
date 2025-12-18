using GameStore.Models;
using GameStore.Static;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (var roleName in SeedStaticData.Roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }


            var adminUser = await userManager.FindByEmailAsync(SeedStaticData.AdminEmail);
            if (adminUser == null)
            {
                adminUser = SeedStaticData.DefaultAdmin;

                var result = await userManager.CreateAsync(adminUser, SeedStaticData.AdminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            if (!context.Games.Any())
            {
                context.Games.AddRange(SeedStaticData.DefaultGames);
                await context.SaveChangesAsync();
            }
        }
    }
}