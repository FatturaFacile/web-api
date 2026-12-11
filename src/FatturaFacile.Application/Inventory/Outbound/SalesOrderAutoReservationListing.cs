// <copyright file="SalesOrderAutoReservationListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// The columns of the grid of the sales order reservation runs.
/// </summary>
public static class SalesOrderAutoReservationListing
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and list the values of.
    /// </summary>
    public static GridColumnMap<SalesOrderAutoReservation> Columns { get; } = new GridColumnMap<SalesOrderAutoReservation>()
        .Add("id", r => r.Id)
        .Add("sales_order_id", r => r.SalesOrderId)
        .Add("warehouse_id", r => r.WarehouseId)
        .Add("status", r => r.Status)
        .Add("reserved_lines", r => r.ReservedLines)
        .Add("short_lines", r => r.ShortLines)
        .Add("short_quantity", r => r.ShortQuantity)
        .Add("attempts", r => r.Attempts)
        .Add("processed_at", r => r.ProcessedAt);
}
