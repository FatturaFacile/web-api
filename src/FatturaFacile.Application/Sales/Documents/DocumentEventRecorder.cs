// <copyright file="DocumentEventRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Documents;

/// <summary>
/// <see cref="IDocumentEventRecorder"/> over the "document_events" table: the entry is stamped with the active tenant
/// by the persistence layer and carries the calling user.
/// </summary>
/// <param name="events">The event repository.</param>
/// <param name="currentUser">The caller.</param>
public sealed class DocumentEventRecorder(IRepository<DocumentEvent> events, ICurrentUserService currentUser) : IDocumentEventRecorder
{
    /// <inheritdoc/>
    public Task RecordAsync(string documentType, Guid documentId, string name, IReadOnlyDictionary<string, object?>? payload, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentType);
        var stored = AlertTargetTypes.ToStoredType(documentType) ?? documentType;
        var json = payload is { Count: > 0 } ? JsonSerializer.Serialize(payload) : null;
        return events.AddAsync(new DocumentEvent(stored, documentId, name, currentUser.UserId, json), cancellationToken);
    }
}
