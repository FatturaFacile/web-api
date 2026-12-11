// <copyright file="ListStockQuantsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Quants;

/// <summary>
/// Handles <see cref="ListStockQuantsQuery"/>.
/// </summary>
/// <param name="quants">The stock records.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="dtos">The DTO builder.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListStockQuantsQueryHandler(IRepository<StockQuant> quants, BinLocator locator, StockQuantDtoBuilder dtos, IGridQuery gridQuery)
    : IRequestHandler<ListStockQuantsQuery, GridResult<StockQuantDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<StockQuantDto>> Handle(ListStockQuantsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<StockQuantDto>> HandleCoreAsync(ListStockQuantsQuery request, CancellationToken cancellationToken)
    {
        var query = quants.Query();
        if (request.WarehouseFilterRequested)
        {
            var warehouseId = request.WarehouseId ?? Guid.Empty;
            var binIds = await locator.BinIdsOfWarehouseAsync(warehouseId, cancellationToken).ConfigureAwait(false);
            query = query.Where(q => binIds.Contains(q.WarehouseBinId));
        }

        if (request.BinFilterRequested)
        {
            var binId = request.WarehouseBinId ?? Guid.Empty;
            query = query.Where(q => q.WarehouseBinId == binId);
        }

        if (request.ItemFilterRequested)
        {
            var itemId = request.StockItemId ?? Guid.Empty;
            query = query.Where(q => q.StockItemId == itemId);
        }

        if (request.LotFilterRequested)
        {
            var lotId = request.LotId ?? Guid.Empty;
            query = query.Where(q => q.LotId == lotId);
        }

        if (request.AvailableOnly)
        {
            query = query.Where(q => q.QuantityOnHand > q.QuantityReserved);
        }

        var ordered = query.OrderByDescending(q => q.CreatedAt).ThenBy(q => q.Id);
        var page = await gridQuery.ExecuteAsync(ordered, StockQuantListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var built = page.Page is { } rowsOfPage
            ? await dtos.BuildAsync([.. rowsOfPage.Items], cancellationToken).ConfigureAwait(false)
            : [];
        var byId = built.ToDictionary(d => d.Id);
        return page.Map(q => byId[q.Id]);
    }
}
