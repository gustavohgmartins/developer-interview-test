using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Calculators;

/// <summary>
/// Contract for a single incentive type's rebate calculation logic.
/// One strategy per <see cref="IncentiveType"/> — keep them focused.
/// </summary>
/// <remarks>
/// To add a new incentive type:
/// <list type="number">
///   <item>Add the value to <see cref="IncentiveType"/> and <see cref="SupportedIncentiveType"/>.</item>
///   <item>Create a class implementing this interface under <c>Services/Calculators</c>.</item>
///   <item>Register it in DI alongside the others.</item>
///   <item><see cref="RebateService"/> picks it up automatically — no changes needed there.</item>
/// </list>
/// </remarks>
public interface IRebateCalculatorStrategy
{
    /// <summary>
    /// Which incentive type this strategy handles.
    /// <see cref="RebateService"/> uses this to build the lookup dictionary at startup.
    /// </summary>
    IncentiveType IncentiveType { get; }

    /// <summary>
    /// Guards the calculation — return <c>false</c> if any precondition isn't met
    /// (missing flag, zero amount, etc.). <see cref="Calculate"/> is only called when this returns <c>true</c>.
    /// </summary>
    bool IsApplicable(Rebate rebate, Product product, CalculateRebateRequest request);

    /// <summary>
    /// Runs the actual rebate calculation. Only ever called after <see cref="IsApplicable"/> returns <c>true</c>,
    /// so you can assume all preconditions are already satisfied here.
    /// </summary>
    decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request);
}
