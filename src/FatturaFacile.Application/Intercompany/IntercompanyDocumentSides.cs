// <copyright file="IntercompanyDocumentSides.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the figures of the documents the reconciliation compares.
/// </summary>
public static class IntercompanyDocumentSides
{
    /// <summary>Gets the state of an issued document, counting what nettings settled.</summary>
    /// <param name="invoice">The document.</param>
    /// <param name="netted">The netted amount.</param>
    /// <returns>Unpaid, partial or paid.</returns>
    public static string SettlementOf(Invoice invoice, decimal netted)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return netted == 0m
            ? State(invoice.PaymentStatus)
            : IntercompanyPaymentRules.StateOf(invoice.TotalPaid + netted, Math.Abs(invoice.TotalGross));
    }

    /// <summary>Gets the state of a supplier document.</summary>
    /// <param name="passive">The document.</param>
    /// <returns>Unpaid, partial or paid.</returns>
    public static string SettlementOf(PassiveInvoice passive)
    {
        ArgumentNullException.ThrowIfNull(passive);
        return State(passive.PaymentStatus);
    }

    /// <summary>Gets what is still open on an issued document, negative for a credit note.</summary>
    /// <param name="invoice">The document.</param>
    /// <param name="netted">The netted amount.</param>
    /// <returns>The open amount.</returns>
    public static decimal OpenReceivable(Invoice invoice, decimal netted)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        var open = Math.Abs(invoice.TotalGross) - Math.Min(Math.Abs(invoice.TotalGross), Math.Abs(invoice.TotalPaid) + netted);
        return invoice.IsCreditNote ? -open : open;
    }

    /// <summary>Gets what is still open on a supplier document, negative for a credit note.</summary>
    /// <param name="passive">The document.</param>
    /// <returns>The open amount.</returns>
    public static decimal OpenPayable(PassiveInvoice passive)
    {
        ArgumentNullException.ThrowIfNull(passive);
        var open = Math.Abs(passive.TotalAmount) - Math.Abs(passive.TotalPaid);
        return passive.IsCreditNote ? -open : open;
    }

    private static string State(string status) =>
        string.Equals(status, InvoiceStatuses.PartiallyPaid, StringComparison.Ordinal) ? Domain.Intercompany.IntercompanyVocabulary.Partial : status;
}
