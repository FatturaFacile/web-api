// <copyright file="GeoPriceCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MultiBranch;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.MultiBranch;

namespace FatturaFacile.UnitTests.Application.MultiBranch;

/// <summary>Unit price and transport surcharge of the geographic price lists.</summary>
public sealed class GeoPriceCalculatorTests
{
    private static readonly IReadOnlyList<GeoWeightTier> Tiers = [new(null, 40m), new(10m, 5m), new(50m, 12m)];

    /// <summary>The markup adjusts the base price and the fixed surcharge is added per line.</summary>
    [Fact]
    public void Compute_AppliesTheMarkupAndTheFixedSurcharge()
    {
        var price = GeoPriceCalculator.Compute(null, 100m, 10m, Terms(GeoSurchargeTypes.Fixed, 7.5m), 3m, 0m);

        Assert.Equal(110m, price.UnitPrice);
        Assert.Equal(330m, price.LineSubtotal);
        Assert.Equal(337.5m, price.LineTotal);
        Assert.Equal(10m, price.MarkupPct);
        Assert.Equal(GeoPriceSources.BasePriceListMarkup, price.Source);
    }

    /// <summary>An item price wins and reports no markup; the percentage surcharge follows the line amount.</summary>
    [Fact]
    public void Compute_PrefersTheItemPrice()
    {
        var price = GeoPriceCalculator.Compute(80m, 100m, 10m, Terms(GeoSurchargeTypes.Percentage, 5m), 2m, 0m);

        Assert.Equal(80m, price.UnitPrice);
        Assert.Equal(0m, price.MarkupPct);
        Assert.Equal(8m, price.TransportSurcharge);
        Assert.Equal(168m, price.LineTotal);
        Assert.Equal(GeoPriceSources.ItemOverride, price.Source);
    }

    /// <summary>A discount of more than the price stops at zero for the unit price.</summary>
    [Fact]
    public void Compute_NeverReturnsANegativeUnitPrice() =>
        Assert.Equal(0m, GeoPriceCalculator.Compute(null, 10m, -100m, Terms(GeoSurchargeTypes.Fixed, 0m), 1m, 0m).UnitPrice);

    /// <summary>Without any price the line cannot be priced.</summary>
    [Fact]
    public void Compute_WithoutPrice_IsRefused() =>
        Assert.Equal("price_not_found", Assert.Throws<EntityNotFoundException>(() => GeoPriceCalculator.Compute(null, null, 0m, Terms(GeoSurchargeTypes.Fixed, 0m), 1m, 0m)).Code);

    /// <summary>The first tier that takes the weight applies; a heavier line takes the last.</summary>
    /// <param name="weight">The weight.</param>
    /// <param name="expected">The surcharge.</param>
    [Theory]
    [InlineData(0, 5)]
    [InlineData(10, 5)]
    [InlineData(10.5, 12)]
    [InlineData(500, 40)]
    public void Surcharge_PicksTheWeightTier(double weight, int expected) =>
        Assert.Equal(expected, GeoPriceCalculator.Surcharge(new GeoSurchargeTerms(GeoSurchargeTypes.PerWeightTier, 0m, Tiers), 100m, Math.Round((decimal)weight, 8, MidpointRounding.ToEven)));

    /// <summary>A closed last tier also takes the heavier lines, and no tier means no surcharge.</summary>
    [Fact]
    public void Surcharge_HandlesClosedAndMissingTiers()
    {
        Assert.Equal(9m, GeoPriceCalculator.Surcharge(new GeoSurchargeTerms(GeoSurchargeTypes.PerWeightTier, 0m, [new(1m, 9m)]), 0m, 2m));
        Assert.Equal(0m, GeoPriceCalculator.Surcharge(Terms(GeoSurchargeTypes.PerWeightTier, 3m), 0m, 2m));
    }

    private static GeoSurchargeTerms Terms(string type, decimal value) => new(type, value, []);
}
