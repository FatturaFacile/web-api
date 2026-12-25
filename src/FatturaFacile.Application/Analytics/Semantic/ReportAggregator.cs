// <copyright file="ReportAggregator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Groups, aggregates, filters on measures and orders the rows of a dataset, in decimal and on every database.</summary>
public static class ReportAggregator
{
    /// <summary>Aggregates rows.</summary>
    /// <param name="dataset">The dataset.</param>
    /// <param name="spec">The specification (groupings, measures, measure filters and ordering).</param>
    /// <param name="rows">The rows that passed the dimension filters.</param>
    /// <param name="measureFilters">Whether the conditions on measures apply.</param>
    /// <returns>The ordered groups.</returns>
    public static IReadOnlyList<ReportGroup> Aggregate(
        SemanticDataset dataset,
        ReportSpec spec,
        IReadOnlyList<IReadOnlyDictionary<string, object?>> rows,
        bool measureFilters = true)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(rows);

        // Measures a condition names are calculated too, even when they are not shown.
        var conditions = measureFilters ? spec.Filters.Where(f => dataset.Measure(f.Field) is not null).ToList() : [];
        var measures = spec.Measures.Concat(conditions.Select(f => f.Field))
            .Distinct(StringComparer.Ordinal)
            .Select(key => dataset.Measure(key)!)
            .ToList();

        var groups = Grouped(spec, measures, rows);

        var kept = groups.Where(g => conditions.TrueForAll(f => FilterMatcher.Matches(g.Values[f.Field], SemanticFieldTypes.Number, f))).ToList();
        var order = Ordering(spec);
        kept.Sort((left, right) => Compare(left, right, order, spec));
        return kept;
    }

    /// <summary>The first day of the period a date falls in.</summary>
    /// <param name="day">The day.</param>
    /// <param name="granularity">The granularity.</param>
    /// <returns>The first day; weeks start on Monday.</returns>
    public static DateOnly PeriodStart(DateOnly day, string granularity) => granularity switch
    {
        "week" => day.AddDays(-(((int)day.DayOfWeek + 6) % 7)),
        "month" => new DateOnly(day.Year, day.Month, 1),
        "quarter" => new DateOnly(day.Year, ((day.Month - 1) / 3 * 3) + 1, 1),
        "year" => new DateOnly(day.Year, 1, 1),
        "day" => day,
        _ => day,
    };

    private static object? Bucket(object? value, string? granularity) =>
        value is DateOnly day && granularity is not null ? PeriodStart(day, granularity) : value;

    private static List<ReportGroup> Grouped(
        ReportSpec spec,
        IReadOnlyList<SemanticMeasure> measures,
        IReadOnlyList<IReadOnlyDictionary<string, object?>> rows)
    {
        // Without groupings there is one row, even when there is nothing to add up.
        if (spec.Dimensions.Count == 0)
        {
            return [Group([], measures, rows)];
        }

        var groups = rows.GroupBy(
            row => [.. spec.Dimensions.Select(d => Bucket(row.GetValueOrDefault(d.Key), d.Granularity))],
            KeyComparer.Instance);
        return [.. groups.Select(g => Group(g.Key, measures, [.. g]))];
    }

    private static ReportGroup Group(
        IReadOnlyList<object?> keys,
        IReadOnlyList<SemanticMeasure> measures,
        IReadOnlyList<IReadOnlyDictionary<string, object?>> rows) =>
        new(keys, measures.ToDictionary(m => m.Key, m => Value(m, rows), StringComparer.Ordinal));

    private static decimal? Value(SemanticMeasure measure, IReadOnlyList<IReadOnlyDictionary<string, object?>> rows)
    {
        if (measure.Aggregation == MeasureAggregation.Count)
        {
            return rows.Count;
        }

        var found = rows.Select(r => r.GetValueOrDefault(measure.Key)).Where(v => v is not null).ToList();
        return measure.Aggregation switch
        {
            MeasureAggregation.CountDistinct => found.Distinct().Count(),
            MeasureAggregation.SumOrZero => found.Sum(v => (decimal)v!),
            MeasureAggregation.Average => found.Count == 0 ? null : found.Average(v => (decimal)v!),
            MeasureAggregation.Sum => found.Count == 0 ? null : found.Sum(v => (decimal)v!),
            MeasureAggregation.Count => rows.Count,
            _ => null,
        };
    }

    private static List<(int? Dimension, string Field, bool Descending)> Ordering(ReportSpec spec)
    {
        var keys = spec.Dimensions.Select(d => d.Key).ToList();
        var chosen = spec.Sort.Count > 0 ? spec.Sort : [new SpecSort(spec.Measures[0], Descending: true)];
        var order = chosen
            .Select(s => (Dimension: keys.IndexOf(s.Field) is var index && index >= 0 ? index : (int?)null, s.Field, s.Descending))
            .ToList();
        order.AddRange(keys.Select((key, index) => (Dimension: (int?)index, Field: key, Descending: false))
            .Where(k => !order.Exists(o => string.Equals(o.Field, k.Field, StringComparison.Ordinal))));
        return order;
    }

    private static int Compare(ReportGroup left, ReportGroup right, List<(int? Dimension, string Field, bool Descending)> order, ReportSpec spec)
    {
        foreach (var (dimension, field, descending) in order)
        {
            var result = dimension is { } index
                ? ValueComparer.Order(left.Keys[index], right.Keys[index], descending)
                : ValueComparer.Order(left.Values[field], right.Values[field], descending);
            if (result != 0)
            {
                return result;
            }
        }

        for (var index = 0; index < spec.Dimensions.Count; index++)
        {
            var result = ValueComparer.Order(left.Keys[index], right.Keys[index], descending: false);
            if (result != 0)
            {
                return result;
            }
        }

        return 0;
    }
}
