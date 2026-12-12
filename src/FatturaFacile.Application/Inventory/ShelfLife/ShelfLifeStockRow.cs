// <copyright file="ShelfLifeStockRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// One stock record of a dated lot in a bin with the lot, item, bin and warehouse it belongs to: the row the shelf-life dashboard reads.
/// </summary>
public sealed class ShelfLifeStockRow
{
    /// <summary>
    /// Gets the stock record.
    /// </summary>
    public Guid QuantId { get; init; }

    /// <summary>
    /// Gets the lot.
    /// </summary>
    public Guid LotId { get; init; }

    /// <summary>
    /// Gets the lot number.
    /// </summary>
    public string LotNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets the production date of the lot.
    /// </summary>
    public DateOnly? ProductionDate { get; init; }

    /// <summary>
    /// Gets the best-before date of the lot.
    /// </summary>
    public DateOnly? BestBeforeDate { get; init; }

    /// <summary>
    /// Gets the expiration date of the lot.
    /// </summary>
    public DateOnly? ExpirationDate { get; init; }

    /// <summary>
    /// Gets the removal alert date of the lot.
    /// </summary>
    public DateOnly? RemovalAlertDate { get; init; }

    /// <summary>
    /// Gets the compliance status of the lot.
    /// </summary>
    public string? ComplianceStatus { get; init; }

    /// <summary>
    /// Gets the date that governs the lot.
    /// </summary>
    public DateOnly? GoverningDate { get; init; }

    /// <summary>
    /// Gets the item.
    /// </summary>
    public Guid StockItemId { get; init; }

    /// <summary>
    /// Gets the SKU of the item.
    /// </summary>
    public string Sku { get; init; } = string.Empty;

    /// <summary>
    /// Gets the name of the item.
    /// </summary>
    public string ItemName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the shelf life of the item in days.
    /// </summary>
    public int? ShelfLifeDays { get; init; }

    /// <summary>
    /// Gets the moving average cost of the item.
    /// </summary>
    public decimal MovingAverageCost { get; init; }

    /// <summary>
    /// Gets the standard cost of the item.
    /// </summary>
    public decimal StandardCost { get; init; }

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Guid WarehouseId { get; init; }

    /// <summary>
    /// Gets the name of the warehouse.
    /// </summary>
    public string WarehouseName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the bin.
    /// </summary>
    public Guid BinId { get; init; }

    /// <summary>
    /// Gets the code of the bin.
    /// </summary>
    public string BinCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the type of the zone of the bin.
    /// </summary>
    public string ZoneType { get; init; } = string.Empty;

    /// <summary>
    /// Gets the quantity on hand.
    /// </summary>
    public decimal QuantityOnHand { get; init; }

    /// <summary>
    /// Gets the quantity reserved.
    /// </summary>
    public decimal QuantityReserved { get; init; }
}
