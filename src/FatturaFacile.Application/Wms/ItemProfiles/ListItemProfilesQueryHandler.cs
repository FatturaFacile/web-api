// <copyright file="ListItemProfilesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ItemProfiles;

/// <summary>
/// Handles <see cref="ListItemProfilesQuery"/>.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="reader">The presenter.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListItemProfilesQueryHandler(IRepository<StockItem> items, IRepository<ItemLogisticsProfile> profiles, ItemProfileReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListItemProfilesQuery, GridResult<ItemProfileDto>>
{
    /// <inheritdoc />
    public Task<GridResult<ItemProfileDto>> Handle(ListItemProfilesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<StockItem> Narrow(IQueryable<StockItem> query, IQueryable<ItemLogisticsProfile> complete, ListItemProfilesQuery request)
    {
        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(i => i.Sku.ToUpperInvariant().Contains(term) || i.Name.ToUpperInvariant().Contains(term));
        }

        if (WmsRules.ReadBooleanFilter(request.Missing) is true)
        {
            query = query.Where(i => !complete.Any(p => p.StockItemId == i.Id));
        }

        return query;
    }

    private async Task<GridResult<ItemProfileDto>> HandleCoreAsync(ListItemProfilesQuery request, CancellationToken cancellationToken)
    {
        var complete = profiles.Query().Where(p => p.LengthCm != null && p.WidthCm != null && p.HeightCm != null);
        var source = Narrow(items.Query().Where(i => i.IsActive), complete, request).OrderBy(i => i.Sku).ThenBy(i => i.Id);
        var result = await gridQuery.ExecuteAsync(source, ItemProfileGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ItemProfileDto>(values);
        }

        var page = result.Page!;
        var lines = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<ItemProfileDto>(lines, page.Total, page.CurrentPage, page.PerPage));
    }
}
