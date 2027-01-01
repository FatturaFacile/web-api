// <copyright file="DemandWindow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The demand window.</summary>
public static class DemandWindow
{
    /// <summary>Runs the analyze operation.</summary>
    /// <param name="days">The days.</param>
    /// <param name="from">The from.</param>
    /// <param name="to">The to.</param>
    /// <returns>The result.</returns>
    public static WindowAnalysis Analyze(IReadOnlyDictionary<DateOnly, DemandCell> days, DateOnly from, DateOnly to)
    {
        ArgumentNullException.ThrowIfNull(days);
        var inside = days.Where(d => d.Key >= from && d.Key <= to && d.Value.Quantity > 0).ToList();
        var periodDays = Math.Max(1, to.DayNumber - from.DayNumber + 1);
        var months = ((to.Year - from.Year) * 12) + to.Month - from.Month + 1;
        var monthly = inside.GroupBy(d => (d.Key.Year, d.Key.Month)).Select(g => g.Sum(d => d.Value.Quantity));
        return new WindowAnalysis(
            inside.Sum(d => d.Value.Quantity),
            inside.Sum(d => d.Value.Picks),
            DemandStatistics.Profile(inside.Select(d => d.Value.Quantity), periodDays),
            DemandStatistics.Profile(monthly, Math.Max(1, months)),
            inside.ToDictionary(d => d.Key, d => d.Value.Quantity),
            from,
            to);
    }

    /// <summary>Runs the daily series operation.</summary>
    /// <param name="window">The window.</param>
    /// <returns>The result.</returns>
    public static IReadOnlyList<double> DailySeries(WindowAnalysis window)
    {
        ArgumentNullException.ThrowIfNull(window);
        var length = window.To.DayNumber - window.From.DayNumber + 1;
        return [.. Enumerable.Range(0, Math.Max(0, length)).Select(i => window.Days.GetValueOrDefault(window.From.AddDays(i)))];
    }

    /// <summary>Runs the merge operation.</summary>
    /// <param name="sources">The sources.</param>
    /// <returns>The result.</returns>
    public static IReadOnlyDictionary<DateOnly, DemandCell> Merge(IEnumerable<IReadOnlyDictionary<DateOnly, DemandCell>> sources)
    {
        ArgumentNullException.ThrowIfNull(sources);
        return sources.SelectMany(s => s)
            .GroupBy(d => d.Key)
            .ToDictionary(g => g.Key, g => new DemandCell(g.Sum(d => d.Value.Quantity), g.Sum(d => d.Value.Value), g.Sum(d => d.Value.Picks)));
    }

    /// <summary>Runs the seasonality operation.</summary>
    /// <param name="days">The days.</param>
    /// <param name="from">The from.</param>
    /// <param name="to">The to.</param>
    /// <returns>The result.</returns>
    public static SeasonalProfile Seasonality(IReadOnlyDictionary<DateOnly, DemandCell> days, DateOnly from, DateOnly to)
    {
        ArgumentNullException.ThrowIfNull(days);
        var totals = new double[12];
        var occurrences = new int[12];
        var inside = days.Where(d => d.Key >= from && d.Key <= to && d.Value.Quantity > 0).ToList();
        if (inside.Count == 0)
        {
            return SeasonalIndexCalculator.Calculate(totals, occurrences, 0);
        }

        var first = inside.Min(d => d.Key);
        var count = 0;
        for (var cursor = new DateOnly(first.Year, first.Month, 1); cursor <= to; cursor = cursor.AddMonths(1))
        {
            occurrences[cursor.Month - 1]++;
            count++;
        }

        foreach (var day in inside)
        {
            totals[day.Key.Month - 1] += day.Value.Quantity;
        }

        return SeasonalIndexCalculator.Calculate(totals, occurrences, count);
    }
}
