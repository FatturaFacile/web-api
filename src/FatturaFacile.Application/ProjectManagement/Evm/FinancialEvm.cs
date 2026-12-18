// <copyright file="FinancialEvm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Costing;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>
/// The PMI earned value formulas of the profitability module on four decimals: EV = progress x BAC (progress from 0 to 1);
/// CV = EV - AC and SV = EV - PV; CPI = EV / AC and SPI = EV / PV, undefined (null) when the divisor is zero; EAC = BAC / CPI
/// while CPI is positive, else the larger of BAC and AC; with a manual bottom-up ETC, EAC = AC + ETC; ETC = EAC - AC, not
/// below zero; VAC = BAC - EAC; absorption = AC / BAC in percent.
/// </summary>
public static class FinancialEvm
{
    /// <summary>The version of the formulas stored on every snapshot.</summary>
    public const string CalculationVersion = "1.0";

    private const decimal WarnIndex = 0.90m;
    private const decimal CriticalIndex = 0.75m;
    private const decimal WarnAbsorption = 80m;
    private const decimal CriticalAbsorption = 100m;

    /// <summary>Computes the figures.</summary>
    /// <param name="budget">The budget at completion.</param>
    /// <param name="progress">The actual completion, from 0 to 1.</param>
    /// <param name="plannedProgress">The planned completion, from 0 to 1.</param>
    /// <param name="actualCost">The actual cost.</param>
    /// <param name="manualEtc">The manual estimate to complete, when there is one.</param>
    /// <returns>The figures.</returns>
    public static FinancialFigures Compute(decimal budget, decimal progress, decimal plannedProgress, decimal actualCost, decimal? manualEtc)
    {
        var bac = Math.Max(budget, 0m);
        var ac = Math.Max(actualCost, 0m);
        var ev = bac * Ratio(progress);
        var pv = bac * Ratio(plannedProgress);
        decimal? cpi = ac == 0m ? null : ev / ac;
        decimal? spi = pv == 0m ? null : ev / pv;
        decimal eac;
        decimal etc;
        if (manualEtc is { } manual)
        {
            etc = Math.Max(manual, 0m);
            eac = ac + etc;
        }
        else
        {
            eac = cpi is > 0m ? bac / cpi.Value : Math.Max(bac, ac);
            etc = Math.Max(eac - ac, 0m);
        }

        return new FinancialFigures(
            Round(bac),
            Round(pv),
            Round(ev),
            Round(ac),
            Round(ev - ac),
            Round(ev - pv),
            cpi is { } c ? Round(c) : null,
            spi is { } s ? Round(s) : null,
            Round(eac),
            Round(etc),
            Round(bac - eac),
            bac > 0m ? Percent(ac / bac) : null,
            manualEtc is { } kept ? Round(kept) : null);
    }

    /// <summary>Gives the gross margin: the revenue minus the cost; the percentage is null without revenue.</summary>
    /// <param name="revenue">The recognized revenue.</param>
    /// <param name="cost">The actual cost.</param>
    /// <returns>The margin and its percentage.</returns>
    public static (decimal Amount, decimal? Percent) Margin(decimal revenue, decimal cost)
    {
        var margin = revenue - cost;
        return (Round(margin), revenue > 0m ? Percent(margin / revenue) : null);
    }

    /// <summary>Lists the thresholds a node breaches: CPI or SPI below 0.90 and budget absorption above 80 percent.</summary>
    /// <param name="cpi">The cost performance index.</param>
    /// <param name="spi">The schedule performance index.</param>
    /// <param name="absorption">The budget absorption in percent.</param>
    /// <returns>The breaches.</returns>
    public static IReadOnlyList<FinancialBreach> Breaches(decimal? cpi, decimal? spi, decimal? absorption)
    {
        var found = new List<FinancialBreach>();
        AddIndex(found, "cpi", cpi);
        AddIndex(found, "spi", spi);
        if (absorption is { } spent && spent > WarnAbsorption)
        {
            found.Add(new FinancialBreach("absorption", spent, WarnAbsorption, spent >= CriticalAbsorption ? "critical" : "warning"));
        }

        return found;
    }

    /// <summary>Gives the traffic light of an index: green from 1.00, amber from 0.90, red below; undefined counts as green.</summary>
    /// <param name="index">The index.</param>
    /// <returns>green, amber or red.</returns>
    public static string TrafficLight(decimal? index) => index switch
    {
        null => "green",
        >= 1m => "green",
        >= WarnIndex => "amber",
        _ => "red",
    };

    /// <summary>Rounds an amount to four decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>Turns a ratio into a percentage with two decimals.</summary>
    /// <param name="ratio">The ratio.</param>
    /// <returns>The percentage.</returns>
    public static decimal Percent(decimal ratio) => CostFigures.Amount(ratio * 100m);

    private static decimal Ratio(decimal value) => Math.Min(Math.Max(value, 0m), 1m);

    private static void AddIndex(List<FinancialBreach> found, string metric, decimal? value)
    {
        if (value is { } index && index < WarnIndex)
        {
            found.Add(new FinancialBreach(metric, index, WarnIndex, index < CriticalIndex ? "critical" : "warning"));
        }
    }
}
