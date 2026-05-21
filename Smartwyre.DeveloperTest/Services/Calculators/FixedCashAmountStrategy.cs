using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Calculators;

/// <summary>
/// Calculates rebates for the <see cref="IncentiveType.FixedCashAmount"/> incentive type.
/// The rebate amount is a fixed monetary value stored directly on the rebate record.
/// </summary>
public sealed class FixedCashAmountStrategy : IRebateCalculatorStrategy
{
    /// <inheritdoc/>
    public IncentiveType IncentiveType => IncentiveType.FixedCashAmount;

    /// <inheritdoc/>
    /// <remarks>
    /// Preconditions:
    /// <list type="bullet">
    ///   <item>The product must support the <see cref="SupportedIncentiveType.FixedCashAmount"/> flag.</item>
    ///   <item><see cref="Rebate.Amount"/> must be greater than zero.</item>
    /// </list>
    /// </remarks>
    public bool IsApplicable(Rebate rebate, Product product, CalculateRebateRequest request)
        => product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount)
           && rebate.Amount > 0;

    /// <inheritdoc/>
    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
        => rebate.Amount;
}
