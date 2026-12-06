// <copyright file="RfqJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The numbering and the event log of the RFQs created by a conversion.
/// </summary>
/// <param name="sequence">The document numbering.</param>
/// <param name="events">The document event recorder.</param>
public sealed class RfqJournal(IDocumentSequence sequence, IDocumentEventRecorder events)
{
    /// <summary>
    /// Takes the next number of the gapless "rfq" series of a year.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The RFQ number.</returns>
    public async Task<string> NextNumberAsync(int year, CancellationToken cancellationToken) =>
        (await sequence.NextAsync(DocumentTypes.Rfq, year, cancellationToken).ConfigureAwait(false)).Number;

    /// <summary>
    /// Records the creation of an RFQ.
    /// </summary>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="number">The RFQ number.</param>
    /// <param name="suppliers">The number of invited suppliers.</param>
    /// <param name="lines">The number of RFQ lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is recorded.</returns>
    public Task RecordCreatedAsync(Guid rfqId, string number, int suppliers, int lines, CancellationToken cancellationToken) =>
        events.RecordAsync(
            DocumentTypes.Rfq,
            rfqId,
            "created",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["rfq_number"] = number, ["suppliers"] = suppliers, ["lines"] = lines },
            cancellationToken);

    /// <summary>
    /// Records an event of an RFQ (the Laravel "RFQ_UPDATED", "RFQ_PUBLISHED", "RFQ_AWARDED", ... audit entries).
    /// </summary>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="name">The event name.</param>
    /// <param name="payload">The event payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is recorded.</returns>
    public Task RecordAsync(Guid rfqId, string name, IReadOnlyDictionary<string, object?>? payload, CancellationToken cancellationToken) =>
        events.RecordAsync(DocumentTypes.Rfq, rfqId, name, payload, cancellationToken);
}
