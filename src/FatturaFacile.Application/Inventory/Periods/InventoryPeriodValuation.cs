// <copyright file="InventoryPeriodValuation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// The valuation of one item in a warehouse at the moment of a closing.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="ValuationMethod">The valuation method of the item category.</param>
/// <param name="Quantity">The quantity on hand.</param>
/// <param name="UnitCost">The unit cost of the method.</param>
/// <param name="TotalValuation">The quantity at the unit cost.</param>
public sealed record InventoryPeriodValuation(Guid StockItemId, string ValuationMethod, decimal Quantity, decimal UnitCost, decimal TotalValuation);
