using Microsoft.Extensions.DependencyInjection;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.Calculators;
using Smartwyre.DeveloperTest.Types;

var services = new ServiceCollection()
    .AddSingleton<IRebateDataStore, RebateDataStore>()
    .AddSingleton<IProductDataStore, ProductDataStore>()
    .AddSingleton<IRebateCalculatorStrategy, FixedCashAmountStrategy>()
    .AddSingleton<IRebateCalculatorStrategy, FixedRateRebateStrategy>()
    .AddSingleton<IRebateCalculatorStrategy, AmountPerUomStrategy>()
    .AddSingleton<IRebateService, RebateService>()
    .BuildServiceProvider();

var rebateService = services.GetRequiredService<IRebateService>();

Console.WriteLine("=== Smartwyre Rebate Calculator ===");
Console.WriteLine("Available Rebates in DB: 'rebate-cash', 'rebate-rate', 'rebate-uom', 'rebate-zero'");
Console.WriteLine("Available Products in DB: 'product-all', 'product-none'");
Console.WriteLine();

var rebateId = Prompt("Rebate identifier");
var productId = Prompt("Product identifier");
var volumeStr = Prompt("Volume (e.g. 5)");

decimal.TryParse(volumeStr, out var volume);

Console.WriteLine();

var result = await rebateService.CalculateAsync(new CalculateRebateRequest
{
    RebateIdentifier = rebateId,
    ProductIdentifier = productId,
    Volume = volume
});

if (result.Success)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("✓ Rebate calculated and stored successfully.");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✗ Rebate calculation failed. Check that the identifiers are valid and the product supports the rebate's incentive type.");
}

Console.ResetColor();

static string Prompt(string label)
{
    Console.Write($"{label}: ");
    return Console.ReadLine() ?? string.Empty;
}
