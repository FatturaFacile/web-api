// <copyright file="PortalMovementRequestListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Portal;

/// <summary>
/// The columns of the grid of the customer movement requests.
/// </summary>
public static class PortalMovementRequestListing
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and list the values of.
    /// </summary>
    public static GridColumnMap<PortalMovementRequest> Columns { get; } = new GridColumnMap<PortalMovementRequest>()
        .Add("id", r => r.Id)
        .Add("contact_id", r => r.ContactId)
        .Add("warehouse_id", r => r.WarehouseId)
        .Add("stock_item_id", r => r.StockItemId)
        .Add("lot_id", r => r.LotId)
        .Add("request_type", r => r.RequestType)
        .Add("quantity", r => r.Quantity)
        .Add("requested_date", r => r.RequestedDate)
        .Add("status", r => r.Status)
        .Add("decided_by", r => r.DecidedBy)
        .Add("decided_at", r => r.DecidedAt)
        .Add("created_at", r => r.CreatedAt);
}
