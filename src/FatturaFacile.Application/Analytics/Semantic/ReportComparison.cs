// <copyright file="ReportComparison.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Lines up the groups of the previous period with those of the current one.</summary>
internal static class ReportComparison
{
    /// <summary>The word of the change in percent.</summary>
    public const string ChangePercent = "change_percent";

    /// <summary>Gets the comparison columns: suffix, word and English text.</summary>
    public static IReadOnlyList<(string Suffix, string Word, string Fallback)> Columns { get; } =
    [
        ("__previous", "previous", "previous"),
        ("__change", "change", "change"),
        ("__change_percent", ChangePercent, "change %"),
    ];

    /// <summary>The previous groups under the key of the current group they are compared with.</summary>
    /// <param name="dataset">The dataset.</param>
    /// <param name="spec">The specification.</param>
    /// <param name="rows">The rows of the previous period.</param>
    /// <param name="current">The current period.</param>
    /// <returns>The index.</returns>
    public static IReadOnlyDictionary<string, ReportGroup> Index(
        SemanticDataset dataset,
        ReportSpec spec,
        IReadOnlyList<IReadOnlyDictionary<string, object?>> rows,
        PeriodWindow current)
    {
        // The conditions on measures select the current groups only.
        var shown = spec with { Filters = [.. spec.Filters.Where(f => dataset.Measure(f.Field) is null)] };
        var length = current.To.DayNumber - current.From.DayNumber + 1;
        var index = new Dictionary<string, ReportGroup>(StringComparer.Ordinal);
        foreach (var group in ReportAggregator.Aggregate(dataset, shown, rows, measureFilters: false))
        {
            var moved = group.Keys.Select((value, position) => Align(value, spec.Dimensions[position].Granularity, spec.Compare, length)).ToList();
            _ = index.TryAdd(Key(moved), group);
        }

        return index;
    }

    /// <summary>A text that identifies a group.</summary>
    /// <param name="keys">The values of the groupings.</param>
    /// <returns>The key.</returns>
    public static string Key(IReadOnlyList<object?> keys) => JsonSerializer.Serialize(keys.Select(ReportValues.Dimension));

    /// <summary>Adds the previous value and the change to a row.</summary>
    /// <param name="row">The row.</param>
    /// <param name="key">The measure.</param>
    /// <param name="unit">The unit.</param>
    /// <param name="value">The current value.</param>
    /// <param name="past">The previous value.</param>
    public static void Fill(IDictionary<string, object?> row, string key, string unit, decimal? value, decimal? past)
    {
        var scale = MeasureUnits.Scale(unit);
        decimal? rounded = value is { } v ? Math.Round(v, scale, MidpointRounding.AwayFromZero) : null;
        decimal? before = past is { } p ? Math.Round(p, scale, MidpointRounding.AwayFromZero) : null;
        var change = rounded - before;
        row[key + "__previous"] = ReportValues.Measure(before, unit);
        row[key + "__change"] = ReportValues.Measure(change, unit);
        row[key + "__change_percent"] = change is { } difference && before is { } basis && basis != 0m
            ? KpiAmounts.Text(difference * 100m / Math.Abs(basis))
            : null;
    }

    private static object? Align(object? value, string? granularity, string compare, int length)
    {
        if (value is not DateOnly day || granularity is null)
        {
            return value;
        }

        var moved = string.Equals(compare, ReportSpec.ComparePreviousYear, StringComparison.Ordinal) ? day.AddYears(1) : day.AddDays(length);
        return ReportAggregator.PeriodStart(moved, granularity);
    }
}
