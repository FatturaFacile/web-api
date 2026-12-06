// <copyright file="PayableEventLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Writes the audit history of the supplier open items (Laravel "OpenItemService::record"): every change of status is kept
/// with who did it, why and the run it belongs to.
/// </summary>
/// <param name="events">The event repository.</param>
/// <param name="clock">The clock.</param>
public sealed class PayableEventLog(IRepository<PayableOpenItemEvent> events, IDateTimeProvider clock)
{
    /// <summary>
    /// Records a change of an item; the event is saved with the unit of work.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="eventName">The event.</param>
    /// <param name="from">The status before.</param>
    /// <param name="to">The status after.</param>
    /// <param name="reason">The audited reason.</param>
    /// <param name="actorId">Who caused the change.</param>
    /// <param name="context">The context of the event, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is tracked.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Mirrors the audit record of the Laravel service; every value is a distinct column of the event.")]
    public Task RecordAsync(
        PayableOpenItem item,
        string eventName,
        string? from,
        string? to,
        string? reason,
        Guid? actorId,
        IReadOnlyDictionary<string, object?>? context,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        var entry = new PayableOpenItemEvent(item.Id, eventName, clock.UtcNow);
        entry.AssignTenant(item.TenantId);
        entry.Describe(from, to, reason, actorId, context is { Count: > 0 } ? JsonSerializer.Serialize(context) : null);
        return events.AddAsync(entry, cancellationToken);
    }
}
