// <copyright file="SalesReturnListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Listing rules of the sales returns: the grid columns.
/// </summary>
public static class SalesReturnListing
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SalesReturn> Columns { get; } = new GridColumnMap<SalesReturn>()
        .Add("id", r => r.Id)
        .Add("return_number", r => r.ReturnNumber)
        .Add("date", r => r.Date)
        .Add("status", r => r.Status)
        .Add("contact_id", r => r.ContactId)
        .Add("sales_order_id", r => r.SalesOrderId)
        .Add("delivery_note_id", r => r.DeliveryNoteId)
        .Add("invoice_id", r => r.InvoiceId)
        .Add("reason", r => r.Reason)
        .Add("created_at", r => r.CreatedAt);
}
