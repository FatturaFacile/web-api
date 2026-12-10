// <copyright file="InventoryBookRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// A row of an inventory book: one item in one warehouse and lot.
/// </summary>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="Name">The name of the item.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="WarehouseId">The warehouse, if the bin has one.</param>
/// <param name="WarehouseCode">The code of the warehouse.</param>
/// <param name="LotNumber">The lot number, if any.</param>
/// <param name="Quantity">The quantity, four decimals.</param>
/// <param name="UnitCost">The unit cost, four decimals.</param>
/// <param name="TotalValue">The value, two decimals.</param>
/// <param name="ValuationMethod">The valuation method.</param>
public sealed record InventoryBookRowDto(
    string Sku,
    string Name,
    string Uom,
    Guid? WarehouseId,
    string? WarehouseCode,
    string? LotNumber,
    string Quantity,
    string UnitCost,
    string TotalValue,
    string ValuationMethod);
