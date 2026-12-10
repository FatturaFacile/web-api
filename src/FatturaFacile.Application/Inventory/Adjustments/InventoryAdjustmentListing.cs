// <copyright file="InventoryAdjustmentListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// The columns of the stock adjustment grid.
/// </summary>
public static class InventoryAdjustmentListing
{
    /// <summary>
    /// Gets the sortable and filterable columns.
    /// </summary>
    public static GridColumnMap<InventoryAdjustment> Columns { get; } = new GridColumnMap<InventoryAdjustment>()
        .Add("id", a => a.Id)
        .Add("warehouse_id", a => a.WarehouseId)
        .Add("adjustment_number", a => a.AdjustmentNumber)
        .Add("reason", a => a.Reason)
        .Add("status", a => a.Status)
        .Add("net_valuation_change", a => (double)a.NetValuationChange)
        .Add("is_locked", a => a.IsLocked)
        .Add("created_by", a => a.CreatedByUserId)
        .Add("approved_by", a => a.ApprovedBy)
        .Add("approved_at", a => a.ApprovedAt)
        .Add("created_at", a => a.CreatedAt);
}
