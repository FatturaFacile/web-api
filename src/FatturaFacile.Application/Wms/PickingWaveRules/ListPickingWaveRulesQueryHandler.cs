// <copyright file="ListPickingWaveRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Handles <see cref="ListPickingWaveRulesQuery"/>.
/// </summary>
/// <param name="rules">The picking wave rules.</param>
/// <param name="reader">The rule presenter.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListPickingWaveRulesQueryHandler(IRepository<PickingWaveRule> rules, PickingWaveRuleReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListPickingWaveRulesQuery, GridResult<PickingWaveRuleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PickingWaveRuleDto>> Handle(ListPickingWaveRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<PickingWaveRule> Narrow(IQueryable<PickingWaveRule> query, ListPickingWaveRulesQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(r => r.WarehouseId == warehouseId);
        }

        if (WmsRules.ReadBooleanFilter(request.IsActive) is { } active)
        {
            query = query.Where(r => r.IsActive == active);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(r => r.Name.ToUpperInvariant().Contains(term) || r.Code.ToUpperInvariant().Contains(term));
        }

        return query;
    }

    private async Task<GridResult<PickingWaveRuleDto>> HandleCoreAsync(ListPickingWaveRulesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(rules.Query(), request).OrderBy(r => r.Priority).ThenBy(r => r.Name).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(source, PickingWaveRuleGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PickingWaveRuleDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<PickingWaveRuleDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
