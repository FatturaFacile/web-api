// <copyright file="BackorderListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Listing rules of the backorders: the grid columns.
/// </summary>
public static class BackorderListing
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<BackorderLineRow> Columns { get; } = new GridColumnMap<BackorderLineRow>()
        .Add("sales_order_item_id", r => r.Id)
        .Add("sales_order_id", r => r.SalesOrderId)
        .Add("order_number", r => r.OrderNumber)
        .Add("order_date", r => r.OrderDate)
        .Add("order_status", r => r.OrderStatus)
        .Add("contact_id", r => r.ContactId)
        .Add("product_id", r => r.ProductId)
        .Add("description", r => r.Description);
}
