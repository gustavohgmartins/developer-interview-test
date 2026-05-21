using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public class ProductDataStore : IProductDataStore
{
    // Simulates an in-memory database table
    private static readonly Dictionary<string, Product> _database = new(StringComparer.OrdinalIgnoreCase)
    {
        { "product-all", new Product { Price = 100m, SupportedIncentives = SupportedIncentiveType.FixedCashAmount | SupportedIncentiveType.AmountPerUom | SupportedIncentiveType.FixedRateRebate } },
        { "product-none", new Product { Price = 50m, SupportedIncentives = 0 } } // Will fail IsApplicable
    };

    public Task<Product?> GetProductAsync(string productIdentifier, CancellationToken ct = default)
    {
        // real implementation would be (public async):
        // return await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == productIdentifier, ct);

        _database.TryGetValue(productIdentifier, out var product);
        return Task.FromResult(product);
    }
}
