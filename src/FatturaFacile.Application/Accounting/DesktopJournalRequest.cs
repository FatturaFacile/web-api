// <copyright file="DesktopJournalRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Accounting;

namespace FatturaFacile.Application.Accounting;

/// <summary>
/// A manual entry of the desktop prima nota to create in the module journal.
/// </summary>
/// <param name="PostingDate">The posting date.</param>
/// <param name="Description">The description of the entry.</param>
/// <param name="Book">The ledger book the entry belongs to.</param>
/// <param name="Lines">The lines (a line without amount is dropped).</param>
/// <param name="PostImmediately">Whether the entry is posted at once; otherwise it stays a draft.</param>
/// <param name="SourceDocumentType">The kind of the document that originated the entry (manual, accounting template, ...).</param>
public sealed record DesktopJournalRequest(
    DateTime PostingDate,
    string Description,
    LedgerBook Book,
    IReadOnlyList<JournalLineInput> Lines,
    bool PostImmediately,
    string? SourceDocumentType)
{
    /// <summary>
    /// Gets the date of the source document; the posting date when empty.
    /// </summary>
    public DateTime? DocumentDate { get; init; }

    /// <summary>
    /// Gets the entry number to keep; the next number of the journal numbering when empty.
    /// </summary>
    public string? EntryNumber { get; init; }

    /// <summary>
    /// Gets the identifier of the source document, if any.
    /// </summary>
    public Guid? ReferenceId { get; init; }
}
