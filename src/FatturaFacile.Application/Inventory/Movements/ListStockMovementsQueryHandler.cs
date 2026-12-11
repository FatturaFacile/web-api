// <copyright file="ListStockMovementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Movements;

/// <summary>
/// Handles <see cref="ListStockMovementsQuery"/> (the legacy "StockMovementController@index").
/// </summary>
/// <param name="movements">The stock movements.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListStockMovementsQueryHandler(IRepository<StockMovement> movements, IRepository<StockItem> items, IRepository<WarehouseBin> bins, IGridQuery gridQuery)
    : IRequestHandler<ListStockMovementsQuery, GridResult<StockMovementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<StockMovementDto>> Handle(ListStockMovementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static StockMovementDto ToDto(StockMovement movement, Dictionary<Guid, StockItem> items, Dictionary<Guid, WarehouseBin> bins)
    {
        var item = movement.StockItemId is { } itemId ? items.GetValueOrDefault(itemId) : null;
        var source = movement.SourceLocationId is { } sourceId ? bins.GetValueOrDefault(sourceId) : null;
        var destination = movement.DestinationLocationId is { } destinationId ? bins.GetValueOrDefault(destinationId) : null;
        return StockMovementDtoFactory.From(movement, item, source, destination);
    }

    private async Task<GridResult<StockMovementDto>> HandleCoreAsync(ListStockMovementsQuery request, CancellationToken cancellationToken)
    {
        var query = movements.Query();
        if (request.StockItemRequested)
        {
            var itemId = request.StockItemId ?? Guid.Empty;
            query = query.Where(m => m.StockItemId == itemId);
        }

        if (request.WarehouseRequested)
        {
            var warehouseId = request.WarehouseId ?? Guid.Empty;
            query = query.Where(m => m.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.MovementType))
        {
            var type = request.MovementType;
            query = query.Where(m => m.MovementType == type);
        }

        var ordered = query.OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id);
        var page = await gridQuery.ExecuteAsync(ordered, StockMovementListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var rowsOfPage = page.Page is { } found ? found.Items : [];
        var itemIds = rowsOfPage.Where(m => m.StockItemId.HasValue).Select(m => m.StockItemId!.Value).Distinct().ToArray();
        var binIds = rowsOfPage.SelectMany(m => new[] { m.SourceLocationId, m.DestinationLocationId }).Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToArray();
        var itemById = itemIds.Length == 0 ? [] : (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var binById = binIds.Length == 0 ? [] : (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id);
        return page.Map(m => ToDto(m, itemById, binById));
    }
}
