// <copyright file="SalesOrderListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Listing rules of the sales orders: the grid columns.
/// </summary>
public static class SalesOrderListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<SalesOrder> Columns { get; } = new GridColumnMap<SalesOrder>()
        .Add("id", o => o.Id)
        .Add("tenant_id", o => o.TenantId)
        .Add("contact_id", o => o.ContactId)
        .Add("quote_id", o => o.QuoteId)
        .Add("order_number", o => o.OrderNumber)
        .Add("date", o => o.Date)
        .Add("due_date", o => o.DueDate)
        .Add("currency", o => o.Currency)
        .Add("subtotal", o => o.Subtotal)
        .Add("discount_amount", o => o.DiscountAmount)
        .Add("total_net", o => o.TotalNet)
        .Add("total_tax", o => o.TotalTax)
        .Add("total_gross", o => o.TotalGross)
        .Add("status", o => o.Status)
        .Add("notes", o => o.Notes)
        .Add("price_list_id", o => o.PriceListId)
        .Add("credit_status", o => o.CreditStatus)
        .Add("inventory_status", o => o.InventoryStatus)
        .Add("fulfillment_status", o => o.FulfillmentStatus)
        .Add("billing_status", o => o.BillingStatus)
        .Add("payment_terms", o => o.PaymentTerms)
        .Add("shipping_method", o => o.ShippingMethod)
        .Add("confirmed_at", o => o.ConfirmedAt)
        .Add("incoterm", o => o.Incoterm)
        .Add("incoterm_place", o => o.IncotermPlace)
        .Add("created_at", o => o.CreatedAt)
        .Add("updated_at", o => o.UpdatedAt);
}
