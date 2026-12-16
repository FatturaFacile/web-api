// <copyright file="MarginExplorer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Controlling.Budgets;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>The explorer of the margins: drill-down, grouping, comparison, sort and paging; the export reads it too.</summary>
/// <param name="reader">The reader of the facts.</param>
/// <param name="plans">The budget and rolling forecast baselines.</param>
public sealed class MarginExplorer(MarginReader reader, PlanBaselineReader plans)
{
    private const string DefaultDimension = "product";

    private const string DefaultSort = "net_revenue";

    private const int DefaultPageSize = 50;

    /// <summary>Explores a checked query string.</summary>
    /// <param name="filter">The query string.</param>
    /// <param name="pageSize">A page size that replaces the one of the query string.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    public Task<MarginExploreDto> ExploreAsync(MarginFilter filter, int? pageSize, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return ExploreCoreAsync(filter, pageSize, cancellationToken);
    }

    private static int Number(string? text, int fallback) =>
        text is null ? fallback : int.Parse(text, CultureInfo.InvariantCulture);

    private static int ApplyDrill(IReadOnlyList<MarginDrillStep> path, Dictionary<string, string> filters)
    {
        var depth = 0;
        foreach (var step in path)
        {
            filters[MarginContract.Column(step.Dimension!, depth)] = step.Value!;
            if (string.Equals(step.Dimension, MarginContract.Geography, StringComparison.Ordinal))
            {
                depth = Math.Min(depth + 1, 2);
            }
        }

        return depth;
    }

    private static List<string> NextDimensions(string groupBy, int depth)
    {
        var others = MarginContract.Dimensions.Where(d => !string.Equals(d, groupBy, StringComparison.Ordinal)).ToList();
        if (string.Equals(groupBy, MarginContract.Geography, StringComparison.Ordinal) && depth < 2)
        {
            others.Insert(0, MarginContract.Geography);
        }

        return others;
    }

    private static IOrderedEnumerable<MarginRowDto> Sort(IReadOnlyList<MarginRowDto> rows, string name, bool ascending)
    {
        var ordered = ascending
            ? rows.OrderBy(r => MarginCalculator.SortValue(r.Metrics, name))
            : rows.OrderByDescending(r => MarginCalculator.SortValue(r.Metrics, name));
        return ordered.ThenBy(r => r.Key, StringComparer.Ordinal);
    }

    private static MarginRowDto Compared(MarginRowDto row, List<SalesMarginFact> previous, string tier)
    {
        if (previous.Count == 0)
        {
            return row;
        }

        var baseline = MarginCalculator.Metrics(previous, tier);
        return row with { Baseline = baseline, Deltas = MarginCalculator.Deltas(row.Metrics, baseline) };
    }

    private static MarginRowDto WithPlan(MarginRowDto row, IReadOnlyDictionary<string, MarginMetricsDto> baselines) =>
        baselines.TryGetValue(row.Key, out var baseline)
            ? row with { Baseline = baseline, Deltas = MarginCalculator.Deltas(row.Metrics, baseline) }
            : row;

    private async Task<MarginExploreDto> ExploreCoreAsync(MarginFilter filter, int? pageSize, CancellationToken cancellationToken)
    {
        var selection = reader.Select(filter);
        var groupBy = filter.GroupBy ?? DefaultDimension;
        var filters = new Dictionary<string, string>(selection.Filters, StringComparer.Ordinal);
        var depth = ApplyDrill(filter.DrillPath, filters);
        selection = selection with { Filters = filters };
        var column = MarginContract.Column(groupBy, depth);
        var facts = await reader.ReadAsync(selection, selection.From, selection.To, cancellationToken).ConfigureAwait(false);
        var rows = MarginRanking.Classify(await reader.RowsAsync(facts, groupBy, column, selection.Tier, cancellationToken).ConfigureAwait(false));
        rows = await CompareAsync(rows, selection, column, cancellationToken).ConfigureAwait(false);

        var page = Number(filter.Page, 1);
        var perPage = pageSize ?? Number(filter.PerPage, DefaultPageSize);
        var sorted = Sort(rows, filter.Sort ?? DefaultSort, string.Equals(filter.Direction, "asc", StringComparison.Ordinal));
        return new MarginExploreDto
        {
            GroupBy = groupBy,
            MarginTier = selection.Tier,
            DateFrom = selection.From,
            DateTo = selection.To,
            CompareMode = selection.CompareMode,
            DrillPath = filter.DrillPath,
            NextDimensions = NextDimensions(groupBy, depth),
            Totals = MarginCalculator.Metrics(facts, selection.Tier),
            Data = [.. sorted.Skip((int)Math.Min(int.MaxValue, (page - 1L) * perPage)).Take(perPage)],
            Meta = new MarginPageDto(rows.Count, page, perPage, Math.Max(1, (rows.Count + perPage - 1) / perPage)),
        };
    }

    private async Task<IReadOnlyList<MarginRowDto>> CompareAsync(IReadOnlyList<MarginRowDto> rows, MarginSelection selection, string column, CancellationToken cancellationToken)
    {
        if (selection.ComparesWithPlan)
        {
            var planned = await plans.ReadAsync(selection, column, cancellationToken).ConfigureAwait(false);
            return [.. rows.Select(row => WithPlan(row, planned))];
        }

        if (selection.BaselinePeriod() is not { } period)
        {
            return rows;
        }

        var previous = await reader.ReadAsync(selection, period.From, period.To, cancellationToken).ConfigureAwait(false);
        var groups = previous.ToLookup(f => MarginFacts.Key(f, column), StringComparer.Ordinal);
        return [.. rows.Select(row => Compared(row, [.. groups[row.Key]], selection.Tier))];
    }
}
