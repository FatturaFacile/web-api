// <copyright file="ShelfLifeDashboardRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// A lot in a bin as the shelf-life dashboard shows it.
/// </summary>
/// <param name="QuantId">The stock record.</param>
/// <param name="LotId">The lot.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="WarehouseName">The name of the warehouse.</param>
/// <param name="BinId">The bin.</param>
/// <param name="BinCode">The code of the bin.</param>
/// <param name="ZoneType">The type of the zone of the bin.</param>
/// <param name="QuantityOnHand">The quantity on hand.</param>
/// <param name="QuantityReserved">The quantity reserved.</param>
/// <param name="StockValue">The value of the quantity on hand.</param>
/// <param name="ProductionDate">The production date of the lot.</param>
/// <param name="BestBeforeDate">The best-before date of the lot.</param>
/// <param name="ExpirationDate">The expiration date of the lot.</param>
/// <param name="RemovalAlertDate">The removal alert date of the lot.</param>
/// <param name="ComplianceStatus">The compliance status of the lot.</param>
/// <param name="IsQuarantinedLocation">Whether the bin is in a quarantine or scrap zone.</param>
/// <param name="RemainingDays">The days left (negative when expired).</param>
/// <param name="TotalDays">The days of the whole shelf life, when known.</param>
/// <param name="ResidualPercent">The share of the shelf life left, when the total is known.</param>
/// <param name="TrafficLight">The traffic-light class.</param>
public sealed record ShelfLifeDashboardRowDto(
    Guid QuantId,
    Guid LotId,
    string LotNumber,
    Guid StockItemId,
    string Sku,
    string ItemName,
    Guid WarehouseId,
    string WarehouseName,
    Guid BinId,
    string BinCode,
    string ZoneType,
    [property: FixedScaleDecimal(4)] decimal QuantityOnHand,
    [property: FixedScaleDecimal(4)] decimal QuantityReserved,
    [property: FixedScaleDecimal(4)] decimal StockValue,
    DateOnly? ProductionDate,
    DateOnly? BestBeforeDate,
    DateOnly? ExpirationDate,
    DateOnly? RemovalAlertDate,
    string? ComplianceStatus,
    bool IsQuarantinedLocation,
    int? RemainingDays,
    int? TotalDays,
    decimal? ResidualPercent,
    string? TrafficLight);
