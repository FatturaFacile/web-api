// <copyright file="JournalTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The journal types, the ledger types and the source document types the journal knows (Laravel "journal_entries.journal_type",
/// "ledger_type" and "source_document_type").
/// </summary>
public static class JournalTypes
{
    /// <summary>
    /// The maximum length of a journal type and of a ledger type.
    /// </summary>
    public const int ClassifierMaxLength = 30;

    /// <summary>
    /// The maximum length of the entry number.
    /// </summary>
    public const int EntryNumberMaxLength = 100;

    /// <summary>
    /// The maximum length of the description of a journal.
    /// </summary>
    public const int DescriptionMaxLength = 500;

    /// <summary>
    /// The maximum length of the description of a line.
    /// </summary>
    public const int LineDescriptionMaxLength = 255;

    /// <summary>
    /// The maximum length of a source document type.
    /// </summary>
    public const int SourceTypeMaxLength = 50;

    /// <summary>
    /// The ordinary journal.
    /// </summary>
    public const string Standard = "standard";

    /// <summary>
    /// The reversal (storno) of another journal.
    /// </summary>
    public const string Reversing = "reversing";

    /// <summary>
    /// The opening entry of a fiscal year.
    /// </summary>
    public const string Opening = "opening";

    /// <summary>
    /// A journal posted by a recurring template.
    /// </summary>
    public const string Recurring = "recurring";

    /// <summary>
    /// An adjusting journal.
    /// </summary>
    public const string Adjusting = "adjusting";

    /// <summary>
    /// The year-end closing entry (only the fiscal year closing writes it).
    /// </summary>
    public const string Closing = "closing";

    /// <summary>
    /// The statutory book.
    /// </summary>
    public const string StatutoryLedger = "statutory";

    /// <summary>
    /// The tax book.
    /// </summary>
    public const string TaxLedger = "tax";

    /// <summary>
    /// The international (IFRS) book.
    /// </summary>
    public const string IfrsLedger = "ifrs";

    /// <summary>
    /// The management book.
    /// </summary>
    public const string ManagementLedger = "management";

    /// <summary>
    /// The source of the year-end closing entry of the statutory book.
    /// </summary>
    public const string YearEndClosingSource = "year_end_closing";

    /// <summary>
    /// The source of the opening entry of the statutory book.
    /// </summary>
    public const string OpeningBalanceSource = "opening_balance";

    /// <summary>
    /// The source of the entry a recurring journal posts.
    /// </summary>
    public const string RecurringJournalSource = "gl_recurring_journal";

    /// <summary>
    /// The source of the entry an accounting template posts.
    /// </summary>
    public const string AccountingTemplateSource = "accounting_template";

    /// <summary>
    /// The source of an exchange revaluation entry.
    /// </summary>
    public const string FxRevaluationSource = "gl_fx_revaluation";

    /// <summary>
    /// The source of the entry of an accrual or deferral (rateo or risconto).
    /// </summary>
    public const string AccrualSource = "gl_accrual";

    /// <summary>
    /// The source of the entry of a closed payroll run.
    /// </summary>
    public const string PayrollRunSource = "payroll_run";

    /// <summary>
    /// The source of the entry of a VAT settlement.
    /// </summary>
    public const string VatSettlementSource = "vat_settlement";

    /// <summary>
    /// The source of the entry of the payment of a VAT settlement.
    /// </summary>
    public const string VatSettlementPaymentSource = "vat_settlement_payment";

    /// <summary>
    /// Gets the journal types a user may choose.
    /// </summary>
    public static IReadOnlyList<string> Manual { get; } = [Standard, Reversing, Opening, Recurring, Adjusting];

    /// <summary>
    /// Gets the ledger types a user may choose.
    /// </summary>
    public static IReadOnlyList<string> Ledgers { get; } = [StatutoryLedger, TaxLedger, IfrsLedger, ManagementLedger];

    /// <summary>
    /// Gets the source document types the documents of other modules write: a manual journal cannot claim them.
    /// </summary>
    public static IReadOnlyList<string> SystemSources { get; } =
    [
        "sales_invoice", "credit_note", "vendor_invoice", "vendor_credit_note", "customer_payment", "supplier_payment",
        "treasury_payment_line", "treasury_collection", "payroll_run",
    ];
}
