using Microsoft.AspNetCore.Identity;

namespace HomelessResourceManagement.Data
{
    public class IdentityRoleSeeder
    {
        public static async Task SeedRoleAsnyc(
            IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            // Define the roles you want to seed
            string[] roles =
                {
                    "Administrator",
                    "CaseWorker"
                };
            // Seed the roles
            foreach (var role in roles)
            
            {
                // check if the role already exists
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)

                    {
                        // If role creation fails, throw an exception with the error details
                        var errors = string.Join("; ", result.Errors.Select(e => e.Description));

                        throw new InvalidOperationException($"Could not creat role {role}: {errors}");
                    }
                }
            }
        }
    }
}
