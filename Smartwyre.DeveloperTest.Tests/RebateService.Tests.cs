using Moq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.Calculators;
using Smartwyre.DeveloperTest.Types;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests;

// ──────────────────────────────────────────────────────────────────────────────
// RebateService orchestration tests (dependencies mocked)
// ──────────────────────────────────────────────────────────────────────────────

public class RebateServiceTests
{
    private readonly Mock<IRebateDataStore> _rebateStoreMock = new();
    private readonly Mock<IProductDataStore> _productStoreMock = new();

    private RebateService BuildService(params IRebateCalculatorStrategy[] strategies)
        => new(_rebateStoreMock.Object, _productStoreMock.Object, strategies);

    // ── Null-guard tests ──────────────────────────────────────────────────────

    [Fact]
    public async Task CalculateAsync_WhenRequestIsNull_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            BuildService().CalculateAsync(null!));
    }

    [Fact]
    public async Task CalculateAsync_WhenRebateNotFound_ReturnsFailure()
    {
        _rebateStoreMock.Setup(s => s.GetRebateAsync(It.IsAny<string>(), default)).ReturnsAsync((Rebate)null!);

        var result = await BuildService().CalculateAsync(new CalculateRebateRequest { RebateIdentifier = "X" });

        Assert.False(result.Success);
    }

    [Fact]
    public async Task CalculateAsync_WhenProductNotFound_ReturnsFailure()
    {
        _rebateStoreMock.Setup(s => s.GetRebateAsync(It.IsAny<string>(), default))
            .ReturnsAsync(new Rebate { Incentive = IncentiveType.FixedCashAmount });
        _productStoreMock.Setup(s => s.GetProductAsync(It.IsAny<string>(), default)).ReturnsAsync((Product)null!);

        var result = await BuildService().CalculateAsync(new CalculateRebateRequest());

        Assert.False(result.Success);
    }

    [Fact]
    public async Task CalculateAsync_WhenNoStrategyMatchesIncentiveType_ReturnsFailure()
    {
        _rebateStoreMock.Setup(s => s.GetRebateAsync(It.IsAny<string>(), default))
            .ReturnsAsync(new Rebate { Incentive = IncentiveType.AmountPerUom });
        _productStoreMock.Setup(s => s.GetProductAsync(It.IsAny<string>(), default)).ReturnsAsync(new Product());

        // No strategies registered — simulate unrecognised incentive type
        var result = await BuildService().CalculateAsync(new CalculateRebateRequest());

        Assert.False(result.Success);
    }

    // ── Strategy applicability test ───────────────────────────────────────────

    [Fact]
    public async Task CalculateAsync_WhenStrategyIsNotApplicable_ReturnsFailure()
    {
        var rebate = new Rebate { Incentive = IncentiveType.FixedCashAmount };
        _rebateStoreMock.Setup(s => s.GetRebateAsync(It.IsAny<string>(), default)).ReturnsAsync(rebate);
        _productStoreMock.Setup(s => s.GetProductAsync(It.IsAny<string>(), default)).ReturnsAsync(new Product());

        var strategyMock = new Mock<IRebateCalculatorStrategy>();
        strategyMock.SetupGet(s => s.IncentiveType).Returns(IncentiveType.FixedCashAmount);
        strategyMock.Setup(s => s.IsApplicable(It.IsAny<Rebate>(), It.IsAny<Product>(), It.IsAny<CalculateRebateRequest>()))
            .Returns(false);

        var result = await BuildService(strategyMock.Object).CalculateAsync(new CalculateRebateRequest());

        Assert.False(result.Success);
        _rebateStoreMock.Verify(s => s.StoreCalculationResultAsync(It.IsAny<Rebate>(), It.IsAny<decimal>(), default), Times.Never);
    }

    [Fact]
    public async Task CalculateAsync_WhenStrategyIsApplicable_StoresResultAndReturnsSuccess()
    {
        var rebate = new Rebate { Incentive = IncentiveType.FixedCashAmount };
        _rebateStoreMock.Setup(s => s.GetRebateAsync(It.IsAny<string>(), default)).ReturnsAsync(rebate);
        _productStoreMock.Setup(s => s.GetProductAsync(It.IsAny<string>(), default)).ReturnsAsync(new Product());

        var strategyMock = new Mock<IRebateCalculatorStrategy>();
        strategyMock.SetupGet(s => s.IncentiveType).Returns(IncentiveType.FixedCashAmount);
        strategyMock.Setup(s => s.IsApplicable(It.IsAny<Rebate>(), It.IsAny<Product>(), It.IsAny<CalculateRebateRequest>()))
            .Returns(true);
        strategyMock.Setup(s => s.Calculate(It.IsAny<Rebate>(), It.IsAny<Product>(), It.IsAny<CalculateRebateRequest>()))
            .Returns(150m);

        var result = await BuildService(strategyMock.Object).CalculateAsync(new CalculateRebateRequest());

        Assert.True(result.Success);
        _rebateStoreMock.Verify(s => s.StoreCalculationResultAsync(rebate, 150m, default), Times.Once);
    }
}

// ──────────────────────────────────────────────────────────────────────────────
// FixedCashAmountStrategy unit tests (pure logic, no mocks needed)
// ──────────────────────────────────────────────────────────────────────────────

public class FixedCashAmountStrategyTests
{
    private readonly FixedCashAmountStrategy _sut = new();
    private readonly CalculateRebateRequest _request = new();

    [Fact]
    public void IncentiveType_IsFixedCashAmount()
        => Assert.Equal(IncentiveType.FixedCashAmount, _sut.IncentiveType);

