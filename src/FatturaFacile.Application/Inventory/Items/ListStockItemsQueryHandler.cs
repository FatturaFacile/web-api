// <copyright file="ListStockItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Handles <see cref="ListStockItemsQuery"/> (the legacy "StockItemController::index").
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListStockItemsQueryHandler(IRepository<StockItem> items, IRepository<StockItemCategory> categories, IRepository<StockQuant> quants, IGridQuery gridQuery)
    : IRequestHandler<ListStockItemsQuery, GridResult<StockItemDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<StockItemDto>> Handle(ListStockItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<StockItemDto>> HandleCoreAsync(ListStockItemsQuery request, CancellationToken cancellationToken)
    {
        var query = items.Query();
        if (request.CategoryFilterRequested)
        {
            var categoryId = request.CategoryId ?? Guid.Empty;
            query = query.Where(i => i.CategoryId == categoryId);
        }

        if (!string.IsNullOrEmpty(request.TrackingType))
        {
            var tracking = request.TrackingType;
            query = query.Where(i => i.TrackingType == tracking);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var needle = request.Search.ToUpperInvariant();
            query = query.Where(i => i.Sku.ToUpperInvariant().Contains(needle) || i.Name.ToUpperInvariant().Contains(needle) || (i.BarcodeEan13 != null && i.BarcodeEan13.ToUpperInvariant().Contains(needle)));
        }

        var ordered = query.OrderBy(i => i.Sku).ThenBy(i => i.Id);
        var page = await gridQuery.ExecuteAsync(ordered, StockItemListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var rowsOfPage = page.Page is { } found ? found.Items : [];
        var itemIds = rowsOfPage.Select(i => i.Id).ToArray();
        var categoryIds = rowsOfPage.Select(i => i.CategoryId).Distinct().ToArray();
        var stock = itemIds.Length == 0 ? [] : await quants.ListAsync(q => itemIds.Contains(q.StockItemId), cancellationToken).ConfigureAwait(false);
        var stockByItem = stock.ToLookup(q => q.StockItemId);
        var categoryRows = categoryIds.Length == 0 ? [] : await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var categoryById = categoryRows.ToDictionary(c => c.Id);
        return page.Map(i => StockItemDto.From(i, categoryById.GetValueOrDefault(i.CategoryId), [.. stockByItem[i.Id]], includeQuants: false));
    }
}
