// <copyright file="CreateJournalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Writes a manual journal (Laravel "JournalEntryController@store"). Asked as posted (the default) it is posted at once, unless the
/// tenant requires four-eyes approval for its amount: then it waits for a second person.
/// </summary>
public sealed record CreateJournalCommand : ICommand<JournalDto>, ITransactionalRequest, IPostsToLedger
{
    /// <summary>
    /// Gets the fiscal period; the open period of the posting date when empty.
    /// </summary>
    public Guid? FiscalPeriodId { get; init; }

    /// <summary>
    /// Gets the batch.
    /// </summary>
    public Guid? BatchId { get; init; }

    /// <summary>
    /// Gets the posting date.
    /// </summary>
    public DateOnly? PostingDate { get; init; }

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public DateOnly? DocumentDate { get; init; }

    /// <summary>
    /// Gets the date the journal is reversed on automatically.
    /// </summary>
    public DateOnly? AutoReverseOn { get; init; }

    /// <summary>
    /// Gets the book of the journal.
    /// </summary>
    public string? LedgerType { get; init; }

    /// <summary>
    /// Gets the books the same lines are also posted to.
    /// </summary>
    public IReadOnlyList<string>? PostToLedgers { get; init; }

    /// <summary>
    /// Gets the journal type.
    /// </summary>
    public string? JournalType { get; init; }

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
    /// Gets the status to write: "posted" (the default) or "draft".
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// Gets the lines.
    /// </summary>
    public IReadOnlyList<JournalLineRequest>? Lines { get; init; }
}
