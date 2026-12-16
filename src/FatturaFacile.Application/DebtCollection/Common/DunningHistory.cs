// <copyright file="DunningHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>Writes the chronological dunning history of a customer shown in the customer record (Laravel "HistoryRecorder").</summary>
/// <param name="events">The events.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class DunningHistory(IRepository<DunningEvent> events, ICurrentUserService currentUser, IDateTimeProvider clock)
{
    /// <summary>Adds an event to the history of a customer.</summary>
    /// <param name="entry">What happened.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is added; the caller saves.</returns>
    public Task RecordAsync(DunningHistoryEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        var row = new DunningEvent
        {
            CustomerId = entry.CustomerId,
            Event = entry.Event,
            Level = entry.Level,
            Amount = entry.Amount,
            Currency = entry.Currency,
            SubjectType = entry.SubjectType,
            SubjectId = entry.SubjectId.ToString("D", CultureInfo.InvariantCulture),
            Payload = entry.Payload is { Count: > 0 } ? JsonSerializer.Serialize(entry.Payload) : null,
            ActorId = currentUser.UserId,
            OccurredAt = clock.UtcNow,
        };
        return events.AddAsync(row, cancellationToken);
    }
}
