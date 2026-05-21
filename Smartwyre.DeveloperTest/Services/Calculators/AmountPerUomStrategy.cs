using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Calculators;

/// <summary>
/// Calculates rebates for the <see cref="IncentiveType.AmountPerUom"/> incentive type.
/// The rebate amount is a fixed value per unit of measure multiplied by the volume purchased.
/// </summary>
public sealed class AmountPerUomStrategy : IRebateCalculatorStrategy
{
    /// <inheritdoc/>
    public IncentiveType IncentiveType => IncentiveType.AmountPerUom;

    /// <inheritdoc/>
    /// <remarks>
    /// Preconditions:
    /// <list type="bullet">
    ///   <item>The product must support the <see cref="SupportedIncentiveType.AmountPerUom"/> flag.</item>
    ///   <item><see cref="Rebate.Amount"/> must be greater than zero.</item>
    ///   <item><see cref="CalculateRebateRequest.Volume"/> must be greater than zero.</item>
    /// </list>
    /// </remarks>
    public bool IsApplicable(Rebate rebate, Product product, CalculateRebateRequest request)
        => product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom)
           && rebate.Amount > 0
           && request.Volume > 0;

    /// <inheritdoc/>
    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
        => rebate.Amount * request.Volume;
}
