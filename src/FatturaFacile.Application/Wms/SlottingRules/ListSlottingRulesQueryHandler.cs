// <copyright file="ListSlottingRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Handles <see cref="ListSlottingRulesQuery"/>.
/// </summary>
/// <param name="rules">The slotting rules.</param>
/// <param name="reader">The rule presenter.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListSlottingRulesQueryHandler(IRepository<SlottingRule> rules, SlottingRuleReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListSlottingRulesQuery, GridResult<SlottingRuleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SlottingRuleDto>> Handle(ListSlottingRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<SlottingRule> Narrow(IQueryable<SlottingRule> query, ListSlottingRulesQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(r => r.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.AbcClass))
        {
            var abcClass = request.AbcClass;
            query = query.Where(r => r.AbcClass == abcClass);
        }

        if (WmsRules.ReadBooleanFilter(request.IsActive) is { } active)
        {
            query = query.Where(r => r.IsActive == active);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(r => r.Name.ToUpperInvariant().Contains(term));
        }

        return query;
    }

    private async Task<GridResult<SlottingRuleDto>> HandleCoreAsync(ListSlottingRulesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(rules.Query(), request).OrderBy(r => r.Priority).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(source, SlottingRuleGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<SlottingRuleDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<SlottingRuleDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
