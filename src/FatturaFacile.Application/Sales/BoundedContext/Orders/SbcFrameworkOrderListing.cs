// <copyright file="SbcFrameworkOrderListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Orders;

/// <summary>
/// Listing rules of the framework or sales order records: the grid columns and the order.
/// </summary>
public sealed class SbcFrameworkOrderListing : ISbcListing<SbcFrameworkOrder>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcFrameworkOrder> Columns { get; } = new GridColumnMap<SbcFrameworkOrder>()
        .Add("id", e => e.Id)
        .Add("framework_order_id", e => e.FrameworkOrderId)
        .Add("dossier_id", e => e.DossierId)
        .Add("quote_id", e => e.QuoteId)
        .Add("order_number", e => e.OrderNumber)
        .Add("order_kind", e => e.OrderKind)
        .Add("currency", e => e.Currency)
        .Add("ceiling_amount", e => e.CeilingAmount)
        .Add("released_amount", e => e.ReleasedAmount)
        .Add("remaining_ceiling", e => e.RemainingCeiling)
        .Add("valid_from", e => e.ValidFrom)
        .Add("valid_to", e => e.ValidTo)
        .Add("atp_qty", e => e.AtpQty)
        .Add("ctp_qty", e => e.CtpQty)
        .Add("requested_qty", e => e.RequestedQty)
        .Add("reserved_stock_qty", e => e.ReservedStockQty)
        .Add("shipped_qty", e => e.ShippedQty)
        .Add("backorder_qty", e => e.BackorderQty)
        .Add("total_amount", e => e.TotalAmount)
        .Add("fulfillment_status", e => e.FulfillmentStatus)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcFrameworkOrder> Order(IQueryable<SbcFrameworkOrder> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
