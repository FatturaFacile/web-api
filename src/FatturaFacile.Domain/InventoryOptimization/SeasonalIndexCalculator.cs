// <copyright file="SeasonalIndexCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The seasonal index calculator.</summary>
public static class SeasonalIndexCalculator
{
    /// <summary>The min months of history.</summary>
    public const int MinMonthsOfHistory = 12;

    /// <summary>Runs the calculate operation.</summary>
    /// <param name="totals">The totals.</param>
    /// <param name="occurrences">The occurrences.</param>
    /// <param name="monthsOfHistory">The months of history.</param>
    /// <returns>The result.</returns>
    public static SeasonalProfile Calculate(IReadOnlyList<double> totals, IReadOnlyList<int> occurrences, int monthsOfHistory)
    {
        ArgumentNullException.ThrowIfNull(totals);
        ArgumentNullException.ThrowIfNull(occurrences);
        var averages = Enumerable.Range(0, 12).Select(i => occurrences[i] > 0 ? totals[i] / occurrences[i] : 0).ToArray();
        var mean = averages.Sum() / 12;
        var isDefault = monthsOfHistory < MinMonthsOfHistory || occurrences.Any(o => o <= 0) || mean <= 0;
        var raw = averages.Select(a => isDefault ? 1 : a / mean).ToArray();
        var sum = raw.Sum();
        var months = raw.Select((value, i) =>
        {
            var index = sum > 0 ? Math.Round(value * 12 / sum, 4, MidpointRounding.AwayFromZero) : 1;
            return new SeasonalMonth(i + 1, index, averages[i], index > 0 ? averages[i] / index : 0);
        }).ToList();
        return new SeasonalProfile(isDefault, months);
    }

    /// <summary>Runs the horizon factor operation.</summary>
    /// <param name="months">The months.</param>
    /// <param name="start">The start.</param>
    /// <param name="horizonDays">The horizon days.</param>
    /// <returns>The result.</returns>
    public static double HorizonFactor(IReadOnlyList<SeasonalMonth> months, DateOnly start, double horizonDays)
    {
        ArgumentNullException.ThrowIfNull(months);
        var days = Math.Max(1, (int)Math.Ceiling(horizonDays));
        var sum = 0d;
        for (var offset = 0; offset < days; offset++)
        {
            var month = start.AddDays(offset).Month;
            sum += months.FirstOrDefault(m => m.Month == month)?.Index ?? 1;
        }

        return sum / days;
    }
}
