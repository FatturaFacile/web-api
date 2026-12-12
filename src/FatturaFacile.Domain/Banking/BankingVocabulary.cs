// <copyright file="BankingVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Banking;

/// <summary>
/// The closed vocabularies of the bank statements and of their reconciliation (Laravel "BankStatement", "BankStatementLine" and
/// "ReconciliationExceptionClassifier" constants).
/// </summary>
public static class BankingVocabulary
{
    /// <summary>
    /// The direction of a line that credits the account (money in).
    /// </summary>
    public const string Credit = "credit";

    /// <summary>
    /// The direction of a line that debits the account (money out).
    /// </summary>
    public const string Debit = "debit";

    /// <summary>
    /// The status of a statement none of whose lines is reconciled.
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The status of a statement some of whose lines are reconciled.
    /// </summary>
    public const string PartiallyReconciled = "partially_reconciled";

    /// <summary>
    /// The status of a statement all of whose lines are reconciled.
    /// </summary>
    public const string Reconciled = "reconciled";

    /// <summary>
    /// The source format of a camt.053 statement.
    /// </summary>
    public const string Camt053 = "camt053";

    /// <summary>
    /// The source format of a camt.054 notification.
    /// </summary>
    public const string Camt054 = "camt054";

    /// <summary>
    /// The source format of a CSV export read through a column mapping.
    /// </summary>
    public const string Csv = "csv";

    /// <summary>
    /// The source format of an Italian CBI statement.
    /// </summary>
    public const string Cbi = "cbi";

    /// <summary>
    /// The reconciliation type of a line matched to a customer invoice.
    /// </summary>
    public const string InvoiceMatch = "invoice";

    /// <summary>
    /// The reconciliation type of a line matched to a supplier invoice.
    /// </summary>
    public const string PassiveInvoiceMatch = "passive_invoice";

    /// <summary>
    /// The reconciliation type of a line categorised by hand.
    /// </summary>
    public const string CategoryMatch = "category";

    /// <summary>
    /// The reconciliation type of a line categorised by a rule.
    /// </summary>
    public const string RuleMatch = "rule";

    /// <summary>
    /// The category of the charges of the bank.
    /// </summary>
    public const string BankFee = "bank_fee";

    /// <summary>
    /// The exception code of a line without any candidate document.
    /// </summary>
    public const string Unmatched = "unmatched";

    /// <summary>
    /// The exception code of a line whose amount does not fit the document it names.
    /// </summary>
    public const string AmountMismatch = "amount_mismatch";

    /// <summary>
    /// The exception code of a line whose currency is not the one of the document it names.
    /// </summary>
    public const string CurrencyMismatch = "currency_mismatch";

    /// <summary>
    /// The exception code of a line that names several documents.
    /// </summary>
    public const string MultipleCandidates = "multiple_candidates";

    /// <summary>
    /// The status filter of the transactions worklist that lists the reconciled lines.
    /// </summary>
    public const string WorklistMatched = "matched";

    /// <summary>
    /// The status filter of the transactions worklist that lists every line.
    /// </summary>
    public const string WorklistAll = "all";

    /// <summary>
    /// The difference handling that refuses a line above the open amount.
    /// </summary>
    public const string DifferenceNone = "none";

    /// <summary>
    /// The difference handling that books a part of the open amount.
    /// </summary>
    public const string DifferencePartial = "partial";

    /// <summary>
    /// The difference handling that closes the document by writing the rest off.
    /// </summary>
    public const string DifferenceWriteOff = "write_off";

    /// <summary>
    /// The maximum length of a ledger account code.
    /// </summary>
    public const int LedgerAccountCodeMaxLength = 20;

    /// <summary>
    /// Gets the categories a line that matches no invoice can be filed under.
    /// </summary>
    public static IReadOnlyList<string> NonInvoiceCategories { get; } =
        [BankFee, "interest", "tax", "payroll", "loan", "transfer", "other"];

    /// <summary>
    /// Gets the exception codes a line can carry.
    /// </summary>
    public static IReadOnlyList<string> ExceptionCodes { get; } =
        [Unmatched, AmountMismatch, CurrencyMismatch, MultipleCandidates];

    /// <summary>
    /// Gets the statement statuses.
    /// </summary>
    public static IReadOnlyList<string> StatementStatuses { get; } = [Draft, PartiallyReconciled, Reconciled];

    /// <summary>
    /// Gets the source formats of a statement.
    /// </summary>
    public static IReadOnlyList<string> SourceFormats { get; } = [Cbi, Camt053, Camt054, Csv];

    /// <summary>
    /// Gets the difference handlings of a manual match.
    /// </summary>
    public static IReadOnlyList<string> DifferenceHandlings { get; } = [DifferenceNone, DifferenceWriteOff, DifferencePartial];

    /// <summary>
    /// Tells whether a text is a ledger account code (letters, digits, dots and dashes, up to 20 characters).
    /// </summary>
    /// <param name="code">The text.</param>
    /// <returns><see langword="true"/> when the text has the shape of a code.</returns>
    public static bool IsLedgerAccountCode(string? code) =>
        !string.IsNullOrEmpty(code)
        && code.Length <= LedgerAccountCodeMaxLength
        && code.All(static c => char.IsAsciiLetterOrDigit(c) || c == '.' || c == '-');

    /// <summary>
    /// Tells whether a text is a direction ("credit" or "debit").
    /// </summary>
    /// <param name="direction">The text.</param>
    /// <returns><see langword="true"/> for a direction.</returns>
    public static bool IsDirection(string? direction) =>
        string.Equals(direction, Credit, StringComparison.Ordinal) || string.Equals(direction, Debit, StringComparison.Ordinal);

    /// <summary>
    /// Tells whether a reconciliation type is an invoice match ("invoice" or "passive_invoice").
    /// </summary>
    /// <param name="type">The text.</param>
    /// <returns><see langword="true"/> for an invoice match.</returns>
    public static bool IsInvoiceMatch(string? type) =>
        string.Equals(type, InvoiceMatch, StringComparison.Ordinal) || string.Equals(type, PassiveInvoiceMatch, StringComparison.Ordinal);

    /// <summary>
    /// Tells whether a text has the shape of an IBAN as the reconciliation rules accept it: two letters, two digits and 11 to 40
    /// letters, digits or spaces.
    /// </summary>
    /// <param name="iban">The text.</param>
    /// <returns><see langword="true"/> when the text has the shape of an IBAN.</returns>
    public static bool IsIbanShape(string? iban) =>
        iban is { Length: >= 15 and <= 44 } && HasIbanHead(iban) && iban.Skip(4).All(static c => char.IsAsciiLetterOrDigit(c) || c == ' ');

    private static bool HasIbanHead(string iban) =>
        char.IsAsciiLetter(iban[0]) && char.IsAsciiLetter(iban[1]) && char.IsAsciiDigit(iban[2]) && char.IsAsciiDigit(iban[3]);
}
