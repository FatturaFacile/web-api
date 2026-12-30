// <copyright file="IntercompanySyncLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Writes the log of a transaction link. The entry is saved by the caller.
/// </summary>
/// <param name="events">The log.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
public sealed class IntercompanySyncLog(IRepository<IntercompanySyncEvent> events, ICurrentUserService currentUser, IDateTimeProvider clock)
{
    /// <summary>Adds an entry.</summary>
    /// <param name="link">The transaction link.</param>
    /// <param name="code">The event code.</param>
    /// <param name="context">The details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="amount">The amount concerned.</param>
    /// <param name="messageKey">The translation key of the message.</param>
    /// <returns>A task that completes when the entry is added.</returns>
    public Task RecordAsync(
        IntercompanyTransactionLink link,
        string code,
        IReadOnlyDictionary<string, object?> context,
        CancellationToken cancellationToken,
        decimal? amount = null,
        string? messageKey = null)
    {
        ArgumentNullException.ThrowIfNull(link);
        var entry = new IntercompanySyncEvent
        {
            GroupId = link.GroupId,
            TransactionId = link.Id,
            Event = code,
            MessageKey = messageKey,
            Context = JsonSerializer.Serialize(context),
            Amount = amount,
            OccurredAt = clock.UtcNow,
            UserId = currentUser.UserId,
        };
        entry.AssignTenant(link.TenantId);
        return events.AddAsync(entry, cancellationToken);
    }
}
