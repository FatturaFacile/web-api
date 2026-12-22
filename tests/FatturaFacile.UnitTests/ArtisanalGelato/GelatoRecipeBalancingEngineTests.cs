// <copyright file="GelatoRecipeBalancingEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.ArtisanalGelato;

/// <summary>
/// Unit tests for <see cref="GelatoRecipeBalancingEngine"/>.
/// </summary>
public sealed class GelatoRecipeBalancingEngineTests
{
    private static readonly Guid MilkId = Guid.NewGuid();
    private static readonly Guid CreamId = Guid.NewGuid();
    private static readonly Guid SucroseId = Guid.NewGuid();
    private static readonly Guid DextroseId = Guid.NewGuid();
    private static readonly Guid SmpId = Guid.NewGuid();

    /// <summary>Computes POD, PAC, fats, SLNG, freezing curve, serving temperature and cost for a dairy cream mix.</summary>
    [Fact]
    public void Analyze_DairyCreamMix_ComputesExpectedMetricsAndCurve()
    {
        var lines = new List<GelatoBalancingLine>
        {
            new(MilkId, 600m, 0.8m, 0m, 3.6m, 0m, 8.6m, 12.2m, 87.8m, 0m, 1.3m),
            new(CreamId, 180m, 0.5m, 0m, 35m, 0m, 5.6m, 40.6m, 59.4m, 0m, 4.2m),
            new(SmpId, 40m, 8m, 0m, 0.8m, 0m, 95m, 96m, null, 0m, 6.5m),
            new(SucroseId, 140m, 100m, 100m, 0m, 0m, 0m, 100m, 0m, 0m, 1.1m),
            new(DextroseId, 40m, 70m, 190m, 0m, 0m, 0m, 92m, 8m, 0m, 2.1m),
        };

        var metrics = GelatoRecipeBalancingEngine.Analyze(
            lines,
            GelatoRecipeCategories.DairyCream,
            new GelatoBalancingOptions(OverrunPercent: 30m, MixDensity: 1.09m, ServingPortionGrams: 80m, TubWeightGrams: 2500m));

        Assert.Equal(1000m, metrics.TotalGrams);
        Assert.Equal(9, metrics.FreezingCurve.Count);
        Assert.Equal(-10, metrics.FreezingCurve[0].TemperatureCelsius);
        Assert.Equal(-18, metrics.FreezingCurve[^1].TemperatureCelsius);
        Assert.True(metrics.Pod is > 160m and < 200m);
        Assert.True(metrics.Pac is > 240m and < 290m);
        Assert.True(metrics.IdealServingTempCelsius is >= -20m and <= -8m);
        Assert.Equal("OPTIMAL", metrics.Evaluation.Overall);
        Assert.True(metrics.Cost.PortionsPerLitreGelato > 0m);
    }

    /// <summary>Non-frozen ganache category returns +18 °C serving temperature.</summary>
    [Fact]
    public void Analyze_GanacheCategory_ReturnsRoomServingTemperature()
    {
        var lines = new List<GelatoBalancingLine>
        {
            new(CreamId, 500m, 0.5m, 0m, 35m, 0m, 5.6m, 40.6m, 59.4m, 0m, 4.2m),
            new(SucroseId, 500m, 100m, 100m, 0m, 0m, 0m, 100m, 0m, 0m, 1.1m),
        };

        var metrics = GelatoRecipeBalancingEngine.Analyze(lines, GelatoRecipeCategories.GanacheChocolate);

        Assert.Equal(18.0m, metrics.IdealServingTempCelsius);
    }

    /// <summary>Exceeding the SLNG safety threshold triggers EXCEEDED lactose risk and SLNG_LACTOSE diagnostic.</summary>
    [Fact]
    public void Analyze_ExcessSlng_TriggersLactoseGuardrail()
    {
        var lines = new List<GelatoBalancingLine>
        {
            new(SmpId, 300m, 8m, 0m, 0.8m, 0m, 95m, 96m, 4m, 0m, 6.5m),
            new(SucroseId, 200m, 100m, 100m, 0m, 0m, 0m, 100m, 0m, 0m, 1.1m),
            new(MilkId, 500m, 0.8m, 0m, 3.6m, 0m, 8.6m, 12.2m, 87.8m, 0m, 1.3m),
        };

        var metrics = GelatoRecipeBalancingEngine.Analyze(lines, GelatoRecipeCategories.DairyCream);

        Assert.Equal("EXCEEDED", metrics.LactoseRisk.Status);
        Assert.Equal("OUT_OF_RANGE", metrics.Evaluation.Indicators["slng"].Status);
        Assert.Equal("SLNG_LACTOSE", metrics.Evaluation.Indicators["slng"].Diagnostic);
    }

    /// <summary>Invalid category, negative weights or zero total weight throw <see cref="BusinessRuleViolationException"/>.</summary>
    [Fact]
    public void Analyze_InvalidInputs_ThrowBusinessRuleViolation()
    {
        var validLine = new GelatoBalancingLine(SucroseId, 100m, 100m, 100m, 0m, 0m, 0m, 100m, 0m, 0m, 1.1m);

        _ = Assert.Throws<BusinessRuleViolationException>(() =>
            GelatoRecipeBalancingEngine.Analyze([validLine], "UNKNOWN_CATEGORY"));

        _ = Assert.Throws<BusinessRuleViolationException>(() =>
            GelatoRecipeBalancingEngine.Analyze([validLine with { Grams = -5m }], GelatoRecipeCategories.DairyCream));

        _ = Assert.Throws<BusinessRuleViolationException>(() =>
            GelatoRecipeBalancingEngine.Analyze([validLine with { Grams = 0m }], GelatoRecipeCategories.DairyCream));
    }
}
