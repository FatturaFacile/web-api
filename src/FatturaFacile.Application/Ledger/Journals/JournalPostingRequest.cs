// <copyright file="JournalPostingRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// A journal to write (Laravel data array of "DoubleEntryPostingService::createAndPost").
/// </summary>
public sealed record JournalPostingRequest
{
    /// <summary>
    /// Gets the fiscal period of the journal.
    /// </summary>
    public required Guid FiscalPeriodId { get; init; }

    /// <summary>
    /// Gets the lines.
    /// </summary>
    public required IReadOnlyList<JournalPostingLine> Lines { get; init; }

    /// <summary>
    /// Gets the posting date; today, or the nearest day of the period, when empty.
    /// </summary>
    public DateOnly? PostingDate { get; init; }

    /// <summary>
    /// Gets the document date; the posting date when empty.
    /// </summary>
    public DateOnly? DocumentDate { get; init; }

    /// <summary>
    /// Gets the entry number; a generated one when empty.
    /// </summary>
    public string? EntryNumber { get; init; }

    /// <summary>
    /// Gets the book of the journal.
    /// </summary>
    public string LedgerType { get; init; } = JournalTypes.StatutoryLedger;

    /// <summary>
    /// Gets the journal type.
    /// </summary>
    public string JournalType { get; init; } = JournalTypes.Standard;

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the type of the source document.
    /// </summary>
    public string? SourceDocumentType { get; init; }

    /// <summary>
    /// Gets the source document.
    /// </summary>
    public Guid? SourceDocumentId { get; init; }

    /// <summary>
    /// Gets the number of the source document.
    /// </summary>
    public string? DocumentNumber { get; init; }

    /// <summary>
    /// Gets the recurring journal that posts the journal.
    /// </summary>
    public Guid? RecurringJournalId { get; init; }

    /// <summary>
    /// Gets the date the journal is reversed on automatically.
    /// </summary>
    public DateOnly? AutoReverseOn { get; init; }

    /// <summary>
    /// Gets the batch of the journal.
    /// </summary>
    public Guid? BatchId { get; init; }

    /// <summary>
    /// Gets the status to write: posted (the default), draft or pending approval.
    /// </summary>
    public string Status { get; init; } = JournalStatuses.Posted;

    /// <summary>
    /// Gets a value indicating whether the bank balance is managed by the caller (an opening or a closing entry moves no money).
    /// </summary>
    public bool BankBalanceManaged { get; init; }
}
