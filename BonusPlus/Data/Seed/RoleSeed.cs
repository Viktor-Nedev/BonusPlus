using BonusPlus.Common.Constants;
using Microsoft.AspNetCore.Identity;

namespace BonusPlus.Data.Seed
{
    // Създава трите роли, ако още ги няма.
    public static class RoleSeed
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (string roleName in RoleNames.All)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                    await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }
}
