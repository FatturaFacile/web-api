// <copyright file="FxEntryLinesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.FxHedging.Sensitivity;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The stored journal lines and the sensitivity simulation.</summary>
public sealed class FxEntryLinesTests
{
    [Fact]
    public void Lines_SurviveAJsonRoundTrip_AndAreTotalled()
    {
        var lines = new List<FxEntryLine>
        {
            new("derivative_asset", 100.005m, 0m, "Fair value"),
            new("fx_gain", 0m, 100.005m, "Gain"),
        };

        var parsed = FxEntryLines.Parse(FxEntryLines.Serialize(lines));

        Assert.Equal(lines, parsed);
        Assert.Equal(100.01m, FxEntryLines.Total(parsed));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("null")]
    public void Parse_ReturnsNoLines_ForBlankInput(string? json) => Assert.Empty(FxEntryLines.Parse(json));

    [Fact]
    public void Lines_RejectMissingArguments()
    {
        _ = Assert.Throws<ArgumentNullException>(() => FxEntryLines.Serialize(null!));
        _ = Assert.Throws<ArgumentNullException>(() => FxEntryLines.Total(null!));
    }

    [Fact]
    public void Simulation_ShocksOnlyTheRequestedCurrencies_AndRejectsMissingArguments()
    {
        var positions = new Dictionary<string, FxSensitivityPosition>(StringComparer.Ordinal)
        {
            ["USD"] = new(100_000m, 40_000m, 0.9m, 10_000m, 40m),
            ["GBP"] = new(50_000m, 0m, 1.1m, 5_000m, null),
        };
        var shocks = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["USD"] = 10m };

        var (currencies, totals) = FxSensitivityCalculator.Simulate(positions, shocks, 15_000m);

        Assert.Contains("USD", currencies.Keys);
        Assert.Equal(10m, currencies["USD"].ShockPercent);
        Assert.NotNull(totals);
        _ = Assert.Throws<ArgumentNullException>(() => FxSensitivityCalculator.Simulate(null!, shocks, 0m));
        _ = Assert.Throws<ArgumentNullException>(() => FxSensitivityCalculator.Simulate(positions, null!, 0m));
    }
}
