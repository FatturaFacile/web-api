// <copyright file="GanacheWaterActivityCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.ArtisanalGelato;

/// <summary>
/// Unit tests for <see cref="GanacheWaterActivityCalculator"/>.
/// </summary>
public sealed class GanacheWaterActivityCalculatorTests
{
    /// <summary>Computes Norrish water activity and solute grams for a multi-solute ganache.</summary>
    [Fact]
    public void Calculate_ComputesNorrishWaterActivityAndSolutes()
    {
        var lines = new List<GelatoEngineLine>
        {
            new(Guid.NewGuid(), 400m, 60m, 0m, GelatoSoluteClasses.None),
            new(Guid.NewGuid(), 200m, 0m, 100m, GelatoSoluteClasses.Sucrose),
            new(Guid.NewGuid(), 100m, 20m, 80m, GelatoSoluteClasses.Glucose),
            new(Guid.NewGuid(), 50m, 15m, 85m, GelatoSoluteClasses.Invert),
            new(Guid.NewGuid(), 50m, 30m, 70m, GelatoSoluteClasses.Sorbitol),
        };

        var result = GanacheWaterActivityCalculator.Calculate(lines);

        // 240 + 20 + 7.5 + 15 g of water in 800 g
        Assert.Equal(35.31m, result.WaterPercent);
        Assert.InRange(result.WaterActivity, 0.70m, 0.99m);
        Assert.Equal(200m, result.SoluteGrams[GelatoSoluteClasses.Sucrose]);
        Assert.Equal(80m, result.SoluteGrams[GelatoSoluteClasses.Glucose]);
        Assert.Equal(42.5m, result.SoluteGrams[GelatoSoluteClasses.Invert]);
        Assert.Equal(35m, result.SoluteGrams[GelatoSoluteClasses.Sorbitol]);
    }

    /// <summary>Zero water results in water activity 0 and stable shelf life.</summary>
    [Fact]
    public void Calculate_ZeroWater_ReturnsZeroAwAndStable()
    {
        var lines = new List<GelatoEngineLine>
        {
            new(Guid.NewGuid(), 500m, 0m, 100m, GelatoSoluteClasses.Sucrose),
        };

        var result = GanacheWaterActivityCalculator.Calculate(lines);

        Assert.Equal(0m, result.WaterPercent);
        Assert.Equal(0m, result.WaterActivity);
        Assert.Equal(365, result.ShelfLifeDays);
        Assert.Equal("stable", result.RiskBand);
    }

    /// <summary>Negative weights and zero total weight throw rule violations.</summary>
    [Fact]
    public void Calculate_InvalidWeights_Throws()
    {
        _ = Assert.Throws<BusinessRuleViolationException>(() =>
            GanacheWaterActivityCalculator.Calculate([new GelatoEngineLine(Guid.NewGuid(), -10m, 50m, 0m, GelatoSoluteClasses.None)]));

        _ = Assert.Throws<BusinessRuleViolationException>(() =>
            GanacheWaterActivityCalculator.Calculate([]));
    }

    /// <summary>Verifies all six shelf life risk bands.</summary>
    /// <param name="aw">The water activity.</param>
    /// <param name="expectedDays">Expected shelf life days.</param>
    /// <param name="expectedBand">Expected risk band.</param>
    [Theory]
    [InlineData("0.65", 365, "stable")]
    [InlineData("0.75", 180, "low")]
    [InlineData("0.82", 60, "moderate")]
    [InlineData("0.88", 21, "elevated")]
    [InlineData("0.92", 7, "high")]
    [InlineData("0.97", 3, "critical")]
    public void ShelfLife_MapsAllRiskBands(string aw, int expectedDays, string expectedBand)
    {
        var parsed = decimal.Parse(aw, System.Globalization.CultureInfo.InvariantCulture);
        var (days, band) = GanacheWaterActivityCalculator.ShelfLife(parsed);

        Assert.Equal(expectedDays, days);
        Assert.Equal(expectedBand, band);
    }
}
