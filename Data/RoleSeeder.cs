using Microsoft.AspNetCore.Identity;
using OnlineEduPlatform.Authorization;

namespace OnlineEduPlatform.Data
{
    public static class RoleSeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (var role in new[] {Roles.Teacher, Roles.Student, Roles.Admin })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        public static async Task SeedUsersAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            await CreateUserIfMissingAsync(userManager, "teacher@example.com", "Teacher123!", Roles.Teacher);
            await CreateUserIfMissingAsync(userManager, "student@example.com", "Student123!", Roles.Student);
            await CreateUserIfMissingAsync(userManager, "admin@example.com", "Admin123!", Roles.Admin);
        }

        private static async Task CreateUserIfMissingAsync(
            UserManager<IdentityUser> userManager,
            string email,
            string password,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                    throw new Exception($"Failed to create {email}: " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
