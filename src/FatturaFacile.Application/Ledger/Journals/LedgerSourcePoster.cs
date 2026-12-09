// <copyright file="LedgerSourcePoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The one way a document of another module (invoice, payment, commission statement, closing run) books its entry: it finds the
/// fiscal period of the posting date (refused with 422 when it is missing, closed or locked), writes the entry through the
/// <see cref="JournalPostingService"/> and does it once per source document, so repeating a posting returns the entry that exists.
/// Callers run it inside a transaction and save the changes.
/// </summary>
/// <param name="entries">The journal repository.</param>
/// <param name="posting">The journal posting service.</param>
/// <param name="periods">The fiscal period resolver.</param>
/// <param name="actor">The acting user.</param>
public sealed class LedgerSourcePoster(
    IRepository<JournalEntry> entries,
    JournalPostingService posting,
    FiscalPeriodResolver periods,
    ClosingActor actor)
{
    /// <summary>
    /// Finds the entry a source document booked, ignoring the reversals that carry the same source.
    /// </summary>
    /// <param name="sourceType">The source document type.</param>
    /// <param name="sourceId">The source document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the document booked nothing yet.</returns>
    public async Task<JournalEntry?> FindAsync(string sourceType, Guid sourceId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceType);
        var found = await entries.ListAsync(
            e => e.SourceDocumentType == sourceType && e.SourceDocumentId == sourceId && e.JournalType != JournalTypes.Reversing,
            cancellationToken).ConfigureAwait(false);
        return found.OrderBy(e => e.CreatedAt).FirstOrDefault();
    }

    /// <summary>
    /// Books the entry of a source document, unless the document booked it already.
    /// </summary>
    /// <param name="source">The entry to book.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry with its lines (the existing one on a repeated posting).</returns>
    /// <exception cref="Exceptions.RequestValidationException">The period is missing, closed or locked, or the entry is refused.</exception>
    public Task<PostedJournal> PostAsync(SourcePosting source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        return PostCoreAsync(source, cancellationToken);
    }

    /// <summary>
    /// Reverses an entry a source document booked (the storno entry keeps the source of the original).
    /// </summary>
    /// <param name="journalId">The entry to reverse.</param>
    /// <param name="date">The date of the reversal.</param>
    /// <param name="reason">The reason, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversal entry with its lines.</returns>
    /// <exception cref="Exceptions.RequestValidationException">No period contains the date or the period is locked.</exception>
    public Task<PostedJournal> ReverseAsync(Guid journalId, DateOnly date, string? reason, CancellationToken cancellationToken) =>
        posting.ReverseAsync(journalId, date, reason, actor.Id, cancellationToken);

    /// <summary>
    /// Reverses the entry of a source document that is being undone (Laravel "PaymentLedgerService::reverse"): on its own date, or
    /// today when no open period contains that date any more. A document that booked nothing, or whose entry is reversed already,
    /// is left alone.
    /// </summary>
    /// <param name="sourceType">The source document type.</param>
    /// <param name="sourceId">The source document.</param>
    /// <param name="documentDate">The date of the source document.</param>
    /// <param name="today">Today in the calendar of the tenant.</param>
    /// <param name="reason">The reason of the reversal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task of the reversal.</returns>
    /// <exception cref="Exceptions.RequestValidationException">Neither date falls in a period that accepts the reversal.</exception>
    public async Task ReverseSourceAsync(string sourceType, Guid sourceId, DateOnly documentDate, DateOnly today, string reason, CancellationToken cancellationToken)
    {
        var entry = await FindAsync(sourceType, sourceId, cancellationToken).ConfigureAwait(false);
        if (entry is not { IsPosted: true })
        {
            return;
        }

        var date = documentDate;
        try
        {
            _ = await periods.ForDateAsync(documentDate, cancellationToken).ConfigureAwait(false);
        }
        catch (Exceptions.RequestValidationException)
        {
            date = today;
        }

        _ = await ReverseAsync(entry.Id, date, reason, cancellationToken).ConfigureAwait(false);
    }

    private async Task<PostedJournal> PostCoreAsync(SourcePosting source, CancellationToken cancellationToken)
    {
        var existing = await FindAsync(source.SourceType, source.SourceId, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return new PostedJournal(existing, await posting.LinesOfAsync(existing.Id, cancellationToken).ConfigureAwait(false));
        }

        var period = await periods.ForDateAsync(source.Date, cancellationToken).ConfigureAwait(false);
        return await posting.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = period.Id,
                PostingDate = source.Date,
                DocumentDate = source.Date,
                Description = source.Description,
                SourceDocumentType = source.SourceType,
                SourceDocumentId = source.SourceId,
                DocumentNumber = source.DocumentNumber,
                EntryNumber = source.EntryNumber,
                JournalType = source.JournalType,
                LedgerType = source.LedgerType,
                Lines = source.Lines,
            },
            actor.Id,
            cancellationToken).ConfigureAwait(false);
    }
}
