// <copyright file="StockMovementDtoFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Movements;

/// <summary>
/// Builds the DTO of a stock movement.
/// </summary>
public static class StockMovementDtoFactory
{
    /// <summary>
    /// Builds the DTO of a movement with its item and bins.
    /// </summary>
    /// <param name="movement">The movement.</param>
    /// <param name="item">The stock item, if it is known.</param>
    /// <param name="source">The bin the stock left, if any.</param>
    /// <param name="destination">The bin the stock entered, if any.</param>
    /// <returns>The DTO.</returns>
    public static StockMovementDto From(StockMovement movement, StockItem? item, WarehouseBin? source, WarehouseBin? destination)
    {
        ArgumentNullException.ThrowIfNull(movement);
        var quantity = Math.Abs(movement.Quantity);
        var leaves = movement.SourceLocationId is not null && movement.DestinationLocationId is null;
        return new StockMovementDto(
            movement.Id,
            movement.Id.ToString("N", CultureInfo.InvariantCulture)[..8],
            movement.WarehouseId,
            movement.StockItemId,
            movement.SourceLocationId,
            movement.DestinationLocationId,
            movement.MovementType,
            quantity,
            leaves ? -quantity : quantity,
            movement.UnitCost,
            movement.TotalValuation,
            movement.LotId,
            StockSerialNumberId: null,
            movement.OriginDocumentType ?? movement.ReferenceType,
            movement.OriginDocumentId ?? movement.ReferenceId,
            movement.ExecutedByUserId,
            movement.Notes,
            item is null ? null : new StockMovementItemDto(item.Id, item.Sku, item.Name, item.Uom),
            source is null ? null : new StockMovementBinDto(source.Id, source.Code, source.Barcode, source.BinType),
            destination is null ? null : new StockMovementBinDto(destination.Id, destination.Code, destination.Barcode, destination.BinType),
            movement.CreatedAt);
    }
}
