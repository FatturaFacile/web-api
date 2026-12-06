// <copyright file="IDocumentEventRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Documents;

/// <summary>
/// Appends entries to the audit timeline of the sales documents (Laravel "DocumentEventRecorder").
/// </summary>
public interface IDocumentEventRecorder
{
    /// <summary>
    /// Appends an entry; it is stored on the next save of the unit of work.
    /// </summary>
    /// <param name="documentType">The document type (see "DocumentTypes").</param>
    /// <param name="documentId">The document identifier.</param>
    /// <param name="name">The event name, for example "created".</param>
    /// <param name="payload">The event data, when any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entry is tracked.</returns>
    public Task RecordAsync(string documentType, Guid documentId, string name, IReadOnlyDictionary<string, object?>? payload, CancellationToken cancellationToken);
}
