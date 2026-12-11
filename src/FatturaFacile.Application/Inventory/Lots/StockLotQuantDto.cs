// <copyright file="StockLotQuantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// The stock of a lot in one bin.
/// </summary>
/// <param name="Id">The stock record.</param>
/// <param name="WarehouseBinId">The bin.</param>
/// <param name="BinBarcode">The barcode of the bin.</param>
/// <param name="BinCode">The code of the bin.</param>
/// <param name="WarehouseId">The warehouse of the bin.</param>
/// <param name="WarehouseName">The name of the warehouse.</param>
/// <param name="QuantityOnHand">The quantity on hand.</param>
/// <param name="QuantityReserved">The reserved quantity.</param>
/// <param name="QuantityAvailable">The quantity that can still be reserved.</param>
public sealed record StockLotQuantDto(
    Guid Id,
    Guid WarehouseBinId,
    string? BinBarcode,
    string? BinCode,
    Guid? WarehouseId,
    string? WarehouseName,
    decimal QuantityOnHand,
    decimal QuantityReserved,
    decimal QuantityAvailable);
