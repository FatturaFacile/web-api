// <copyright file="InventoryPeriodLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// The valuation of one item in an inventory closing.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="Name">The name of the item.</param>
/// <param name="ValuationMethod">The valuation method.</param>
/// <param name="QuantityOnHand">The quantity on hand, with four decimals.</param>
/// <param name="UnitCost">The unit cost, with four decimals.</param>
/// <param name="TotalValuation">The total valuation, with two decimals.</param>
public sealed record InventoryPeriodLineDto(Guid StockItemId, string? Sku, string? Name, string ValuationMethod, string QuantityOnHand, string UnitCost, string TotalValuation);
