// <copyright file="BillingOverrides.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// What a caller may state when an invoice is generated from a sales order, a delivery note, a down payment or a billing plan
/// item (Laravel "BillingOverrideRules" and "InvoicingService::SOURCE_OVERRIDE_FIELDS"): everything else comes from the source
/// document and the numbering series.
/// </summary>
public sealed record BillingOverrides
{
    /// <summary>
    /// Gets the overrides of a request that states none.
    /// </summary>
    public static BillingOverrides None { get; } = new();

    /// <summary>
    /// Gets the document date (today on the calendar of the company when omitted).
    /// </summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>
    /// Gets the due date (thirty days after today when omitted; not before the document date).
    /// </summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the payment method code (at most 4 characters, credit transfer when omitted).
    /// </summary>
    public Optional<string?> PaymentMethod { get; init; }

    /// <summary>
    /// Gets the payment conditions code (at most 4 characters, full payment when omitted).
    /// </summary>
    public Optional<string?> PaymentTerms { get; init; }

    /// <summary>
    /// Gets the name of the bank the customer pays to (at most 255 characters).
    /// </summary>
    public Optional<string?> BankName { get; init; }

    /// <summary>
    /// Gets the IBAN the customer pays to (at most 34 characters).
    /// </summary>
    public Optional<string?> BankIban { get; init; }

    /// <summary>
    /// Sets the due date, notes, payment details and bank details of an invoice being generated: what the caller stated, or
    /// the defaults of a generated document (credit transfer, full payment).
    /// </summary>
    /// <param name="invoice">The invoice being created.</param>
    /// <param name="dueDate">The due date to use.</param>
    /// <param name="defaultNotes">The notes to use when the caller states none.</param>
    public void Apply(Invoice invoice, DateOnly dueDate, string? defaultNotes)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        invoice.SetDueDate(dueDate);
        invoice.SetNotes(string.IsNullOrWhiteSpace(Notes.Value) ? defaultNotes : Notes.Value);
        invoice.SetPaymentDetails(paymentTermId: null, PaymentMethod.Value ?? SalesOrderInvoicer.DefaultPaymentMethod, PaymentTerms.Value ?? SalesOrderInvoicer.DefaultPaymentTerms);
        invoice.SetBankDetails(BankName.Value, BankIban.Value);
    }
}
