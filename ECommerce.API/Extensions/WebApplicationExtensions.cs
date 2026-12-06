using ECommerce.Domain.Contracts;
using System.Runtime.CompilerServices;

namespace ECommerce.API.Extensions
{
    public static class WebApplicationExtensions
    {
        public static async Task<WebApplication> SeedAndMigrateAsync(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
                await seeder.SeedDataAsync();
            }
            return app;
        }
    }
}
