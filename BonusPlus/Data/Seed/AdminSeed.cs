using BonusPlus.Common.Constants;
using BonusPlus.Common.Enums;
using BonusPlus.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace BonusPlus.Data.Seed
{
    // Първият администратор при истинско внедряване. Без него няма кой да активира регистриралите се.
    // Имейлът и паролата се задават като променливи на средата FirstAdmin__Email и FirstAdmin__Password,
    // за да не стои парола в кода.
    public static class AdminSeed
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string? email = configuration["FirstAdmin:Email"];
            string? password = configuration["FirstAdmin:Password"];
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return;

            // Ако вече има администратор, настройките не се ползват.
            var administrators = await userManager.GetUsersInRoleAsync(RoleNames.Administrator);
            if (administrators.Count > 0)
                return;

            var admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = "Главен",
                LastName = "Администратор",
                Department = Department.Administration,
                IsActive = true,
            };

            IdentityResult result = await userManager.CreateAsync(admin, password);
            if (!result.Succeeded)
                throw new InvalidOperationException("Първият администратор не беше създаден: "
                    + string.Join(" ", result.Errors.Select(e => e.Description)));

            await userManager.AddToRoleAsync(admin, RoleNames.Administrator);
        }
    }
}
