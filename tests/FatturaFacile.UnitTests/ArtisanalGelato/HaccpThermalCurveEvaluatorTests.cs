// <copyright file="HaccpThermalCurveEvaluatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Lots;
using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;

namespace FatturaFacile.UnitTests.ArtisanalGelato;

/// <summary>
/// Unit tests for <see cref="HaccpThermalCurveEvaluator"/>.
/// </summary>
public sealed class HaccpThermalCurveEvaluatorTests
{
    /// <summary>Empty readings fail with HACCP_NO_READINGS.</summary>
    [Fact]
    public void Evaluate_EmptyReadings_FailsWithNoReadings()
    {
        var result = HaccpThermalCurveEvaluator.Evaluate([]);

        Assert.False(result.Passed);
        Assert.Equal(["HACCP_NO_READINGS"], result.Findings);
        Assert.Null(result.PeakCelsius);
        Assert.Null(result.CoolingMinutes);
    }

    /// <summary>A valid pasteurization, cooling and hardening curve passes.</summary>
    [Fact]
    public void Evaluate_ValidPasteurizationAndHardening_Passes()
    {
        var t0 = new DateTimeOffset(2026, 12, 20, 8, 0, 0, TimeSpan.Zero);
        var readings = new List<GelatoHaccpReadingDto>
        {
            new(t0, 85.5m, GelatoHaccpPhases.Heat),
            new(t0.AddMinutes(90), 3.8m, GelatoHaccpPhases.Cool),
            new(t0.AddMinutes(150), -19.2m, GelatoHaccpPhases.Harden),
        };

        var result = HaccpThermalCurveEvaluator.Evaluate(readings, requiresPasteurization: true);

        Assert.True(result.Passed);
        Assert.Empty(result.Findings);
        Assert.Equal(85.5m, result.PeakCelsius);
        Assert.Equal(90, result.CoolingMinutes);
    }

    /// <summary>Missing pasteurization temperature reports HACCP_PASTEURIZATION_NOT_REACHED.</summary>
    [Fact]
    public void Evaluate_BelowPasteurization_Fails()
    {
        var t0 = new DateTimeOffset(2026, 12, 20, 8, 0, 0, TimeSpan.Zero);
        var result = HaccpThermalCurveEvaluator.Evaluate([new GelatoHaccpReadingDto(t0, 80.0m, GelatoHaccpPhases.Heat)]);

        Assert.False(result.Passed);
        Assert.Contains("HACCP_PASTEURIZATION_NOT_REACHED", result.Findings);
    }

    /// <summary>Missing cold-chain reading after pasteurization reports HACCP_COLD_CHAIN_NOT_REACHED.</summary>
    [Fact]
    public void Evaluate_NoColdChainReading_Fails()
    {
        var t0 = new DateTimeOffset(2026, 12, 20, 8, 0, 0, TimeSpan.Zero);
        var result = HaccpThermalCurveEvaluator.Evaluate(
        [
            new GelatoHaccpReadingDto(t0, 86.0m, GelatoHaccpPhases.Heat),
            new GelatoHaccpReadingDto(t0.AddMinutes(60), 6.0m, GelatoHaccpPhases.Cool),
        ]);

        Assert.False(result.Passed);
        Assert.Contains("HACCP_COLD_CHAIN_NOT_REACHED", result.Findings);
    }

    /// <summary>Cooling taking more than 120 minutes reports HACCP_COOLING_TOO_SLOW.</summary>
    [Fact]
    public void Evaluate_CoolingTooSlow_Fails()
    {
        var t0 = new DateTimeOffset(2026, 12, 20, 8, 0, 0, TimeSpan.Zero);
        var result = HaccpThermalCurveEvaluator.Evaluate(
        [
            new GelatoHaccpReadingDto(t0, 85.0m, GelatoHaccpPhases.Heat),
            new GelatoHaccpReadingDto(t0.AddMinutes(135), 4.0m, GelatoHaccpPhases.Cool),
        ]);

        Assert.False(result.Passed);
        Assert.Contains("HACCP_COOLING_TOO_SLOW", result.Findings);
        Assert.Equal(135, result.CoolingMinutes);
    }

    /// <summary>Hardening above -18 C reports HACCP_HARDENING_NOT_REACHED.</summary>
    [Fact]
    public void Evaluate_HardeningTooWarm_Fails()
    {
        var t0 = new DateTimeOffset(2026, 12, 20, 8, 0, 0, TimeSpan.Zero);
        var result = HaccpThermalCurveEvaluator.Evaluate(
        [
            new GelatoHaccpReadingDto(t0, -15.0m, GelatoHaccpPhases.Harden),
        ],
        requiresPasteurization: false);

        Assert.False(result.Passed);
        Assert.Contains("HACCP_HARDENING_NOT_REACHED", result.Findings);
    }
}
