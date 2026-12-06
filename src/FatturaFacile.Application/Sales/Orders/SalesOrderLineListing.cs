// <copyright file="SalesOrderLineListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Listing rules of the cross-order lines: the grid columns.
/// </summary>
public static class SalesOrderLineListing
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SalesOrderLineRow> Columns { get; } = new GridColumnMap<SalesOrderLineRow>()
        .Add("id", r => r.Id)
        .Add("sales_order_id", r => r.SalesOrderId)
        .Add("order_number", r => r.OrderNumber)
        .Add("order_date", r => r.OrderDate)
        .Add("contact_id", r => r.ContactId)
        .Add("product_id", r => r.ProductId)
        .Add("description", r => r.Description)
        .Add("created_at", r => r.CreatedAt);
}
