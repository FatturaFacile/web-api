// <copyright file="ListConsolidationGroupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="ListConsolidationGroupsQuery"/>: the groups by name, each with its members.
/// </summary>
/// <param name="groups">The group repository.</param>
/// <param name="store">The group store.</param>
/// <param name="gridQuery">The grid pipeline.</param>
public sealed class ListConsolidationGroupsQueryHandler(IRepository<ConsolidationGroup> groups, ConsolidationGroupStore store, IGridQuery gridQuery)
    : IRequestHandler<ListConsolidationGroupsQuery, GridResult<ConsolidationGroupDto>>
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and group by.
    /// </summary>
    public static GridColumnMap<ConsolidationGroup> Columns { get; } = new GridColumnMap<ConsolidationGroup>()
        .Add("id", g => g.Id)
        .Add("name", g => g.Name)
        .Add("group_currency", g => g.GroupCurrency)
        .Add("goodwill_method", g => g.GoodwillMethod)
        .Add("is_active", g => g.IsActive)
        .Add("created_at", g => g.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ConsolidationGroupDto>> Handle(ListConsolidationGroupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ConsolidationGroupDto>> HandleCoreAsync(ListConsolidationGroupsQuery request, CancellationToken cancellationToken)
    {
        var page = await gridQuery.ExecuteAsync(groups.Query().OrderBy(g => g.Name), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var dtos = await store.PresentManyAsync([.. page.Page?.Items ?? []], cancellationToken).ConfigureAwait(false);
        var byId = dtos.ToDictionary(d => d.Id);
        return page.Map(g => byId[g.Id]);
    }
}
