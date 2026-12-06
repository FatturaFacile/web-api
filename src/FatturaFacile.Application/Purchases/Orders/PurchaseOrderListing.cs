// <copyright file="PurchaseOrderListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// Listing rules of the purchase orders: the grid columns.
/// </summary>
public static class PurchaseOrderListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<PurchaseOrder> Columns { get; } = new GridColumnMap<PurchaseOrder>()
        .Add("id", o => o.Id)
        .Add("tenant_id", o => o.TenantId)
        .Add("supplier_id", o => o.SupplierId)
        .Add("purchase_request_id", o => o.PurchaseRequestId)
        .Add("order_number", o => o.OrderNumber)
        .Add("date", o => o.Date)
        .Add("delivery_due_date", o => o.DeliveryDueDate)
        .Add("status", o => o.Status)
        .Add("currency", o => o.Currency)
        .Add("total_net", o => o.TotalNet)
        .Add("total_tax", o => o.TotalTax)
        .Add("total_gross", o => o.TotalGross)
        .Add("order_type", o => o.OrderType)
        .Add("notes", o => o.Notes)
        .Add("created_at", o => o.CreatedAt)
        .Add("updated_at", o => o.UpdatedAt);
}
