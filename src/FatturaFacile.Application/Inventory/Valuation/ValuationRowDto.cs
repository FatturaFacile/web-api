// <copyright file="ValuationRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The valuation of one item in one warehouse.
/// </summary>
/// <param name="StockItemId">The item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="Name">The name of the item.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Quantity">The quantity held.</param>
/// <param name="UnitCost">The unit cost of the method.</param>
/// <param name="Value">The quantity at the unit cost.</param>
/// <param name="ValuationMethod">The method that valued the item.</param>
/// <param name="CostSource">Where the unit cost comes from.</param>
public sealed record ValuationRowDto(
    Guid StockItemId,
    string Sku,
    string Name,
    Guid WarehouseId,
    decimal Quantity,
    decimal UnitCost,
    decimal Value,
    string ValuationMethod,
    string CostSource);
