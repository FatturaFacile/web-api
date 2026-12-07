// <copyright file="GeneralLedgerSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// The source filters of the general ledger listing (Laravel "GeneralLedgerExportService::SOURCE_*"): which kind of document the
/// journals come from.
/// </summary>
public static class GeneralLedgerSources
{
    /// <summary>
    /// Every journal.
    /// </summary>
    public const string All = "all";

    /// <summary>
    /// The journals of sales and purchase invoices and credit notes.
    /// </summary>
    public const string Invoices = "invoices";

    /// <summary>
    /// The journals of customer receipts, supplier payments and settlement payments.
    /// </summary>
    public const string Payments = "payments";

    /// <summary>
    /// The journals of bank statement lines: the lines that pay no invoice, filed under a category and a ledger account by the
    /// banking module (source "bank_statement").
    /// </summary>
    public const string Banking = "banking";

    private static readonly string[] InvoiceTypes =
    [
        JournalTypes.SalesInvoiceSource,
        JournalTypes.CreditNoteSource,
        JournalTypes.VendorInvoiceSource,
        JournalTypes.VendorCreditNoteSource,
        JournalTypes.PassiveInvoiceReclassificationSource,
    ];

    private static readonly string[] PaymentTypes =
    [
        JournalTypes.CustomerPaymentSource,
        JournalTypes.SupplierPaymentSource,
        JournalTypes.VatSettlementPaymentSource,
        JournalTypes.WithholdingSettlementPaymentSource,
    ];

    private static readonly string[] BankingTypes = [JournalTypes.BankStatementSource, "bank_transaction"];

    /// <summary>
    /// Gets every source filter.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [All, Invoices, Payments, Banking];

    /// <summary>
    /// Gets the journal source document types of a filter.
    /// </summary>
    /// <param name="source">The filter.</param>
    /// <returns>The source document types, or <see langword="null"/> when every journal is wanted.</returns>
    public static IReadOnlyList<string>? TypesOf(string? source) => source switch
    {
        Invoices => InvoiceTypes,
        Payments => PaymentTypes,
        Banking => BankingTypes,
        _ => null,
    };
}
