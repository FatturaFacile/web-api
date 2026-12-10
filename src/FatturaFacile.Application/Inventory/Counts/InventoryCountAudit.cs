// <copyright file="InventoryCountAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Writes the audit trail of the count sessions (the legacy "InventoryCountEvent" log): freeze and unfreeze, assignment, recounts,
/// submission, approvals and rejections, each with the user and the moment.
/// </summary>
/// <param name="events">The audit trail.</param>
public sealed class InventoryCountAudit(IRepository<InventoryCountEvent> events)
{
    /// <summary>
    /// Records an event of a session.
    /// </summary>
    /// <param name="sessionId">The session.</param>
    /// <param name="eventName">The event, one of the constants of <see cref="InventoryCountEvent"/>.</param>
    /// <param name="userId">The user behind the event.</param>
    /// <param name="payload">The details, if any.</param>
    /// <param name="lineId">The line the event is about, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is queued.</returns>
    public Task RecordAsync(Guid sessionId, string eventName, Guid? userId, IReadOnlyDictionary<string, object?>? payload, Guid? lineId, CancellationToken cancellationToken)
    {
        var entry = new InventoryCountEvent(sessionId, eventName, userId);
        entry.Detail(lineId, payload is null || payload.Count == 0 ? null : JsonSerializer.Serialize(payload));
        return events.AddAsync(entry, cancellationToken);
    }
}
