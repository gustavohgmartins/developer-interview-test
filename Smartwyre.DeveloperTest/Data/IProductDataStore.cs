using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public interface IProductDataStore
{
    /// <summary>Fetch a product by id. Returns null if not found.</summary>
    Task<Product?> GetProductAsync(string productIdentifier, CancellationToken ct = default);
}
