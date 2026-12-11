// <copyright file="StockQuantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Quants;

/// <summary>
/// A stock record: what a bin holds of an item (and lot) and how much of it is reserved (the legacy "StockQuantResource").
/// </summary>
/// <param name="Id">The stock record.</param>
/// <param name="WarehouseBinId">The bin that holds the stock.</param>
/// <param name="StockItemId">The item that is held.</param>
/// <param name="LotId">The lot of the stock, if it is lot tracked.</param>
/// <param name="Quantity">The quantity on hand.</param>
/// <param name="ReservedQuantity">The quantity held for pick lists and reservations.</param>
/// <param name="AvailableQuantity">The quantity on hand that is not held.</param>
/// <param name="Bin">The code and barcode of the bin.</param>
/// <param name="Item">The SKU and name of the item.</param>
/// <param name="Lot">The number and expiry of the lot.</param>
/// <param name="CreatedAt">When the record was created.</param>
/// <param name="UpdatedAt">When the record last changed.</param>
public sealed record StockQuantDto(
    Guid Id,
    Guid WarehouseBinId,
    Guid StockItemId,
    Guid? LotId,
    decimal Quantity,
    decimal ReservedQuantity,
    decimal AvailableQuantity,
    PickBinRefDto? Bin,
    PickItemRefDto? Item,
    PickLotRefDto? Lot,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Maps a stock record.
    /// </summary>
    /// <param name="quant">The stock record.</param>
    /// <param name="bin">The bin.</param>
    /// <param name="item">The item.</param>
    /// <param name="lot">The lot.</param>
    /// <returns>The DTO.</returns>
    public static StockQuantDto From(StockQuant quant, WarehouseBin? bin, StockItem? item, StockLot? lot)
    {
        ArgumentNullException.ThrowIfNull(quant);
        return new StockQuantDto(
            quant.Id,
            quant.WarehouseBinId,
            quant.StockItemId,
            quant.LotId,
            quant.QuantityOnHand,
            quant.QuantityReserved,
            quant.QuantityAvailable,
            bin is null ? null : new PickBinRefDto(bin.Id, bin.Code, bin.Barcode),
            item is null ? null : new PickItemRefDto(item.Id, item.Sku, item.Name),
            lot is null ? null : new PickLotRefDto(lot.Id, lot.LotNumber, lot.ExpirationDate),
            quant.CreatedAt,
            quant.UpdatedAt);
    }
}
