using Smartwyre.DeveloperTest.Types;
using System.Threading;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Services;

public interface IRebateService
{
    Task<CalculateRebateResult> CalculateAsync(CalculateRebateRequest request, CancellationToken ct = default);
}
