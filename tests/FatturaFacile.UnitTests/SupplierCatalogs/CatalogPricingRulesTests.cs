// <copyright file="CatalogPricingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierCatalogs;
using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.UnitTests.SupplierCatalogs;

/// <summary>Price, code and comparison rules of the supplier catalog.</summary>
public sealed class CatalogPricingRulesTests
{
    /// <summary>Discounts apply one after the other on the price of one unit.</summary>
    [Fact]
    public void Net_AppliesTheCascadeOnTheUnitPrice() =>
        Assert.Equal(7.2m, CatalogMath.Net(1000m, 100, isNetPrice: false, new DiscountTerms(20m, 10m, 0m, null, null)));

    /// <summary>A net price keeps its value and a fixed price wins.</summary>
    [Fact]
    public void Net_KeepsNetAndFixedPrices()
    {
        Assert.Equal(10m, CatalogMath.Net(10m, 1, isNetPrice: true, new DiscountTerms(50m, 0m, 0m, null, null)));
        Assert.Equal(3.5m, CatalogMath.Net(10m, 1, isNetPrice: false, new DiscountTerms(50m, 0m, 0m, 3.5m, null)));
    }

    /// <summary>The margin or the amount of the sale price is preserved.</summary>
    [Fact]
    public void SalePrice_PreservesMarginOrAmount()
    {
        Assert.Equal(24m, CatalogMath.SalePreservingMargin(10m, 20m, 12m));
        Assert.Equal(22m, CatalogMath.SalePreservingAmount(10m, 20m, 12m));
        Assert.Null(CatalogMath.SalePreservingMargin(10m, 0m, 12m));
        Assert.Equal(50m, CatalogMath.MarginPercent(10m, 20m));
        Assert.Equal(10m, CatalogMath.DeltaPercent(10m, 11m));
        Assert.Equal(100m, CatalogMath.DeltaPercent(0m, 5m));
    }

    /// <summary>GTIN codes are padded and manufacturer codes are compared without separators.</summary>
    /// <param name="raw">The raw code.</param>
    /// <param name="expected">The normalized code.</param>
    [Theory]
    [InlineData("4006381333931", "4006381333931")]
    [InlineData("12345", "00012345")]
    [InlineData("000", null)]
    [InlineData("", null)]
    public void Gtin_Normalizes(string raw, string? expected) => Assert.Equal(expected, Gtin.Normalize(raw));

    /// <summary>The key of a manufacturer code drops separators.</summary>
    [Fact]
    public void Gtin_BuildsTheManufacturerKey() => Assert.Equal("AB12C", Gtin.ManufacturerKey("ab-12 c"));

    /// <summary>The rule of the discount family applies while it is valid.</summary>
    [Fact]
    public void DiscountResolver_UsesTheValidFamilyRule()
    {
        var rule = new SupplierDiscountMatrix
        {
            RuleType = CatalogVocabulary.RuleFamily,
            Code = "CAB",
            Discount1 = 30m,
            ValidUntil = new DateOnly(2027, 6, 30),
            IsActive = true,
        };
        var resolver = new DiscountResolver([rule]);

        Assert.Equal(30m, resolver.Resolve("CAB", null, null, new DateOnly(2027, 1, 1))?.Discount1);
        Assert.Null(resolver.Resolve("CAB", null, null, new DateOnly(2027, 7, 1)));
        Assert.Null(resolver.Resolve("OTHER", null, null, new DateOnly(2027, 1, 1)));
    }

    /// <summary>The minimum order and the order multiple raise the quantity, and the duty raises the landed cost.</summary>
    [Fact]
    public void BestBuy_RaisesTheQuantityAndAddsTheDuty()
    {
        var offer = BestBuyEngine.Evaluate(Offer(Guid.NewGuid(), 2m, moq: 10m, multiple: 8m, duty: 5m, leadTime: 9), 3m, maxLeadTimeDays: 5);

        Assert.Equal(16m, offer.EffectiveQuantity);
        Assert.True(offer.MoqPenalty);
        Assert.True(offer.ExcludedByLeadTime);
        Assert.Equal(32m, offer.TotalNet);
        Assert.Equal(33.6m, offer.TotalLanded);
    }

    /// <summary>Each strategy allocates the lines and reports the saving against one supplier.</summary>
    [Fact]
    public void BestBuy_AllocatesByStrategy()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        ComparisonLineDto Line(string key, decimal a, decimal b) => new(key, null, 1m, null, "manual", [
            BestBuyEngine.Evaluate(Offer(first, a, leadTime: 2), 1m, null),
            BestBuyEngine.Evaluate(Offer(second, b, leadTime: 9), 1m, null),
        ]);

        var result = BestBuyEngine.Allocate([Line("1", 10m, 8m), Line("2", 10m, 14m)], overrides: null);

        Assert.Equal(18m, result[CatalogVocabulary.StrategyLowestCost].TotalNet);
        Assert.Equal(20m, result[CatalogVocabulary.StrategyFastest].TotalNet);
        Assert.Equal(first, result[CatalogVocabulary.StrategySingleSupplier].SupplierId);
        Assert.Equal(2m, result[CatalogVocabulary.StrategyLowestCost].SavingsVsSingle);
        Assert.DoesNotContain(CatalogVocabulary.StrategyManual, result.Keys);
    }

    private static ComparisonOffer Offer(Guid supplier, decimal net, decimal moq = 1m, decimal multiple = 1m, decimal duty = 0m, int? leadTime = null) => new()
    {
        ItemId = Guid.NewGuid(),
        SupplierId = supplier,
        SupplierSku = "SKU",
        Currency = "EUR",
        NetUnit = net,
        ListUnit = net,
        Moq = moq,
        OrderMultiple = multiple,
        DutyRatePercent = duty,
        LeadTimeDays = leadTime,
    };
}
