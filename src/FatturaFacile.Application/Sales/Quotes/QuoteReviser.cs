// <copyright file="QuoteReviser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Creates the next revision of a quote (Laravel "QuoteLifecycleService::revise"): the revision is a new draft numbered
/// on the quote series, with the next revision number, a link to the quote it replaces and the lines it is given (or
/// those of the replaced quote); the replaced quote becomes superseded.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="lines">The line store.</param>
/// <param name="sequence">The document number series.</param>
/// <param name="events">The document timeline.</param>
public sealed class QuoteReviser(IRepository<Quote> quotes, QuoteLineStore lines, IDocumentSequence sequence, IDocumentEventRecorder events)
{
    /// <summary>
    /// Supersedes a quote and creates its revision; nothing is saved.
    /// </summary>
    /// <param name="source">The open quote to replace.</param>
    /// <param name="changes">The requested changes.</param>
    /// <param name="date">The document date of the revision.</param>
    /// <param name="now">The time of the replacement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revision, tracked for insertion.</returns>
    public Task<Quote> ReviseAsync(Quote source, ReviseQuoteCommand changes, DateOnly date, DateTime now, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(changes);
        return ReviseCoreAsync(source, changes, date, now, cancellationToken);
    }

    private async Task<IReadOnlyList<QuoteLineInput>> CopyLinesAsync(Quote source, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(source.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(QuoteLineStore.ToInput)];
    }

    private async Task<Quote> ReviseCoreAsync(Quote source, ReviseQuoteCommand changes, DateOnly date, DateTime now, CancellationToken cancellationToken)
    {
        var sourceLines = changes.Items.Value
            ?? await CopyLinesAsync(source, cancellationToken).ConfigureAwait(false);
        var number = await sequence.NextAsync(DocumentTypes.Quote, date.Year, cancellationToken).ConfigureAwait(false);

        source.Supersede(now);
        var revision = source.CreateRevision(number.Number, date);
        if (changes.ValidUntil.HasValue)
        {
            revision.SetValidUntil(changes.ValidUntil.Value);
        }

        if (changes.Notes.HasValue || changes.CustomText.HasValue)
        {
            revision.SetTexts(changes.Notes.Or(source.Notes), changes.CustomText.Or(source.CustomText));
        }

        revision.SetRevisionNotes(changes.RevisionNotes.Value);
        _ = await lines.WriteAsync(revision, sourceLines, replace: false, cancellationToken).ConfigureAwait(false);
        await quotes.AddAsync(revision, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(
            DocumentTypes.Quote,
            source.Id,
            "superseded",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["revision_quote_id"] = revision.Id },
            cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(
            DocumentTypes.Quote,
            revision.Id,
            "created",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["revision_of_quote_id"] = source.Id },
            cancellationToken).ConfigureAwait(false);
        return revision;
    }
}
