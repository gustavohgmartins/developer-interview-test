using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services.Calculators;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

/// <summary>
/// Thin orchestrator, picks the right strategy for the incentive type and runs it.
/// No calculation logic lives here.
/// </summary>
/// <remarks>
/// To add a new incentive type, create a strategy class that implements <see cref="IRebateCalculatorStrategy"/>
/// and register it in DI. Nothing here needs to change.
/// </remarks>
public class RebateService : IRebateService
{
    private readonly IRebateDataStore _rebateDataStore;
    private readonly IProductDataStore _productDataStore;
    private readonly Dictionary<IncentiveType, IRebateCalculatorStrategy> _strategies;

    public RebateService(
        IRebateDataStore rebateDataStore,
        IProductDataStore productDataStore,
        IEnumerable<IRebateCalculatorStrategy> strategies)
    {
        _rebateDataStore = rebateDataStore;
        _productDataStore = productDataStore;
        _strategies = strategies.ToDictionary(s => s.IncentiveType);
    }

    public async Task<CalculateRebateResult> CalculateAsync(CalculateRebateRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var rebate = await _rebateDataStore.GetRebateAsync(request.RebateIdentifier, ct);
        if (rebate is null)
            return new CalculateRebateResult { Success = false };

        var product = await _productDataStore.GetProductAsync(request.ProductIdentifier, ct);
        if (product is null)
            return new CalculateRebateResult { Success = false };

        if (!_strategies.TryGetValue(rebate.Incentive, out var strategy))
            return new CalculateRebateResult { Success = false };

        if (!strategy.IsApplicable(rebate, product, request))
            return new CalculateRebateResult { Success = false };

        var rebateAmount = strategy.Calculate(rebate, product, request);

        await _rebateDataStore.StoreCalculationResultAsync(rebate, rebateAmount, ct);

        return new CalculateRebateResult { Success = true };
    }
}
