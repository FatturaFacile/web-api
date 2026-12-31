// <copyright file="IDomainEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Outbox;

/// <summary>
/// Contract of a fact that happened to one aggregate and that other modules may react to. It is persisted to the outbox
/// in the same transaction as the state change and delivered at least once.
/// </summary>
public interface IDomainEvent
{
    /// <summary>Gets the identifier of the event (UUIDv7); consumers deduplicate on it.</summary>
    public Guid EventId { get; }

    /// <summary>Gets the identifier of the aggregate the event belongs to; delivery order is guaranteed per aggregate only.</summary>
    public Guid AggregateId { get; }

    /// <summary>Gets the version of the event contract, matching "schemas/events/{event-type}/v{version}.schema.json".</summary>
    public int Version { get; }

    /// <summary>Gets when the fact happened, in UTC.</summary>
    public DateTimeOffset OccurredAt { get; }

    /// <summary>Gets the tenant that owns the aggregate.</summary>
    public Guid TenantId { get; }

    /// <summary>Gets the stable event type name, for example "invoicing.invoice.issued".</summary>
    public string EventType { get; }
}
