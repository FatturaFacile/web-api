// <copyright file="DssVarianceEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Splits the change from a baseline into volume, price, cost, expense and currency effects. The bridges always close.</summary>
public static class DssVarianceEngine
{
    /// <summary>Decomposes the change.</summary>
    /// <param name="baseline">The baseline.</param>
    /// <param name="actual">The actual at baseline exchange rates.</param>
    /// <param name="fxEbitda">The translation effect on EBITDA.</param>
    /// <param name="fxRevenue">The translation effect on revenue.</param>
    /// <returns>The bridges.</returns>
    public static DssDecomposition Decompose(DssVarianceSide baseline, DssVarianceSide actual, decimal fxEbitda, decimal fxRevenue)
    {
        ArgumentNullException.ThrowIfNull(baseline);
        ArgumentNullException.ThrowIfNull(actual);
        var units = actual.Units - baseline.Units;
        var volume = units * (baseline.UnitPrice - baseline.UnitCost);
        var price = (actual.UnitPrice - baseline.UnitPrice) * actual.Units;
        var cost = -(actual.UnitCost - baseline.UnitCost) * actual.Units;
        var opex = -(actual.Opex - baseline.Opex);
        var baseEbitda = (baseline.Units * (baseline.UnitPrice - baseline.UnitCost)) - baseline.Opex;
        var actualEbitda = baseEbitda + volume + price + cost + opex + fxEbitda;
        var revenueVolume = units * baseline.UnitPrice;
        var baseRevenue = baseline.Units * baseline.UnitPrice;
        var actualRevenue = baseRevenue + revenueVolume + price + fxRevenue;

        var summary = new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            ["baseline_ebitda"] = Round(baseEbitda),
            ["actual_ebitda"] = Round(actualEbitda),
            ["delta"] = Round(actualEbitda - baseEbitda),
            ["delta_pct"] = baseEbitda == 0m ? 0m : Math.Round((actualEbitda - baseEbitda) / Math.Abs(baseEbitda) * 100m, 2, MidpointRounding.AwayFromZero),
            ["baseline_revenue"] = Round(baseRevenue),
            ["actual_revenue"] = Round(actualRevenue),
        };

        return new DssDecomposition(
            Bridge(baseEbitda, [("volume", volume), ("price", price), ("cogs", cost), ("opex", opex), ("fx", fxEbitda)], actualEbitda),
            Bridge(baseRevenue, [("volume", revenueVolume), ("price", price), ("fx", fxRevenue)], actualRevenue),
            summary);
    }

    private static List<DssBridgeStepDto> Bridge(decimal start, (string Key, decimal Effect)[] effects, decimal end)
    {
        List<DssBridgeStepDto> steps = [new("baseline", "total", Round(start), Round(start))];
        var running = start;
        foreach (var (key, effect) in effects)
        {
            running += effect;
            steps.Add(new DssBridgeStepDto(key, "delta", Round(effect), Round(running)));
        }

        steps.Add(new DssBridgeStepDto("actual", "total", Round(end), Round(end)));
        return steps;
    }

    private static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);
}
