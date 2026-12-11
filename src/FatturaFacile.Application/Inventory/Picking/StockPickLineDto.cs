// <copyright file="StockPickLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// One stop of a pick list.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="StockPickListId">The pick list.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="WarehouseBinId">The bin to pick from.</param>
/// <param name="LotId">The lot, if any.</param>
/// <param name="QuantityToPick">The quantity to pick.</param>
/// <param name="QuantityPicked">The quantity picked.</param>
/// <param name="Status">The status: "pending", "picked", "shorted" or "cancelled".</param>
/// <param name="SequenceNumber">The position in the walk.</param>
/// <param name="StockReservationId">The reservation the stop follows, if any.</param>
/// <param name="KitProductId">The kit the item belongs to, if any.</param>
/// <param name="PickedAt">When the stop was picked.</param>
/// <param name="PickedByUserId">The user that picked the stop.</param>
/// <param name="DestinationBinId">The bin the goods were taken to.</param>
/// <param name="Item">The summary of the stock item.</param>
/// <param name="Bin">The summary of the bin to pick from.</param>
/// <param name="Lot">The summary of the lot, if any.</param>
/// <param name="CreatedAt">When the line was created.</param>
/// <param name="UpdatedAt">When the line was last changed.</param>
public sealed record StockPickLineDto(
    Guid Id,
    Guid StockPickListId,
    Guid StockItemId,
    Guid WarehouseBinId,
    Guid? LotId,
    decimal QuantityToPick,
    decimal QuantityPicked,
    string Status,
    int SequenceNumber,
    Guid? StockReservationId,
    Guid? KitProductId,
    DateTime? PickedAt,
    Guid? PickedByUserId,
    Guid? DestinationBinId,
    PickItemRefDto? Item,
    PickBinRefDto? Bin,
    PickLotRefDto? Lot,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Builds the DTO of a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="item">The stock item.</param>
    /// <param name="bin">The bin.</param>
    /// <param name="lot">The lot.</param>
    /// <returns>The DTO.</returns>
    public static StockPickLineDto From(StockPickLine line, StockItem? item, WarehouseBin? bin, StockLot? lot)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new StockPickLineDto(
            line.Id,
            line.StockPickListId,
            line.StockItemId,
            line.WarehouseBinId,
            line.LotId,
            line.QuantityToPick,
            line.QuantityPicked,
            line.Status,
            line.SequenceNumber,
            line.StockReservationId,
            line.KitProductId,
            line.PickedAt,
            line.PickedByUserId,
            line.DestinationBinId,
            item is null ? null : new PickItemRefDto(item.Id, item.Sku, item.Name),
            bin is null ? null : new PickBinRefDto(bin.Id, bin.Code, bin.Barcode),
            lot is null ? null : new PickLotRefDto(lot.Id, lot.LotNumber, lot.ExpirationDate),
            line.CreatedAt,
            line.UpdatedAt);
    }
}
