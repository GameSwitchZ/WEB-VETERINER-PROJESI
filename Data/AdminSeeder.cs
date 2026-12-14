

using System;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace VeterinerKlinikTakip.Data
{
    public static class AdminSeeder
    {
        public static async Task SeedAsync(
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            var userManager = serviceProvider
                .GetRequiredService<UserManager<IdentityUser>>();

            string? email = configuration["SeedAdmin:Email"];
            string? password = configuration["SeedAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Admin hesabı için User Secrets bilgileri eksik."
                );
            }

            email = email.Trim();

            var admin = await userManager.FindByEmailAsync(email);

            // Admin hesabı daha önce oluşturulmamışsa oluştur.
            if (admin == null)
            {
                admin = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                // Ödevdeki başlangıç parolasını Identity ile hashle.
                // Bu işlem yalnızca başlangıç Admin hesabı içindir.
                admin.PasswordHash = userManager.PasswordHasher
                    .HashPassword(admin, password);

                var createResult = await userManager.CreateAsync(admin);

                CheckResult(createResult, "Admin hesabı oluşturma");
            }

            // Admin hesabının Member rolünde kalmasını engelle.
            if (await userManager.IsInRoleAsync(
                admin, ApplicationRoles.Member))
            {
                var removeResult = await userManager.RemoveFromRoleAsync(
                    admin, ApplicationRoles.Member);

                CheckResult(removeResult, "Member rolünü kaldırma");
            }

            // Admin rolü yoksa ata.
            if (!await userManager.IsInRoleAsync(
                admin, ApplicationRoles.Admin))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    admin, ApplicationRoles.Admin);

                CheckResult(roleResult, "Admin rolü atama");
            }
        }

        private static void CheckResult(
            IdentityResult result,
            string operation)
        {
            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(error => error.Description)
                );

                throw new InvalidOperationException(
                    $"{operation} başarısız: {errors}"
                );
            }
        }
    }
}
