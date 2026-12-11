// <copyright file="RepairOrderListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// The columns of the grid of the repair orders.
/// </summary>
public static class RepairOrderListing
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and list the values of.
    /// </summary>
    public static GridColumnMap<RepairOrder> Columns { get; } = new GridColumnMap<RepairOrder>()
        .Add("id", r => r.Id)
        .Add("repair_number", r => r.RepairNumber)
        .Add("stock_serial_number_id", r => r.StockSerialNumberId)
        .Add("stock_item_id", r => r.StockItemId)
        .Add("contact_id", r => r.ContactId)
        .Add("is_under_warranty", r => r.IsUnderWarranty)
        .Add("status", r => r.Status)
        .Add("labour_amount", r => r.LabourAmount)
        .Add("parts_amount", r => r.PartsAmount)
        .Add("received_at", r => r.ReceivedAt)
        .Add("delivered_at", r => r.DeliveredAt)
        .Add("created_at", r => r.CreatedAt);
}
