// <copyright file="CrmLeadEventRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Records the behaviour of a lead and scores it again.</summary>
/// <param name="events">The behaviour.</param>
/// <param name="leads">The leads.</param>
/// <param name="scorer">The scorer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CrmLeadEventRecorder(
    IRepository<CrmLeadActivityEvent> events,
    IRepository<CrmLead> leads,
    CrmLeadScorer scorer,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Records an event; one with a known external id is returned unchanged.</summary>
    /// <param name="lead">The lead.</param>
    /// <param name="type">The type.</param>
    /// <param name="occurredAt">When it happened.</param>
    /// <param name="metadata">The details.</param>
    /// <param name="externalId">The identifier of the sender.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The event and whether it is new.</returns>
    public Task<(CrmLeadActivityEvent Event, bool Created)> RecordAsync(
        CrmLead lead,
        string type,
        DateTime? occurredAt,
        JsonElement? metadata,
        string? externalId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lead);
        return RecordAsyncCoreAsync(lead, type, occurredAt, metadata, externalId, cancellationToken);
    }

    private async Task<(CrmLeadActivityEvent Event, bool Created)> RecordAsyncCoreAsync(
        CrmLead lead,
        string type,
        DateTime? occurredAt,
        JsonElement? metadata,
        string? externalId,
        CancellationToken cancellationToken)
    {
        var key = string.IsNullOrWhiteSpace(externalId) ? null : externalId;
        var leadId = lead.Id;
        if (key is not null
            && (await events.ListAsync(e => e.LeadId == leadId && e.ExternalId == key, cancellationToken).ConfigureAwait(false)).FirstOrDefault() is { } existing)
        {
            return (existing, false);
        }

        var details = metadata is { ValueKind: JsonValueKind.Object } value ? value.GetRawText() : null;
        var entry = new CrmLeadActivityEvent
        {
            LeadId = leadId,
            Type = type,
            OccurredAt = occurredAt ?? clock.UtcNow,
            Metadata = details is { Length: <= 8000 } ? details : null,
            ExternalId = key,
        };
        await events.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (lead.LastActivityAt is null || lead.LastActivityAt < entry.OccurredAt)
        {
            lead.LastActivityAt = entry.OccurredAt;
        }

        _ = await scorer.ApplyAsync(lead, cancellationToken).ConfigureAwait(false);
        leads.Update(lead);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (entry, true);
    }
}
