// <copyright file="OpenItemFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Tells which invoices count as open receivables and payables in the forecasts and the KPIs.
/// </summary>
public static class OpenItemFilters
{
    /// <summary>
    /// Tells whether an invoice is an issued document: not a proforma and not a draft.
    /// </summary>
    /// <param name="invoice">The customer invoice.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsIssued(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return !invoice.IsProforma && !string.Equals(invoice.Status, InvoiceStatuses.Draft, StringComparison.Ordinal);
    }

    /// <summary>
    /// Tells whether an invoice can be collected: issued, and not a credit note. Its open balance is checked apart.
    /// </summary>
    /// <param name="invoice">The customer invoice.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsCollectable(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return IsIssued(invoice) && !invoice.IsCreditNote;
    }

    /// <summary>
    /// Tells whether a supplier document is a credit note.
    /// </summary>
    /// <param name="invoice">The supplier invoice.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsCreditNote(PassiveInvoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return string.Equals(invoice.DocumentType, PassiveInvoiceStatuses.CreditNoteDocumentType, StringComparison.Ordinal);
    }
}
