// <copyright file="ListWaveRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Handles <see cref="ListWaveRulesQuery"/>.
/// </summary>
/// <param name="rules">The wave rules.</param>
/// <param name="reader">The rule presenter.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListWaveRulesQueryHandler(IRepository<WaveRule> rules, WaveRuleReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListWaveRulesQuery, GridResult<WaveRuleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<WaveRuleDto>> Handle(ListWaveRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<WaveRule> Narrow(IQueryable<WaveRule> query, ListWaveRulesQuery request)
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
            query = query.Where(r => r.Name.ToUpperInvariant().Contains(term));
        }

        return query;
    }

    private async Task<GridResult<WaveRuleDto>> HandleCoreAsync(ListWaveRulesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(rules.Query(), request).OrderBy(r => r.Priority).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(source, WaveRuleGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<WaveRuleDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<WaveRuleDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
