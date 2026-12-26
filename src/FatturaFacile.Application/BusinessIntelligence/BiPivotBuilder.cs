// <copyright file="BiPivotBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Analytics;
using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>
/// Lays the filtered rows of a query out as a pivot table. Totals are added up from the rows themselves and are shown only
/// for the measures that can be added up.
/// </summary>
/// <param name="plan">The plan of the query.</param>
/// <param name="dataset">The dataset with localized names.</param>
/// <param name="rows">The filtered rows.</param>
public sealed class BiPivotBuilder(BiQueryPlan plan, SemanticDataset dataset, IReadOnlyList<IReadOnlyDictionary<string, object?>> rows)
{
    private readonly BiFigures _figures = new(plan);
    private readonly BiPivotLayout _layout = plan.Pivot!;

    /// <summary>Builds the table.</summary>
    /// <returns>The pivot table.</returns>
    /// <exception cref="BusinessRuleViolationException">The table has too many cells.</exception>
    public BiPivotResultDto Build()
    {
        var onRows = Chosen(_layout.Rows);
        var onColumns = Chosen(_layout.Columns);
        List<SpecDimension> all = [.. onRows, .. onColumns];
        var leaves = Aggregate(all, rows, filtered: true);
        var kept = leaves.Select(g => Key(Texts(g.Keys))).ToHashSet(StringComparer.Ordinal);
        var data = rows.Where(r => kept.Contains(Key(Texts(all.Select(d => Bucket(r, d)))))).ToList();

        var rowTuples = Distinct(leaves.Select(g => Texts(g.Keys.Take(onRows.Count))));
        var columnTuples = onColumns.Count == 0 ? [] : Distinct(leaves.Select(g => Texts(g.Keys.Skip(onRows.Count))));
        if ((long)rowTuples.Count * Math.Max(1, columnTuples.Count) > PivotService.MaxCells)
        {
            throw AnalyticsErrors.PivotTooLarge();
        }

        var cells = leaves.ToDictionary(g => Key(Texts(g.Keys)), _figures.Of, StringComparer.Ordinal);
        var rowTotals = Index(onRows, data);
        var columnTotals = Index(onColumns, data);
        var grand = data.Count == 0 ? null : _figures.Of(Aggregate([], data, filtered: false)[0]);

        var table = rowTuples.ConvertAll(tuple =>
        {
            var own = new Dictionary<string, IReadOnlyDictionary<string, object?>>(StringComparer.Ordinal);
            for (var index = 0; index < columnTuples.Count; index++)
            {
                if (cells.TryGetValue(Key([.. tuple, .. columnTuples[index]]), out var found))
                {
                    own[index.ToString(CultureInfo.InvariantCulture)] = Values(found, totals: false);
                }
            }

            // Without column dimensions the total of a row is the row itself, so every measure has a value.
            return new BiPivotRowDto(tuple, own, Values(rowTotals.GetValueOrDefault(Key(tuple)), totals: onColumns.Count > 0));
        });

        var footer = columnTuples
            .Select((tuple, index) => (Index: index.ToString(CultureInfo.InvariantCulture), Totals: Values(columnTotals.GetValueOrDefault(Key(tuple)), totals: onRows.Count > 0)))
            .ToDictionary(c => c.Index, c => (IReadOnlyDictionary<string, object?>)c.Totals, StringComparer.Ordinal);

        return new BiPivotResultDto(
            [.. _layout.Rows.Select(Dimension)],
            [.. _layout.Columns.Select(Dimension)],
            [.. _layout.Values.Select(Value)],
            [.. columnTuples.Select(t => new BiPivotColumnDto(t))],
            table,
            footer,
            Values(grand, totals: true));
    }

    private static string Key(IReadOnlyList<string?> tuple) => JsonSerializer.Serialize(tuple);

    private static List<string?> Texts(IEnumerable<object?> keys) =>
    [
        .. keys.Select(k => ReportValues.Dimension(k) switch
        {
            null => null,
            bool flag => flag ? "true" : "false",
            var value => Convert.ToString(value, CultureInfo.InvariantCulture),
        }),
    ];

    private static List<IReadOnlyList<string?>> Distinct(IEnumerable<List<string?>> tuples) =>
    [
        .. tuples.DistinctBy(Key, StringComparer.Ordinal).Cast<IReadOnlyList<string?>>().Order(NaturalTupleComparer.Instance),
    ];

    private static object? Bucket(IReadOnlyDictionary<string, object?> row, SpecDimension dimension)
    {
        var value = row.GetValueOrDefault(dimension.Key);
        return value is DateOnly day && dimension.Granularity is not null ? ReportAggregator.PeriodStart(day, dimension.Granularity) : value;
    }

    private List<SpecDimension> Chosen(IReadOnlyList<string> keys) =>
        [.. keys.Select(k => plan.Spec.Dimensions.First(d => string.Equals(d.Key, k, StringComparison.Ordinal)))];

    private IReadOnlyList<ReportGroup> Aggregate(
        IReadOnlyList<SpecDimension> dimensions,
        IReadOnlyList<IReadOnlyDictionary<string, object?>> source,
        bool filtered) =>
        source.Count == 0
            ? []
            : ReportAggregator.Aggregate(
                plan.Dataset,
                plan.Spec with { Dimensions = dimensions, Measures = plan.Needed, Sort = [], Limit = null, Compare = ReportSpec.CompareNone },
                source,
                filtered);

    private Dictionary<string, IReadOnlyDictionary<string, decimal?>> Index(
        List<SpecDimension> dimensions,
        List<IReadOnlyDictionary<string, object?>> data) =>
        Aggregate(dimensions, data, filtered: false).ToDictionary(g => Key(Texts(g.Keys)), _figures.Of, StringComparer.Ordinal);

    private bool IsAdditive(string key) => dataset.Measure(key)?.IsAdditive == true;

    private Dictionary<string, object?> Values(IReadOnlyDictionary<string, decimal?>? figures, bool totals) =>
        _layout.Values.ToDictionary(
            key => key,
            key => figures is null || (totals && !IsAdditive(key)) ? null : _figures.Format(key, figures.GetValueOrDefault(key)),
            StringComparer.Ordinal);

    private BiPivotDimensionDto Dimension(string key) => new(key, dataset.Dimension(key)!.Label);

    private BiPivotValueDto Value(string key)
    {
        if (dataset.Measure(key) is { } measure)
        {
            return new BiPivotValueDto(key, measure.Label, measure.Unit, measure.IsAdditive);
        }

        var calculated = plan.Calculated.First(m => string.Equals(m.Key, key, StringComparison.Ordinal));
        return new BiPivotValueDto(key, calculated.Label, calculated.Unit, Additive: false);
    }
}
