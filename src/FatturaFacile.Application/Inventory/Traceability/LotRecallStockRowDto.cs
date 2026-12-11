// <copyright file="LotRecallStockRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// The stock a lot holds in one bin, in a recall dossier.
/// </summary>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="WarehouseCode">The code of the warehouse.</param>
/// <param name="WarehouseName">The name of the warehouse.</param>
/// <param name="WarehouseBinId">The bin.</param>
/// <param name="BinBarcode">The barcode of the bin.</param>
/// <param name="BinCode">The code of the bin.</param>
/// <param name="ZoneType">The type of the zone of the bin.</param>
/// <param name="OnHand">The quantity on hand.</param>
/// <param name="Reserved">The quantity reserved.</param>
/// <param name="Available">The quantity available (on hand minus reserved).</param>
public sealed record LotRecallStockRowDto(
    Guid? WarehouseId,
    string? WarehouseCode,
    string? WarehouseName,
    Guid WarehouseBinId,
    string? BinBarcode,
    string? BinCode,
    string? ZoneType,
    decimal OnHand,
    decimal Reserved,
    decimal Available);
