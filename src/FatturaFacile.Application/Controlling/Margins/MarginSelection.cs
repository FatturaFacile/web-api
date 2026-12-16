// <copyright file="MarginSelection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>The period, tier, comparison and filters of a checked query string.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Tier">The margin tier.</param>
/// <param name="CompareMode">The comparison mode.</param>
/// <param name="Filters">The fact filters by column name.</param>
public sealed record MarginSelection(DateOnly From, DateOnly To, string Tier, string CompareMode, IReadOnlyDictionary<string, string> Filters)
{
    /// <summary>Gets a value indicating whether the comparison is with a budget or a rolling forecast.</summary>
    public bool ComparesWithPlan =>
        string.Equals(CompareMode, MarginContract.ActiveBudget, StringComparison.Ordinal)
        || string.Equals(CompareMode, MarginContract.RollingForecast, StringComparison.Ordinal);

    /// <summary>Reads a checked query string, filling the defaults.</summary>
    /// <param name="filter">The query string.</param>
    /// <param name="today">The current day.</param>
    /// <returns>The selection.</returns>
    public static MarginSelection Of(MarginFilter filter, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return new MarginSelection(
            Day(filter.DateFrom) ?? new DateOnly(today.Year, 1, 1),
            Day(filter.DateTo) ?? today,
            filter.MarginTier ?? MarginContract.GrossTier,
            filter.CompareMode ?? MarginContract.NoComparison,
            filter.Values);
    }

    /// <summary>Gives the dates the comparison reads, or null when the mode has no actuals to compare with.</summary>
    /// <returns>The dates.</returns>
    public (DateOnly From, DateOnly To)? BaselinePeriod()
    {
        if (string.Equals(CompareMode, MarginContract.PriorYear, StringComparison.Ordinal))
        {
            return (From.AddYears(-1), To.AddYears(-1));
        }

        return string.Equals(CompareMode, MarginContract.PriorPeriod, StringComparison.Ordinal)
            ? (From.AddDays(From.DayNumber - To.DayNumber - 1), From.AddDays(-1))
            : null;
    }

    private static DateOnly? Day(string? text) =>
        text is null ? null : DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
}
