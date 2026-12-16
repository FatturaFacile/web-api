// <copyright file="ProjectionBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.LiquidityPlanning.Common;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// Turns the flows of the horizon into the rolling cash projection (Laravel "ProjectionBuilder"): a daily series and a weekly series
/// (opening balance, inflows, outflows, net flow and closing balance, split by reliability tier), the summaries of the 30, 60, 90
/// and 180 day horizons and the first day the balance turns negative. Flows dated before the start (overdue) fall on the first day.
/// </summary>
public static class ProjectionBuilder
{
    /// <summary>The length of the horizon in days.</summary>
    public const int MaxDays = 180;

    private const int DaysPerWeek = 7;

    /// <summary>Gets the horizons that are summarised.</summary>
    public static IReadOnlyList<int> Horizons { get; } = [30, 60, 90, 180];

    /// <summary>Builds the projection.</summary>
    /// <param name="opening">The cash on the first day.</param>
    /// <param name="flows">The flows.</param>
    /// <param name="start">The first day.</param>
    /// <param name="days">The length of the horizon.</param>
    /// <returns>The projection.</returns>
    public static Projection Build(decimal opening, IReadOnlyList<ForecastFlow> flows, DateOnly start, int days = MaxDays)
    {
        ArgumentNullException.ThrowIfNull(flows);
        var end = start.AddDays(days);
        var byDay = new Dictionary<(DateOnly Date, string Tier), TierFigures>();
        foreach (var flow in flows)
        {
            var date = flow.Date > start ? flow.Date : start;
            if (date > end)
            {
                continue;
            }

            _ = byDay.TryGetValue((date, flow.Tier), out var sums);
            byDay[(date, flow.Tier)] = sums.Plus(flow.IsInflow ? new TierFigures(flow.Amount, 0m) : new TierFigures(0m, flow.Amount));
        }

        var series = new List<DayFigures>(days + 1);
        var running = LiquidityFormat.Round2(opening);
        var lowest = (Date: start, Balance: running);
        DateOnly? firstNegative = null;
        for (var offset = 0; offset <= days; offset++)
        {
            var date = start.AddDays(offset);
            var tiers = new Dictionary<string, TierFigures>(StringComparer.Ordinal);
            var inflows = 0m;
            var outflows = 0m;
            foreach (var tier in ForecastFlow.Tiers)
            {
                _ = byDay.TryGetValue((date, tier), out var sums);
                var rounded = new TierFigures(LiquidityFormat.Round2(sums.Inflows), LiquidityFormat.Round2(sums.Outflows));
                tiers[tier] = rounded;
                inflows += rounded.Inflows;
                outflows += rounded.Outflows;
            }

            var net = LiquidityFormat.Round2(inflows - outflows);
            running = LiquidityFormat.Round2(running + net);
            series.Add(new DayFigures(date, LiquidityFormat.Round2(inflows), LiquidityFormat.Round2(outflows), net, running, tiers));
            if (running < lowest.Balance)
            {
                lowest = (date, running);
            }

            if (firstNegative is null && running < 0m)
            {
                firstNegative = date;
            }
        }

        var negative = firstNegative is { } first
            ? new NegativeBalanceDto { FirstDate = Iso(first), MinBalance = LiquidityFormat.Money(lowest.Balance), MinDate = Iso(lowest.Date) }
            : null;
        var dto = new ProjectionDto { Daily = [.. series.Select(DailyOf)], Weekly = [.. series.Chunk(DaysPerWeek).Select(WeekOf)], NegativeBalance = negative };
        return new Projection(series, dto, SummariseHorizons(opening, series));
    }

    /// <summary>Writes a date the way the API does.</summary>
    /// <param name="date">The date.</param>
    /// <returns>The text "yyyy-MM-dd".</returns>
    public static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static List<HorizonSummaryDto> SummariseHorizons(decimal opening, List<DayFigures> series)
    {
        List<HorizonSummaryDto> summaries = [];
        foreach (var horizon in Horizons)
        {
            var inflows = 0m;
            var outflows = 0m;
            var tiers = ForecastFlow.Tiers.ToDictionary(t => t, _ => default(TierFigures), StringComparer.Ordinal);
            var min = LiquidityFormat.Round2(opening);
            var minDate = series[0].Date;
            var closing = min;
            var until = minDate;
            for (var index = 0; index < series.Count && index <= horizon; index++)
            {
                var point = series[index];
                inflows += point.Inflows;
                outflows += point.Outflows;
                closing = point.Closing;
                until = point.Date;
                foreach (var tier in ForecastFlow.Tiers)
                {
                    var total = tiers[tier].Plus(point.Tiers[tier]);
                    tiers[tier] = new TierFigures(LiquidityFormat.Round2(total.Inflows), LiquidityFormat.Round2(total.Outflows));
                }

                if (closing < min)
                {
                    min = closing;
                    minDate = until;
                }
            }

            summaries.Add(new HorizonSummaryDto
            {
                Days = horizon,
                Until = Iso(until),
                Inflows = LiquidityFormat.Money(inflows),
                Outflows = LiquidityFormat.Money(outflows),
                Net = LiquidityFormat.Money(inflows - outflows),
                ClosingBalance = LiquidityFormat.Money(closing),
                MinBalance = LiquidityFormat.Money(min),
                MinDate = Iso(minDate),
                Tiers = TiersOf(tiers),
            });
        }

        return summaries;
    }

    private static DailyPointDto DailyOf(DayFigures day) => new()
    {
        Date = Iso(day.Date),
        Inflows = LiquidityFormat.Money(day.Inflows),
        Outflows = LiquidityFormat.Money(day.Outflows),
        Net = LiquidityFormat.Money(day.Net),
        Closing = LiquidityFormat.Money(day.Closing),
        Tiers = TiersOf(day.Tiers),
    };

    private static WeeklyPointDto WeekOf(DayFigures[] week)
    {
        var tiers = ForecastFlow.Tiers.ToDictionary(
            t => t,
            t => new TierFigures(LiquidityFormat.Round2(week.Sum(d => d.Tiers[t].Inflows)), LiquidityFormat.Round2(week.Sum(d => d.Tiers[t].Outflows))),
            StringComparer.Ordinal);
        var inflows = week.Sum(d => d.Inflows);
        var outflows = week.Sum(d => d.Outflows);
        return new WeeklyPointDto
        {
            Date = Iso(week[0].Date),
            WeekEnd = Iso(week[^1].Date),
            Inflows = LiquidityFormat.Money(inflows),
            Outflows = LiquidityFormat.Money(outflows),
            Net = LiquidityFormat.Money(inflows - outflows),
            Closing = LiquidityFormat.Money(week[^1].Closing),
            Tiers = TiersOf(tiers),
        };
    }

    private static Dictionary<string, TierAmountsDto> TiersOf(IReadOnlyDictionary<string, TierFigures> tiers) =>
        tiers.ToDictionary(
            pair => pair.Key,
            pair => new TierAmountsDto { Inflows = LiquidityFormat.Money(pair.Value.Inflows), Outflows = LiquidityFormat.Money(pair.Value.Outflows) },
            StringComparer.Ordinal);
}
