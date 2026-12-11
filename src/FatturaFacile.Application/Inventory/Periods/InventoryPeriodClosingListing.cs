// <copyright file="InventoryPeriodClosingListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// The columns of the inventory closing list that the grid protocol can sort and filter by.
/// </summary>
public static class InventoryPeriodClosingListing
{
    /// <summary>
    /// Gets the column map.
    /// </summary>
    public static GridColumnMap<InventoryPeriodClosing> Columns { get; } = new GridColumnMap<InventoryPeriodClosing>()
        .Add("id", c => c.Id)
        .Add("warehouse_id", c => c.WarehouseId)
        .Add("period", c => c.Period)
        .Add("status", c => c.Status)
        .Add("accounting_standard", c => c.AccountingStandard)
        .Add("version", c => c.Version)
        .Add("items_count", c => c.ItemsCount)
        .Add("total_quantity", c => (double)c.TotalQuantity)
        .Add("total_valuation", c => (double)c.TotalValuation)
        .Add("closed_at", c => c.ClosedAt)
        .Add("created_at", c => c.CreatedAt);
}
