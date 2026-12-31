// <copyright file="EventEnvelope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.Application.Outbox;

/// <summary>A delivery: the metadata of an event and its serialized body.</summary>
/// <param name="EventId">The event.</param>
/// <param name="AggregateId">The aggregate.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="EventType">The event type.</param>
/// <param name="Version">The contract version.</param>
/// <param name="OccurredAt">When the fact happened (UTC).</param>
/// <param name="CorrelationId">The correlation id.</param>
/// <param name="Payload">The JSON body.</param>
public sealed record EventEnvelope(Guid EventId, Guid AggregateId, Guid TenantId, string EventType, int Version, DateTimeOffset OccurredAt, string? CorrelationId, string Payload)
{
    /// <summary>Builds the envelope of a stored message.</summary>
    /// <param name="message">The message.</param>
    /// <returns>The envelope.</returns>
    public static EventEnvelope From(OutboxMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return new EventEnvelope(
            message.Id,
            message.AggregateId,
            message.TenantId ?? Guid.Empty,
            message.EventType,
            message.EventVersion,
            new DateTimeOffset(DateTime.SpecifyKind(message.OccurredAt, DateTimeKind.Utc)),
            message.CorrelationId,
            message.Payload);
    }
}
