// <copyright file="ListConsolidationRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="ListConsolidationRunsQuery"/>: the runs of the group without their adjustments, the latest period first.
/// </summary>
/// <param name="groups">The group store.</param>
/// <param name="store">The run store.</param>
public sealed class ListConsolidationRunsQueryHandler(ConsolidationGroupStore groups, ConsolidationRunStore store)
    : IRequestHandler<ListConsolidationRunsQuery, IReadOnlyList<ConsolidationRunDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ConsolidationRunDto>> Handle(ListConsolidationRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ConsolidationRunDto>> HandleCoreAsync(ListConsolidationRunsQuery query, CancellationToken cancellationToken)
    {
        var group = await groups.GetAsync(query.GroupId, cancellationToken).ConfigureAwait(false);
        var rows = await store.ListAsync(group.Id, query.FiscalPeriodId, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => ConsolidationRunDto.From(r, adjustments: null))];
    }
}
