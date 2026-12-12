

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace VeterinerKlinikTakip.Data
{
    public static class IdentityRoleSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles =
            {
                ApplicationRoles.Admin,
                ApplicationRoles.Veterinarian,
                ApplicationRoles.Member
            };

            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(roleName)
                    );

                    if (!result.Succeeded)
                    {
                        var errors = string.Join(
                            "; ",
                            result.Errors.Select(error => error.Description)
                        );

                        throw new InvalidOperationException(
                            $"'{roleName}' rolü oluşturulamadı: {errors}"
                        );
                    }
                }
            }
        }
    }
}
