// <copyright file="BiQueryRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Sales.Documents;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Runs a query of the explorer on the semantic layer, with the rights of the caller.</summary>
/// <param name="planner">The planner.</param>
/// <param name="catalog">The semantic catalog.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class BiQueryRunner(BiQueryPlanner planner, SemanticCatalog catalog, ITenantCalendar calendar)
{
    /// <summary>Checks and runs a query.</summary>
    /// <param name="definition">The query.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The rows and the pivot table.</returns>
    public Task<BiQueryOutcomeDto> RunAsync(BiQueryDefinition definition, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return RunCoreAsync(definition, cancellationToken);
    }

    private static int Order(
        (ReportGroup Group, IReadOnlyDictionary<string, decimal?> Figures) left,
        (ReportGroup Group, IReadOnlyDictionary<string, decimal?> Figures) right,
        List<(int? Dimension, string Field, bool Descending)> sorting)
    {
        foreach (var (dimension, field, descending) in sorting)
        {
            var result = dimension is { } index
                ? ValueComparer.Order(left.Group.Keys[index], right.Group.Keys[index], descending)
                : ValueComparer.Order(left.Figures[field], right.Figures[field], descending);
            if (result != 0)
            {
                return result;
            }
        }

        return 0;
    }

    /// <summary>The chosen sort, or the first measure from the highest; the dimensions break the ties.</summary>
    /// <param name="spec">The specification.</param>
    /// <param name="values">The displayed measures.</param>
    /// <returns>The sort keys.</returns>
    private static List<(int? Dimension, string Field, bool Descending)> Ordering(ReportSpec spec, IReadOnlyList<string> values)
    {
        var keys = spec.Dimensions.Select(d => d.Key).ToList();
        var chosen = spec.Sort.Count > 0 ? spec.Sort : [new SpecSort(values[0], Descending: true)];
        var order = chosen
            .Select(s => (Dimension: keys.IndexOf(s.Field) is var index && index >= 0 ? index : (int?)null, s.Field, s.Descending))
            .ToList();
        order.AddRange(keys
            .Select((key, index) => (Dimension: (int?)index, Field: key, Descending: false))
            .Where(k => !order.Exists(o => string.Equals(o.Field, k.Field, StringComparison.Ordinal))));
        return order;
    }

    private static IReadOnlyDictionary<string, object?> Row(
        BiQueryPlan plan,
        BiFigures figures,
        List<string> values,
        ReportGroup group,
        IReadOnlyDictionary<string, decimal?> current,
        IReadOnlyDictionary<string, ReportGroup>? previous)
    {
        var row = new Dictionary<string, object?>(StringComparer.Ordinal);
        for (var index = 0; index < plan.Spec.Dimensions.Count; index++)
        {
            row[plan.Spec.Dimensions[index].Key] = ReportValues.Dimension(group.Keys[index]);
        }

        var before = previous?.GetValueOrDefault(ReportComparison.Key(group.Keys));
        var past = before is null ? null : figures.Of(before);
        foreach (var key in values)
        {
            row[key] = figures.Format(key, current[key]);
            if (previous is not null)
            {
                figures.Compare(row, key, current[key], past?.GetValueOrDefault(key));
            }
        }

        return row;
    }

    private async Task<BiQueryOutcomeDto> RunCoreAsync(BiQueryDefinition definition, CancellationToken cancellationToken)
    {
        var plan = await planner.BuildAsync(definition, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var (current, comparison) = ReportEngine.Periods(plan.Spec, today);
        var rows = await ReportEngine.RowsAsync(plan.Source, plan.Dataset, plan.Spec, current, cancellationToken).ConfigureAwait(false);
        var computed = plan.Spec with { Measures = plan.Needed, Sort = [], Limit = null };
        var figures = new BiFigures(plan);
        List<string> values = [.. plan.Spec.Measures, .. plan.Calculated.Select(m => m.Key)];
        var order = Ordering(plan.Spec, values);
        var groups = ReportAggregator.Aggregate(plan.Dataset, computed, rows).Select(g => (Group: g, Figures: figures.Of(g))).ToList();
        groups.Sort((left, right) => Order(left, right, order));

        IReadOnlyDictionary<string, ReportGroup>? previous = null;
        if (comparison is not null)
        {
            var past = await ReportEngine.RowsAsync(plan.Source, plan.Dataset, plan.Spec, comparison, cancellationToken).ConfigureAwait(false);
            previous = ReportComparison.Index(plan.Dataset, computed, past, current!);
        }

        var limit = Math.Min(plan.Spec.Limit ?? ReportEngine.MaxRows, ReportEngine.MaxRows);
        var table = groups.Take(limit).Select(g => Row(plan, figures, values, g.Group, g.Figures, previous)).ToList();
        var localized = await catalog.LocalizeAsync(plan.Dataset, locale: null, cancellationToken).ConfigureAwait(false);
        var columns = await ColumnsAsync(plan, localized, cancellationToken).ConfigureAwait(false);
        var result = new BiQueryResultDto(
            columns,
            table,
            new BiQueryMetaDto(plan.Dataset.Key, plan.Spec.Limit is null && groups.Count > limit, table.Count, limit, current, comparison));
        return new BiQueryOutcomeDto(result, plan.Pivot is null ? null : new BiPivotBuilder(plan, localized, rows).Build());
    }

    private async Task<List<BiQueryColumnDto>> ColumnsAsync(BiQueryPlan plan, SemanticDataset dataset, CancellationToken cancellationToken)
    {
        var columns = plan.Spec.Dimensions
            .Select(d => (Dimension: dataset.Dimension(d.Key)!, d.Granularity))
            .Select(d => new BiQueryColumnDto(d.Dimension.Key, d.Dimension.Label, ReportColumnDto.Dimension, d.Dimension.Type, d.Granularity))
            .ToList();
        var shown = plan.Spec.Measures
            .Select(key => dataset.Measure(key)!)
            .Select(m => (m.Key, m.Label, m.Unit, Calculated: false))
            .Concat(plan.Calculated.Select(m => (m.Key, m.Label, m.Unit, Calculated: true)));
        var compared = !string.Equals(plan.Spec.Compare, ReportSpec.CompareNone, StringComparison.Ordinal);
        foreach (var (key, label, unit, calculated) in shown)
        {
            columns.Add(new BiQueryColumnDto(key, label, ReportColumnDto.Measure, Unit: unit, Calculated: calculated));
            if (!compared)
            {
                continue;
            }

            foreach (var (suffix, word, fallback) in ReportComparison.Columns)
            {
                var text = await catalog.TextAsync("word." + word, fallback, locale: null, cancellationToken).ConfigureAwait(false);
                var own = string.Equals(word, ReportComparison.ChangePercent, StringComparison.Ordinal) ? MeasureUnits.Percent : unit;
                columns.Add(new BiQueryColumnDto(key + suffix, $"{label} ({text})", ReportColumnDto.Comparison, Unit: own));
            }
        }

        return columns;
    }
}
