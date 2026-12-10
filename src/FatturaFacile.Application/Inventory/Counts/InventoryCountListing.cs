// <copyright file="InventoryCountListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The columns of the count session grid.
/// </summary>
public static class InventoryCountListing
{
    /// <summary>
    /// Gets the sortable and filterable columns.
    /// </summary>
    public static GridColumnMap<InventoryCountSession> Columns { get; } = new GridColumnMap<InventoryCountSession>()
        .Add("id", s => s.Id)
        .Add("warehouse_id", s => s.WarehouseId)
        .Add("session_number", s => s.SessionNumber)
        .Add("count_type", s => s.CountType)
        .Add("status", s => s.Status)
        .Add("scheduled_date", s => s.ScheduledDate)
        .Add("is_blind", s => s.IsBlind)
        .Add("freezes_stock", s => s.FreezesStock)
        .Add("assigned_to", s => s.AssignedTo)
        .Add("created_at", s => s.CreatedAt);
}
