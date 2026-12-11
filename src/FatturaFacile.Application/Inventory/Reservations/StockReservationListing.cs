// <copyright file="StockReservationListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// The columns of the grid of the stock reservations.
/// </summary>
public static class StockReservationListing
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and list the values of.
    /// </summary>
    public static GridColumnMap<StockReservation> Columns { get; } = new GridColumnMap<StockReservation>()
        .Add("id", r => r.Id)
        .Add("stock_item_id", r => r.StockItemId)
        .Add("warehouse_id", r => r.WarehouseId)
        .Add("source_document_type", r => r.ReservedForType)
        .Add("source_document_id", r => r.ReservedForId)
        .Add("quantity_reserved", r => r.Quantity)
        .Add("status", r => r.Status)
        .Add("expires_at", r => r.ExpiresAt)
        .Add("created_at", r => r.CreatedAt);
}
