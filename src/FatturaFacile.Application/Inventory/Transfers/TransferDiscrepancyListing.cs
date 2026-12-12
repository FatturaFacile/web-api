// <copyright file="TransferDiscrepancyListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// The columns a grid request can sort, filter and pick values from on the transfer discrepancies.
/// </summary>
public static class TransferDiscrepancyListing
{
    /// <summary>
    /// Gets the column map.
    /// </summary>
    public static GridColumnMap<TransferDiscrepancy> Columns { get; } = new GridColumnMap<TransferDiscrepancy>()
        .Add("id", d => d.Id)
        .Add("transfer_order_id", d => d.TransferOrderId)
        .Add("transfer_order_line_id", d => d.TransferOrderLineId)
        .Add("stock_item_id", d => d.StockItemId)
        .Add("discrepancy_qty", d => d.DiscrepancyQty)
        .Add("shortage_qty", d => d.ShortageQty)
        .Add("damage_qty", d => d.DamageQty)
        .Add("status", d => d.Status)
        .Add("resolved_at", d => d.ResolvedAt)
        .Add("created_at", d => d.CreatedAt);
}
