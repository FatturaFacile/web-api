// <copyright file="TransferOrderListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// The columns of the grid of the transfer orders.
/// </summary>
public static class TransferOrderListing
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and list the values of.
    /// </summary>
    public static GridColumnMap<TransferOrder> Columns { get; } = new GridColumnMap<TransferOrder>()
        .Add("id", o => o.Id)
        .Add("transfer_number", o => o.TransferNumber)
        .Add("source_warehouse_id", o => o.SourceWarehouseId)
        .Add("destination_warehouse_id", o => o.DestinationWarehouseId)
        .Add("status", o => o.Status)
        .Add("purpose", o => o.Purpose)
        .Add("is_inter_company", o => o.IsInterCompany)
        .Add("requested_date", o => o.RequestedDate)
        .Add("shipped_at", o => o.ShippedAt)
        .Add("received_at", o => o.ReceivedAt)
        .Add("created_at", o => o.CreatedAt);
}
