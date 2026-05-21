using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public interface IRebateDataStore
{
    /// <summary>Fetch a rebate by id. Returns null if not found.</summary>
    Task<Rebate?> GetRebateAsync(string rebateIdentifier, CancellationToken ct = default);

    /// <summary>Persist the calculated rebate amount against the rebate record.</summary>
    Task StoreCalculationResultAsync(Rebate rebate, decimal rebateAmount, CancellationToken ct = default);
}
