// <copyright file="MarginReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Reads the facts of a period through the filters, and builds the rows of one dimension.</summary>
/// <param name="facts">The margin facts.</param>
/// <param name="centers">The cost centers.</param>
/// <param name="labels">The labels of the keys.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class MarginReader(
    IRepository<SalesMarginFact> facts,
    IRepository<ControllingCostCenter> centers,
    MarginLabels labels,
    IQueryExecutor executor,
    TimeProvider clock)
{
    private const string Unassigned = "—";

    /// <summary>Reads a checked query string.</summary>
    /// <param name="filter">The query string.</param>
    /// <returns>The selection.</returns>
    public MarginSelection Select(MarginFilter filter) =>
        MarginSelection.Of(filter, DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime));

    /// <summary>Reads the facts of a period that pass the filters of the selection.</summary>
    /// <param name="selection">The selection.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The facts.</returns>
    public Task<IReadOnlyList<SalesMarginFact>> ReadAsync(MarginSelection selection, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(selection);
        return ReadCoreAsync(selection, from, to, cancellationToken);
    }

    /// <summary>Groups facts on a column into labelled rows, not yet ranked.</summary>
    /// <param name="rows">The facts.</param>
    /// <param name="dimension">The dimension.</param>
    /// <param name="column">The column of the dimension.</param>
    /// <param name="tier">The margin tier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public async Task<IReadOnlyList<MarginRowDto>> RowsAsync(IReadOnlyList<SalesMarginFact> rows, string dimension, string column, string tier, CancellationToken cancellationToken)
    {
        var groups = rows.GroupBy(f => MarginFacts.Key(f, column), StringComparer.Ordinal).ToList();
        var names = await labels.ResolveAsync(dimension, groups.ConvertAll(g => g.Key), cancellationToken).ConfigureAwait(false);
        return groups.ConvertAll(g => new MarginRowDto
        {
            Key = g.Key,
            Label = names.GetValueOrDefault(g.Key) ?? (g.Key.Length == 0 ? Unassigned : g.Key),
            Dimension = dimension,
            Metrics = MarginCalculator.Metrics([.. g], tier),
        });
    }

    private async Task<IReadOnlyList<SalesMarginFact>> ReadCoreAsync(MarginSelection selection, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var period = await executor.ToListAsync(facts.Query().Where(f => f.PostingDate >= from && f.PostingDate <= to), cancellationToken).ConfigureAwait(false);
        IReadOnlySet<string> subtree = new HashSet<string>(StringComparer.Ordinal);
        if (selection.Filters.TryGetValue("cost_center_id", out var root))
        {
            var all = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
            subtree = MarginFacts.Subtree(all.ToList(), Guid.Parse(root, CultureInfo.InvariantCulture));
        }

        return [.. period.Where(f => MarginFacts.Matches(f, selection.Filters, subtree))];
    }
}
