// <copyright file="BankStatementLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Banking;

/// <summary>
/// One movement of a bank statement (table "bank_statement_lines"), with its reconciliation: matched to a customer or supplier
/// invoice, or filed under a category (and a ledger account) when it pays no invoice.
/// </summary>
/// <param name="bankStatementId">The statement.</param>
/// <param name="lineNumber">The position of the line in the statement.</param>
/// <param name="bookingDate">The booking date.</param>
/// <param name="direction">"credit" or "debit".</param>
/// <param name="amount">The amount of the movement (positive).</param>
/// <param name="currency">The ISO 4217 currency code.</param>
/// <param name="dedupeKey">The hash that recognises the same movement in another file.</param>
public sealed class BankStatementLine(Guid bankStatementId, int lineNumber, DateOnly bookingDate, string direction, decimal amount, string currency, string dedupeKey)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a reference.
    /// </summary>
    public const int ReferenceMaxLength = 255;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 1000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the statement the line belongs to.
    /// </summary>
    public Guid BankStatementId { get; } = bankStatementId;

    /// <summary>
    /// Gets the position of the line in the statement.
    /// </summary>
    public int LineNumber { get; } = lineNumber;

    /// <summary>
    /// Gets the booking date.
    /// </summary>
    public DateOnly BookingDate { get; } = bookingDate;

    /// <summary>
    /// Gets the value date (the booking date until <see cref="SetValueDate"/> says otherwise).
    /// </summary>
    public DateOnly ValueDate { get; private set; } = bookingDate;

    /// <summary>
    /// Gets the direction, "credit" or "debit".
    /// </summary>
    public string Direction { get; } = BankingVocabulary.IsDirection(direction)
        ? direction
        : throw new ArgumentOutOfRangeException(nameof(direction), direction, "The direction is credit or debit.");

    /// <summary>
    /// Gets the amount of the movement (positive).
    /// </summary>
    public decimal Amount { get; } = amount > 0m
        ? amount
        : throw new ArgumentOutOfRangeException(nameof(amount), amount, "The amount must be greater than zero.");

    /// <summary>
    /// Gets the bank charges kept out of the movement.
    /// </summary>
    public decimal FeeAmount { get; private set; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; } = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();

    /// <summary>
    /// Gets the hash that recognises the same movement in another file.
    /// </summary>
    public string DedupeKey { get; } = CatalogText.Required(dedupeKey, BankStatement.HashLength, nameof(dedupeKey));

    /// <summary>
    /// Gets the end-to-end or customer reference of the movement.
    /// </summary>
    public string? Reference { get; private set; }

    /// <summary>
    /// Gets the structured creditor reference (QR or SCOR), without spaces.
    /// </summary>
    public string? QrReference { get; private set; }

    /// <summary>
    /// Gets the remittance information.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the name of the counterpart.
    /// </summary>
    public string? CounterpartName { get; private set; }

    /// <summary>
    /// Gets the IBAN of the counterpart.
    /// </summary>
    public string? CounterpartIban { get; private set; }

    /// <summary>
    /// Gets the reference of the booking in the books of the bank.
    /// </summary>
    public string? EntryReference { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the line is reconciled.
    /// </summary>
    public bool Reconciled { get; private set; }

    /// <summary>
    /// Gets the invoice the line is matched to.
    /// </summary>
    public Guid? MatchedDocumentId { get; private set; }

    /// <summary>
    /// Gets how the line was reconciled, one of the reconciliation types of <see cref="BankingVocabulary"/>.
    /// </summary>
    public string? ReconciliationType { get; private set; }

    /// <summary>
    /// Gets the category of a line that pays no invoice.
    /// </summary>
    public string? ReconciliationCategory { get; private set; }

    /// <summary>
    /// Gets the code of the ledger account of a categorised line.
    /// </summary>
    public string? LedgerAccountCode { get; private set; }

    /// <summary>
    /// Gets the notes of the reconciliation.
    /// </summary>
    public string? ReconciliationNotes { get; private set; }

    /// <summary>
    /// Gets the ledger entry that booked the line, when it did.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>
    /// Gets the rule that categorised the line.
    /// </summary>
    public Guid? ReconciliationRuleId { get; private set; }

    /// <summary>
    /// Gets the part of the amount that the reconciliation consumed.
    /// </summary>
    public decimal ReconciledAmount { get; private set; }

    /// <summary>
    /// Gets the exception code of a line that the automatic reconciliation could not match.
    /// </summary>
    public string? ExceptionCode { get; private set; }

    /// <summary>
    /// Gets the document the exception suggests, when there is one.
    /// </summary>
    public Guid? ExceptionCandidateId { get; private set; }

    /// <summary>
    /// Gets the amount plus the bank charges.
    /// </summary>
    public decimal GrossAmount => Math.Round(Amount + FeeAmount, 2, MidpointRounding.AwayFromZero);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the value date of the movement.
    /// </summary>
    /// <param name="valueDate">The value date.</param>
    public void SetValueDate(DateOnly valueDate) => ValueDate = valueDate;

    /// <summary>
    /// Sets the descriptive data of the movement.
    /// </summary>
    /// <param name="reference">The end-to-end or customer reference.</param>
    /// <param name="qrReference">The structured creditor reference.</param>
    /// <param name="description">The remittance information.</param>
    /// <param name="counterpartName">The name of the counterpart.</param>
    /// <param name="counterpartIban">The IBAN of the counterpart.</param>
    /// <param name="entryReference">The reference of the booking in the books of the bank.</param>
    /// <param name="feeAmount">The bank charges kept out of the movement (not negative).</param>
    /// <exception cref="ArgumentOutOfRangeException">The charges are negative.</exception>
    public void SetDetails(string? reference, string? qrReference, string? description, string? counterpartName, string? counterpartIban, string? entryReference, decimal feeAmount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(feeAmount);
        Reference = CatalogText.Optional(reference, ReferenceMaxLength, nameof(reference));
        QrReference = CatalogText.Optional(qrReference, ReferenceMaxLength, nameof(qrReference));
        Description = CatalogText.Optional(description, int.MaxValue, nameof(description));
        CounterpartName = CatalogText.Optional(counterpartName, ReferenceMaxLength, nameof(counterpartName));
        CounterpartIban = CatalogText.Optional(counterpartIban, BankAccount.IbanMaxLength, nameof(counterpartIban));
        EntryReference = CatalogText.Optional(entryReference, ReferenceMaxLength, nameof(entryReference));
        FeeAmount = feeAmount;
    }

    /// <summary>
    /// Reconciles the line with an invoice.
    /// </summary>
    /// <param name="documentType">"invoice" or "passive_invoice".</param>
    /// <param name="documentId">The invoice.</param>
    /// <param name="reconciledAmount">The part of the amount that the invoice absorbed.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The type is not an invoice type or the amount is negative.</exception>
    public void MatchDocument(string documentType, Guid documentId, decimal reconciledAmount, string? notes)
    {
        if (!BankingVocabulary.IsInvoiceMatch(documentType))
        {
            throw new ArgumentOutOfRangeException(nameof(documentType), documentType, "The document type is invoice or passive_invoice.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(reconciledAmount);
        Clear();
        Reconciled = true;
        ReconciliationType = documentType;
        MatchedDocumentId = documentId;
        ReconciledAmount = reconciledAmount;
        ReconciliationNotes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }

    /// <summary>
    /// Reconciles the line with a record other than an invoice (a payment line of a batch, a journal entry...).
    /// </summary>
    /// <param name="entityType">The kind of record, at most 30 characters.</param>
    /// <param name="entityId">The record.</param>
    /// <param name="reconciledAmount">The part of the amount that the record absorbed.</param>
    public void MatchEntity(string entityType, Guid entityId, decimal reconciledAmount)
    {
        var type = CatalogText.Required(entityType, 30, nameof(entityType));
        ArgumentOutOfRangeException.ThrowIfNegative(reconciledAmount);
        Clear();
        Reconciled = true;
        ReconciliationType = type;
        MatchedDocumentId = entityId;
        ReconciledAmount = reconciledAmount;
    }

    /// <summary>
    /// Reconciles the line by filing it under a category.
    /// </summary>
    /// <param name="category">The category.</param>
    /// <param name="ledgerAccountCode">The code of the ledger account, or <see langword="null"/>.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    /// <param name="ruleId">The rule that chose the category, or <see langword="null"/> for a manual choice.</param>
    public void Categorize(string category, string? ledgerAccountCode, string? notes, Guid? ruleId)
    {
        var chosen = CatalogText.Required(category, 50, nameof(category));
        Clear();
        Reconciled = true;
        ReconciliationType = ruleId is null ? BankingVocabulary.CategoryMatch : BankingVocabulary.RuleMatch;
        ReconciliationCategory = chosen;
        LedgerAccountCode = CatalogText.Optional(ledgerAccountCode, BankingVocabulary.LedgerAccountCodeMaxLength, nameof(ledgerAccountCode));
        ReconciliationNotes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
        ReconciliationRuleId = ruleId;
        ReconciledAmount = Amount;
    }

    /// <summary>
    /// Links the ledger entry that booked the line.
    /// </summary>
    /// <param name="journalEntryId">The entry, or <see langword="null"/>.</param>
    public void LinkJournalEntry(Guid? journalEntryId) => JournalEntryId = journalEntryId;

    /// <summary>
    /// Records why the automatic reconciliation could not match the line.
    /// </summary>
    /// <param name="code">One of the <see cref="BankingVocabulary.ExceptionCodes"/>.</param>
    /// <param name="candidateId">The document the exception suggests, or <see langword="null"/>.</param>
    public void MarkException(string code, Guid? candidateId)
    {
        ExceptionCode = CatalogText.Required(code, 50, nameof(code));
        ExceptionCandidateId = candidateId;
    }

    /// <summary>
    /// Undoes the reconciliation: the line is open again.
    /// </summary>
    public void Unmatch() => Clear();

    private void Clear()
    {
        Reconciled = false;
        ReconciliationType = null;
        MatchedDocumentId = null;
        ReconciliationCategory = null;
        LedgerAccountCode = null;
        ReconciliationNotes = null;
        JournalEntryId = null;
        ReconciliationRuleId = null;
        ReconciledAmount = 0m;
        ExceptionCode = null;
        ExceptionCandidateId = null;
    }
}
