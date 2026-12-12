// <copyright file="EffectTrail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// Writes and reads the audit trail of the effects (Laravel "LifecycleRecorder"). The events are not saved here.
/// </summary>
/// <param name="events">The audit trail.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class EffectTrail(IRepository<EffectLifecycleEvent> events, ICurrentUserService currentUser, IDateTimeProvider clock)
{
    private const string ContingentKey = "contingent_memo";

    /// <summary>Adds an event.</summary>
    /// <param name="step">What happened.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is added.</returns>
    public Task RecordAsync(EffectStep step, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(step);
        var occurred = step.Date.ToDateTime(TimeOnly.FromDateTime(clock.UtcNow), DateTimeKind.Utc);
        var entry = new EffectLifecycleEvent(step.EffectId, step.EventType, step.ToStatus, occurred);
        entry.Record(step.Amount, step.Financials is null ? null : JsonSerializer.Serialize(step.Financials), step.JournalEntryId, currentUser.UserId);
        entry.Trace(step.FromStatus, step.Notes, step.DossierId);
        entry.OnList(step.ListId);
        return events.AddAsync(entry, cancellationToken);
    }

    /// <summary>Tells whether the endorsement of an effect recorded the contingent liability.</summary>
    /// <param name="effectId">The effect.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when recorded.</returns>
    public async Task<bool> ContingentRecordedAsync(Guid effectId, CancellationToken cancellationToken)
    {
        var rows = await events.ListAsync(e => e.PortfolioEffectId == effectId && e.EventType == EffectLifecycleEvent.Endorsed, cancellationToken).ConfigureAwait(false);
        var last = rows.OrderByDescending(e => e.CreatedAt).FirstOrDefault();
        if (last?.Financials is not { Length: > 0 } json)
        {
            return false;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.TryGetProperty(ContingentKey, out var flag) && flag.ValueKind == JsonValueKind.True;
    }
}
