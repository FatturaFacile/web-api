// <copyright file="PortalInvoiceListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Grid column mappings for customer portal invoices.
/// </summary>
public static class PortalInvoiceListing
{
    /// <summary>Gets the grid columns for portal invoices.</summary>
    public static GridColumnMap<Invoice> Columns { get; } = new GridColumnMap<Invoice>()
        .Add("id", i => i.Id)
        .Add("invoice_number", i => i.InvoiceNumber)
        .Add("date", i => i.Date)
        .Add("due_date", i => i.DueDate)
        .Add("currency", i => i.Currency)
        .Add("total_net", i => i.TotalNet)
        .Add("total_tax", i => i.TotalTax)
        .Add("total_gross", i => i.TotalGross)
        .Add("total_paid", i => i.TotalPaid)
        .Add("payment_status", i => i.PaymentStatus);
}