    [Fact]
    public void IsApplicable_WhenProductFlagMissing_ReturnsFalse()
    {
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedRateRebate };
        var rebate = new Rebate { Amount = 100m };

        Assert.False(_sut.IsApplicable(rebate, product, _request));
    }

    [Fact]
    public void IsApplicable_WhenAmountIsZero_ReturnsFalse()
    {
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };
        var rebate = new Rebate { Amount = 0m };

        Assert.False(_sut.IsApplicable(rebate, product, _request));
    }

    [Fact]
    public void IsApplicable_WhenAllConditionsMet_ReturnsTrue()
    {
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };
        var rebate = new Rebate { Amount = 50m };

        Assert.True(_sut.IsApplicable(rebate, product, _request));
    }

    [Fact]
    public void Calculate_ReturnsRebateAmount()
    {
        var rebate = new Rebate { Amount = 75m };

        Assert.Equal(75m, _sut.Calculate(rebate, new Product(), _request));
    }
}

// ──────────────────────────────────────────────────────────────────────────────
// FixedRateRebateStrategy unit tests
// ──────────────────────────────────────────────────────────────────────────────

public class FixedRateRebateStrategyTests
{
    private readonly FixedRateRebateStrategy _sut = new();

    [Fact]
    public void IncentiveType_IsFixedRateRebate()
        => Assert.Equal(IncentiveType.FixedRateRebate, _sut.IncentiveType);

    [Fact]
    public void IsApplicable_WhenProductFlagMissing_ReturnsFalse()
    {
        var product = new Product { Price = 10m, SupportedIncentives = SupportedIncentiveType.FixedCashAmount };
        var rebate = new Rebate { Percentage = 0.1m };
        var request = new CalculateRebateRequest { Volume = 5m };

        Assert.False(_sut.IsApplicable(rebate, product, request));
    }

    [Fact]
    public void IsApplicable_WhenPercentageIsZero_ReturnsFalse()
    {
        var product = new Product { Price = 10m, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };
        var rebate = new Rebate { Percentage = 0m };
        var request = new CalculateRebateRequest { Volume = 5m };

        Assert.False(_sut.IsApplicable(rebate, product, request));
    }

    [Fact]
    public void IsApplicable_WhenPriceIsZero_ReturnsFalse()
    {
        var product = new Product { Price = 0m, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };
        var rebate = new Rebate { Percentage = 0.1m };
        var request = new CalculateRebateRequest { Volume = 5m };

        Assert.False(_sut.IsApplicable(rebate, product, request));
    }

    [Fact]
    public void IsApplicable_WhenVolumeIsZero_ReturnsFalse()
    {
        var product = new Product { Price = 10m, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };
        var rebate = new Rebate { Percentage = 0.1m };
        var request = new CalculateRebateRequest { Volume = 0m };

        Assert.False(_sut.IsApplicable(rebate, product, request));
    }

    [Fact]
    public void IsApplicable_WhenAllConditionsMet_ReturnsTrue()
    {
        var product = new Product { Price = 10m, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };
        var rebate = new Rebate { Percentage = 0.1m };
        var request = new CalculateRebateRequest { Volume = 5m };

        Assert.True(_sut.IsApplicable(rebate, product, request));
    }

    [Fact]
    public void Calculate_ReturnsPriceTimesPercentageTimesVolume()
    {
        var product = new Product { Price = 10m };
        var rebate = new Rebate { Percentage = 0.2m };
        var request = new CalculateRebateRequest { Volume = 3m };

        // 10 * 0.2 * 3 = 6
        Assert.Equal(6m, _sut.Calculate(rebate, product, request));
    }
}

// ──────────────────────────────────────────────────────────────────────────────
// AmountPerUomStrategy unit tests
// ──────────────────────────────────────────────────────────────────────────────

public class AmountPerUomStrategyTests
{
    private readonly AmountPerUomStrategy _sut = new();

    [Fact]
    public void IncentiveType_IsAmountPerUom()
        => Assert.Equal(IncentiveType.AmountPerUom, _sut.IncentiveType);

    [Fact]
    public void IsApplicable_WhenProductFlagMissing_ReturnsFalse()
    {
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };
        var rebate = new Rebate { Amount = 5m };
        var request = new CalculateRebateRequest { Volume = 10m };

        Assert.False(_sut.IsApplicable(rebate, product, request));
    }

    [Fact]
    public void IsApplicable_WhenAmountIsZero_ReturnsFalse()
    {
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };
        var rebate = new Rebate { Amount = 0m };
        var request = new CalculateRebateRequest { Volume = 10m };

        Assert.False(_sut.IsApplicable(rebate, product, request));
    }

    [Fact]
    public void IsApplicable_WhenVolumeIsZero_ReturnsFalse()
    {
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };
        var rebate = new Rebate { Amount = 5m };
        var request = new CalculateRebateRequest { Volume = 0m };

        Assert.False(_sut.IsApplicable(rebate, product, request));
    }

    [Fact]
    public void IsApplicable_WhenAllConditionsMet_ReturnsTrue()
    {
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };
        var rebate = new Rebate { Amount = 5m };
        var request = new CalculateRebateRequest { Volume = 10m };

        Assert.True(_sut.IsApplicable(rebate, product, request));
    }

    [Fact]
    public void Calculate_ReturnsAmountTimesVolume()
    {
        var rebate = new Rebate { Amount = 4m };
        var request = new CalculateRebateRequest { Volume = 7m };

        // 4 * 7 = 28
        Assert.Equal(28m, _sut.Calculate(rebate, new Product(), request));
    }
}
