// <copyright file="AllocationOverrideLogListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The columns of the grid of the override log.
/// </summary>
public static class AllocationOverrideLogListing
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and list the values of.
    /// </summary>
    public static GridColumnMap<AllocationOverrideLog> Columns { get; } = new GridColumnMap<AllocationOverrideLog>()
        .Add("id", l => l.Id)
        .Add("authorized_at", l => l.AuthorizedAt)
        .Add("stock_item_id", l => l.StockItemId)
        .Add("selected_lot_id", l => l.SelectedLotId)
        .Add("sales_order_id", l => l.SalesOrderId)
        .Add("pick_list_id", l => l.PickListId)
        .Add("violation_type", l => l.ViolationType)
        .Add("enforcement_mode", l => l.EnforcementMode)
        .Add("override_reason_code", l => l.OverrideReasonCode)
        .Add("authorized_by_user_id", l => l.AuthorizedByUserId);
}
