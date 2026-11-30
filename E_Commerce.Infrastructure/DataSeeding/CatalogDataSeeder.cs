using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Products;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace E_Commerce.Infrastructure.DataSeeding
{
    internal class CatalogDataSeeder(StoreDbContext dbContext,ILogger<CatalogDataSeeder>logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct)
        {
            try
            {
                var pendingMigration = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigration.Any())
                    await dbContext.Database.MigrateAsync(ct);

                var seedRoot = Path.Combine(AppContext.BaseDirectory, "SeedData");

                await seedDataIfEmpty<ProductBrand, int>(seedRoot, "brands.json", ct);
                await seedDataIfEmpty<ProductType, int>(seedRoot, "types.json", ct);
                await seedDataIfEmpty<Product, int>(seedRoot, "products.json", ct);

                var result = await dbContext.SaveChangesAsync(ct);
                if (result > 0)

                    logger.LogInformation($"{result} Rows Added");

                else
                    logger.LogInformation("DataBase Already Seeded");


            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An Error Occured While Seeding Data");

            }
        }
        private async Task seedDataIfEmpty<T,TKey>(string rootPath,string fileName,CancellationToken ct)where T: BaseEntity<TKey>
        {
            if (await dbContext.Set<T>().AnyAsync(ct)) {
                logger.LogInformation("Table Already has Data");
                
                return; }

            var filePath = Path.Combine(rootPath, fileName);
            if (!File.Exists(filePath)) {
                logger.LogError($"File {fileName} Is Not Exists");
                return; }

           using var fileStream = File.OpenRead(filePath);

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, jsonOptions, ct);
            if (items?.Any() ?? false)
            {
                dbContext.Set<T>().AddRange(items);
            }
        }
    }
}
