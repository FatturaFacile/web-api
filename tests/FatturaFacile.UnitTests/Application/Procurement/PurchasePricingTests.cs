// <copyright file="PurchasePricingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchasePricingTests
{
    private const string ConversionField = "uom_conversion_factor";

    private static readonly decimal[] Cascade = [20m, 10m, 5m];

    [Fact]
    public void NormalizeCascade_NullGivesNoSteps() => Assert.Empty(PurchasePricing.NormalizeCascade(null));

    [Fact]
    public void NormalizeCascade_DropsTheZeroSteps()
    {
        var steps = PurchasePricing.NormalizeCascade([0m, 20m, 0.0m, 10m, 0m]);

        Assert.Equal([20m, 10m], steps);
    }

    [Fact]
    public void NormalizeCascade_RoundsEachStepToFourDecimals()
    {
        var steps = PurchasePricing.NormalizeCascade([10.00005m, 2.5m]);

        Assert.Equal([10.0001m, 2.5m], steps);
    }

    [Fact]
    public void NormalizeCascade_AcceptsTheBounds()
    {
        var steps = PurchasePricing.NormalizeCascade([100m, 0.0001m]);

        Assert.Equal([100m, 0.0001m], steps);
    }

    [Fact]
    public void NormalizeCascade_AcceptsAnEmptyList() => Assert.Empty(PurchasePricing.NormalizeCascade([]));

    [Fact]
    public void NormalizeCascade_RejectsAStepAboveOneHundredOnItsIndex()
    {
        var error = Assert.Throws<RequestValidationException>(() => PurchasePricing.NormalizeCascade([10m, 100.01m]));

        Assert.Equal(["discount_cascade.1"], error.Errors.Keys);
        Assert.Equal(["Discount step 2 must be a percentage between 0 and 100."], error.Errors["discount_cascade.1"]);
    }

    [Fact]
    public void NormalizeCascade_RejectsANegativeStep()
    {
        var error = Assert.Throws<RequestValidationException>(() => PurchasePricing.NormalizeCascade([-1m]));

        Assert.Equal(["discount_cascade.0"], error.Errors.Keys);
    }

    [Fact]
    public void CascadeFactor_ComposesTheSteps() => Assert.Equal(0.684m, PurchasePricing.CascadeFactor(Cascade));

    [Fact]
    public void CascadeFactor_WithoutStepsIsOne() => Assert.Equal(1m, PurchasePricing.CascadeFactor([]));

    [Fact]
    public void CascadeFactor_RejectsNullSteps() => _ = Assert.Throws<ArgumentNullException>(() => PurchasePricing.CascadeFactor(null!));

    [Fact]
    public void CascadeFactor_TruncatesLikeBcmathInsteadOfRounding()
    {
        var factor = PurchasePricing.CascadeFactor([33.3333m, 33.3333m]);

        Assert.Equal(0.4444448888m, factor);
    }

    [Fact]
    public void EffectivePercent_OfTheCascadeIsThirtyOneDotSix() => Assert.Equal(31.6000m, PurchasePricing.EffectivePercent(Cascade));

    [Fact]
    public void EffectivePercent_WithoutStepsIsZero() => Assert.Equal(0m, PurchasePricing.EffectivePercent([]));

    [Fact]
    public void EffectivePercent_RoundsTheTruncatedValueToFourDecimals() => Assert.Equal(55.5555m, PurchasePricing.EffectivePercent([33.3333m, 33.3333m]));

    [Fact]
    public void LineNet_AppliesTheCascadeToTheGrossAmount() => Assert.Equal(684.00m, PurchasePricing.LineNet(10m, 100m, Cascade));

    [Fact]
    public void LineNet_WithoutStepsIsQuantityTimesPrice() => Assert.Equal(25.50m, PurchasePricing.LineNet(2m, 12.75m, []));

    [Fact]
    public void LineNet_RoundsTheMidpointAwayFromZero() => Assert.Equal(0.01m, PurchasePricing.LineNet(1m, 0.005m, []));

    [Fact]
    public void NetUnitPrice_AppliesTheCascadeAndRoundsToFourDecimals()
    {
        Assert.Equal(68.4m, PurchasePricing.NetUnitPrice(100m, Cascade));
        Assert.Equal(0.3333m, PurchasePricing.NetUnitPrice(0.33333m, []));
    }

    [Fact]
    public void Tax_AppliesTheRateAndRoundsToTwoDecimals()
    {
        Assert.Equal(22.00m, PurchasePricing.Tax(100m, 22m));
        Assert.Equal(0.01m, PurchasePricing.Tax(0.05m, 10m));
        Assert.Equal(0m, PurchasePricing.Tax(100m, 0m));
    }

    [Fact]
    public void ConversionFactor_NullDefaultsToOne() => Assert.Equal(1m, PurchasePricing.ConversionFactor(null));

    [Fact]
    public void ConversionFactor_RoundsToSixDecimals()
    {
        Assert.Equal(1.234568m, PurchasePricing.ConversionFactor(1.2345675m));
        Assert.Equal(2.5m, PurchasePricing.ConversionFactor(2.5m));
    }

    [Fact]
    public void ConversionFactor_RejectsZero()
    {
        var error = Assert.Throws<RequestValidationException>(() => PurchasePricing.ConversionFactor(0m));

        Assert.Equal([ConversionField], error.Errors.Keys);
    }

    [Fact]
    public void ConversionFactor_RejectsANegativeFactor()
    {
        var error = Assert.Throws<RequestValidationException>(() => PurchasePricing.ConversionFactor(-2m));

        Assert.Equal([ConversionField], error.Errors.Keys);
    }

    [Fact]
    public void ConversionFactor_RejectsAFactorThatRoundsToZero() => _ = Assert.Throws<RequestValidationException>(() => PurchasePricing.ConversionFactor(0.0000004m));

    [Fact]
    public void ToBase_MultipliesByTheFactor() => Assert.Equal(25m, PurchasePricing.ToBase(10m, 2.5m));

    [Fact]
    public void ToBase_RoundsTheTruncatedProductToFourDecimals()
    {
        Assert.Equal(1.0000m, PurchasePricing.ToBase(3m, 0.3333333m));
        Assert.Equal(1.2346m, PurchasePricing.ToBase(1m, 1.23456m));
    }

    [Fact]
    public void PricePerBaseUnit_DividesByTheFactorAndRoundsToSixDecimals()
    {
        Assert.Equal(3.333333m, PurchasePricing.PricePerBaseUnit(10m, 3m));
        Assert.Equal(6.666667m, PurchasePricing.PricePerBaseUnit(20m, 3m));
        Assert.Equal(4m, PurchasePricing.PricePerBaseUnit(10m, 2.5m));
    }

    [Fact]
    public void ToCompanyCurrency_MultipliesByTheRateAndRoundsToTwoDecimals()
    {
        Assert.Equal(95.00m, PurchasePricing.ToCompanyCurrency(100m, 0.95m));
        Assert.Equal(3.33m, PurchasePricing.ToCompanyCurrency(10m, 0.333333m));
        Assert.Equal(1.01m, PurchasePricing.ToCompanyCurrency(1m, 1.005m));
    }
}
