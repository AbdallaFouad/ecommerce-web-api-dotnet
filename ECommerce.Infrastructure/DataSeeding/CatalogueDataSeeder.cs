using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.Domain.Entities.Products;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ECommerce.Infrastructure.DataSeeding
{
    public class CatalogueDataSeeder(StoreDbContext _dbContext, ILogger<CatalogueDataSeeder> _logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                    await _dbContext.Database.MigrateAsync();

                //Seeding
                var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");

                await SeedIfEmptyAsync<ProductBrand, int>(seedRoot, "brands.json", ct);
                await SeedIfEmptyAsync<ProductType, int>(seedRoot, "types.json", ct);
                await SeedIfEmptyAsync<Product, int>(seedRoot, "products.json", ct);

                var result = await _dbContext.SaveChangesAsync();
                if (result > 0)
                    _logger.LogInformation($"{result} rows added");
                else
                    _logger.LogInformation($"Database already seeded");
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private async Task SeedIfEmptyAsync<T,TKey>(string rootPath,string fileName, CancellationToken ct) where T : BaseEntity<TKey> 
        {
            if (await _dbContext.Set<T>().AnyAsync())
            {
                _logger.LogInformation("Table already has data.");
                return;
            }
            var filePath = Path.Combine(rootPath, fileName);
            if (!File.Exists(filePath))
            {
                _logger.LogWarning("File does not exist");
                return;
            }

            using var fileSteam = File.OpenRead(filePath);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileSteam, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                
            }, ct);

            if (items?.Any() ?? false) 
            {
                _dbContext.Set<T>().AddRange(items);
            }
                
        
        }

    }
}
