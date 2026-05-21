using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Calculators;

/// <summary>
/// Calculates rebates for the <see cref="IncentiveType.FixedRateRebate"/> incentive type.
/// The rebate amount is derived from the product price, a percentage defined on the rebate,
/// and the volume purchased.
/// </summary>
public sealed class FixedRateRebateStrategy : IRebateCalculatorStrategy
{
    /// <inheritdoc/>
    public IncentiveType IncentiveType => IncentiveType.FixedRateRebate;

    /// <inheritdoc/>
    /// <remarks>
    /// Preconditions:
    /// <list type="bullet">
    ///   <item>The product must support the <see cref="SupportedIncentiveType.FixedRateRebate"/> flag.</item>
    ///   <item><see cref="Rebate.Percentage"/> must be greater than zero.</item>
    ///   <item><see cref="Product.Price"/> must be greater than zero.</item>
    ///   <item><see cref="CalculateRebateRequest.Volume"/> must be greater than zero.</item>
    /// </list>
    /// </remarks>
    public bool IsApplicable(Rebate rebate, Product product, CalculateRebateRequest request)
        => product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate)
           && rebate.Percentage > 0
           && product.Price > 0
           && request.Volume > 0;

    /// <inheritdoc/>
    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
        => product.Price * rebate.Percentage * request.Volume;
}
