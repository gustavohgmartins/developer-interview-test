using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public class RebateDataStore : IRebateDataStore
{
    // Simulates an in-memory database table for testing different scenarios
    private static readonly Dictionary<string, Rebate> _database = new(StringComparer.OrdinalIgnoreCase)
    {
        { "rebate-cash", new Rebate { Identifier = "rebate-cash", Incentive = IncentiveType.FixedCashAmount, Amount = 150m } },
        { "rebate-rate", new Rebate { Incentive = IncentiveType.FixedRateRebate, Percentage = 0.2m } },
        { "rebate-uom", new Rebate { Incentive = IncentiveType.AmountPerUom, Amount = 10m } },
        { "rebate-zero", new Rebate { Incentive = IncentiveType.FixedCashAmount, Amount = 0m } } // Will fail IsApplicable
    };

    public Task<Rebate?> GetRebateAsync(string rebateIdentifier, CancellationToken ct = default)
    {
        // real implementation would be (public async):
        // return await _dbContext.Rebates.FirstOrDefaultAsync(r => r.Id == rebateIdentifier, ct);

        _database.TryGetValue(rebateIdentifier, out var rebate);
        return Task.FromResult(rebate);
    }

    public Task StoreCalculationResultAsync(Rebate account, decimal rebateAmount, CancellationToken ct = default)
    {
        // real implementation would be (public async):
        // ...
        // await _dbContext.SaveChangesAsync(ct);
        return Task.CompletedTask;
    }
}
