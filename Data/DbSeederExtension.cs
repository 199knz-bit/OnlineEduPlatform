using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace OnlineEduPlatform.Data
{
    public static class DbSeederExtension
    {
        public static async Task MigrateDatabaseAsync(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                await db.Database.MigrateAsync();
            }
        }
        public static async Task SeedDatabaseAsync(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            await DbSeeder.SeedAsync(db, userManager);

        }
    }
}
