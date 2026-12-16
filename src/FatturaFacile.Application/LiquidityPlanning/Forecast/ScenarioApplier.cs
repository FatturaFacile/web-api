// <copyright file="ScenarioApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// Applies the levers of a what-if scenario to the flows of the baseline (Laravel "ScenarioApplier"): later customer collections,
/// scaled inflows and outflows, dearer supplies, capex brought forward or rescaled and an extra financing drawdown. The baseline
/// flows are never modified; the result is a new list.
/// </summary>
public static class ScenarioApplier
{
    /// <summary>Applies the levers.</summary>
    /// <param name="flows">The baseline flows.</param>
    /// <param name="levers">The levers.</param>
    /// <param name="start">The first day of the horizon.</param>
    /// <returns>The flows of the scenario.</returns>
    public static IReadOnlyList<ForecastFlow> Apply(IReadOnlyList<ForecastFlow> flows, Levers levers, DateOnly start)
    {
        ArgumentNullException.ThrowIfNull(flows);
        ArgumentNullException.ThrowIfNull(levers);
        if (levers.IsNeutral)
        {
            return flows;
        }

        List<ForecastFlow> result = [.. flows.SelectMany(flow => Transform(flow, levers, start))];
        if (levers.AdditionalFinancingAmount > 0m)
        {
            var date = levers.AdditionalFinancingDate is { } day && day > start ? day : start;
            result.Add(ForecastFlow.Financing(date, levers.AdditionalFinancingAmount));
        }

        return result;
    }

    private static List<ForecastFlow> Transform(ForecastFlow flow, Levers levers, DateOnly start)
    {
        if (flow.IsCustomerInflow)
        {
            var amount = Scale(flow.Amount, levers.InflowChangePercent);
            if (levers.CollectionDelayDays == 0 || levers.CollectionDelaySharePercent == 0)
            {
                return [flow.WithAmount(amount)];
            }

            var delayed = LiquidityFormat.Round2(amount * levers.CollectionDelaySharePercent / 100m);
            var kept = LiquidityFormat.Round2(amount - delayed);
            List<ForecastFlow> parts = [flow.WithAmount(delayed) with { Date = flow.Date.AddDays(levers.CollectionDelayDays) }];
            if (kept > 0m)
            {
                parts.Add(flow.WithAmount(kept));
            }

            return parts;
        }

        if (flow.IsInflow || flow.IsDebtService)
        {
            return [flow];
        }

        if (flow.IsCapex)
        {
            var moved = flow.Date.AddDays(-levers.CapexAccelerationDays);
            return [flow.WithAmount(Scale(flow.Amount, levers.CapexChangePercent)) with { Date = moved > start ? moved : start }];
        }

        var outflow = Scale(flow.Amount, levers.OutflowChangePercent);
        return [flow.WithAmount(flow.IsSupplierOutflow ? Scale(outflow, levers.RawMaterialIncreasePercent) : outflow)];
    }

    private static decimal Scale(decimal amount, decimal percent) =>
        percent == 0m ? amount : LiquidityFormat.Round2(amount * (1m + (percent / 100m)));
}
