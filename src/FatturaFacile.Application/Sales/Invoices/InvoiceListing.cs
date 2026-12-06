// <copyright file="InvoiceListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Listing rules of the invoices: the grid columns.
/// </summary>
public static class InvoiceListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<Invoice> Columns { get; } = new GridColumnMap<Invoice>()
        .Add("id", i => i.Id)
        .Add("tenant_id", i => i.TenantId)
        .Add("contact_id", i => i.ContactId)
        .Add("invoice_type", i => i.InvoiceType)
        .Add("invoice_number", i => i.InvoiceNumber)
        .Add("fiscal_year", i => i.FiscalYear)
        .Add("sequential_number", i => i.SequentialNumber)
        .Add("date", i => i.Date)
        .Add("due_date", i => i.DueDate)
        .Add("currency", i => i.Currency)
        .Add("exchange_rate", i => i.ExchangeRate)
        .Add("payment_term_id", i => i.PaymentTermId)
        .Add("subtotal", i => i.Subtotal)
        .Add("discount_amount", i => i.DiscountAmount)
        .Add("total_net", i => i.TotalNet)
        .Add("total_tax", i => i.TotalTax)
        .Add("total_gross", i => i.TotalGross)
        .Add("total_paid", i => i.TotalPaid)
        .Add("status", i => i.Status)
        .Add("payment_status", i => i.PaymentStatus)
        .Add("jurisdiction", i => i.Jurisdiction)
        .Add("locale", i => i.Locale)
        .Add("proforma_id", i => i.ProformaId)
        .Add("sales_order_id", i => i.SalesOrderId)
        .Add("delivery_note_id", i => i.DeliveryNoteId)
        .Add("quote_id", i => i.QuoteId)
        .Add("related_invoice_id", i => i.RelatedInvoiceId)
        .Add("is_deposit", i => i.IsDeposit)
        .Add("split_payment", i => i.SplitPayment)
        .Add("reverse_charge", i => i.ReverseCharge)
        .Add("incoterm", i => i.Incoterm)
        .Add("posted_at", i => i.PostedAt)
        .Add("created_at", i => i.CreatedAt)
        .Add("updated_at", i => i.UpdatedAt);
}
