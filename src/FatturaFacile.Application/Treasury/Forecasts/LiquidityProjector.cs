// <copyright file="LiquidityProjector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Applies a scenario to the expected flows and builds the daily projection of the cash (Laravel "LiquidityForecastService::project").
/// A scenario shifts the collections later by its delay, pays the suppliers earlier by its acceleration (never before the first day) and
/// scales the expected inflows by its growth factor; the baseline changes nothing.
/// </summary>
public static class LiquidityProjector
{
    /// <summary>
    /// Projects the cash day by day.
    /// </summary>
    /// <param name="scenario">The scenario.</param>
    /// <param name="flows">The expected flows before any scenario.</param>
    /// <param name="opening">The cash on the first day.</param>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <param name="minimumBalance">The minimum balance to watch, if any.</param>
    /// <returns>The projection.</returns>
    public static ForecastProjectionDto Project(LiquidityScenario scenario, IReadOnlyList<LiquidityFlow> flows, decimal opening, DateOnly start, DateOnly end, decimal? minimumBalance)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        ArgumentNullException.ThrowIfNull(flows);
        var days = new SortedDictionary<DateOnly, (decimal Inflow, decimal Outflow)>();
        var bySource = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var totalInflows = 0m;
        var totalOutflows = 0m;
        foreach (var flow in flows)
        {
            var isInflow = string.Equals(flow.Direction, ForecastFlowTypes.Inflow, StringComparison.Ordinal);
            var date = isInflow ? flow.Date.AddDays(scenario.CollectionDelayDays) : Max(flow.Date.AddDays(-scenario.DisbursementAccelerationDays), start);
            if (date > end)
            {
                continue;
            }

            var amount = isInflow ? Round(flow.Amount * scenario.SalesGrowthFactor) : flow.Amount;
            _ = days.TryGetValue(date, out var sums);
            days[date] = isInflow ? (sums.Inflow + amount, sums.Outflow) : (sums.Inflow, sums.Outflow + amount);
            totalInflows += isInflow ? amount : 0m;
            totalOutflows += isInflow ? 0m : amount;
            _ = bySource.TryGetValue(flow.Source, out var net);
            bySource[flow.Source] = net + (isInflow ? amount : -amount);
        }

        var running = opening;
        var lowest = new ForecastLowestBalanceDto(start, Round(opening));
        var firstBelow = minimumBalance is { } floor && opening < floor ? (DateOnly?)start : null;
        var series = new List<ForecastDayDto>(days.Count);
        foreach (var (date, sums) in days)
        {
            running += sums.Inflow - sums.Outflow;
            series.Add(new ForecastDayDto(date, Round(sums.Inflow), Round(sums.Outflow), Round(running)));
            if (running < lowest.Balance)
            {
                lowest = new ForecastLowestBalanceDto(date, Round(running));
            }

            if (firstBelow is null && minimumBalance is { } minimum && running < minimum)
            {
                firstBelow = date;
            }
        }

        return new ForecastProjectionDto(
            scenario.Code,
            scenario.Name,
            new ForecastAssumptionsDto(scenario.CollectionDelayDays, scenario.DisbursementAccelerationDays, scenario.SalesGrowthFactor),
            Round(totalInflows),
            Round(totalOutflows),
            Round(running),
            lowest,
            firstBelow,
            bySource.ToDictionary(pair => pair.Key, pair => Round(pair.Value), StringComparer.Ordinal),
            series);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static DateOnly Max(DateOnly left, DateOnly right) => left >= right ? left : right;
}
