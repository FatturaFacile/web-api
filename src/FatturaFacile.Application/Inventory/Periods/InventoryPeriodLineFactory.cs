// <copyright file="InventoryPeriodLineFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Book;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Builds the DTO of a closing line.
/// </summary>
public static class InventoryPeriodLineFactory
{
    /// <summary>
    /// Builds the DTO of a closing line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="item">The stock item of the line, if found.</param>
    /// <returns>The DTO.</returns>
    public static InventoryPeriodLineDto From(InventoryPeriodClosingLine line, StockItem? item)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new InventoryPeriodLineDto(
            line.StockItemId,
            item?.Sku,
            item?.Name,
            line.ValuationMethod,
            InventoryBookSerializer.Four(line.QuantityOnHand),
            InventoryBookSerializer.Four(line.UnitCost),
            InventoryBookSerializer.Two(line.TotalValuation));
    }
}
