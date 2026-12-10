// <copyright file="CpqAuditEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// An append-only, hash-chained event of the life of a quote (table "cpq_audit_events").
/// </summary>
/// <param name="quoteId">The quote revision.</param>
/// <param name="sequence">The position in the chain, starting at 1.</param>
/// <param name="eventName">The event name ("sent", "converted_to_order").</param>
/// <param name="actor">The acting user or customer.</param>
/// <param name="ipAddress">The address the action came from.</param>
/// <param name="payload">The event data as JSON.</param>
/// <param name="previousHash">The hash of the previous event.</param>
/// <param name="eventHash">The hash of this event.</param>
/// <param name="occurredAt">The time of the event (UTC).</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "An audit event is written once with every field of its hash chain.")]
public sealed class CpqAuditEvent(
    Guid quoteId,
    int sequence,
    string eventName,
    string? actor,
    string? ipAddress,
    string? payload,
    string? previousHash,
    string eventHash,
    DateTime occurredAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the quote revision.</summary>
    public Guid QuoteId { get; } = quoteId;

    /// <summary>Gets the position in the chain.</summary>
    public int Sequence { get; } = sequence;

    /// <summary>Gets the event name.</summary>
    public string EventName { get; } = CatalogText.Required(eventName, 40, nameof(eventName));

    /// <summary>Gets the actor.</summary>
    public string? Actor { get; } = CatalogText.Optional(actor, 190, nameof(actor));

    /// <summary>Gets the address.</summary>
    public string? IpAddress { get; } = CatalogText.Optional(ipAddress, 45, nameof(ipAddress));

    /// <summary>Gets the event data as JSON.</summary>
    public string? Payload { get; } = payload;

    /// <summary>Gets the hash of the previous event.</summary>
    public string? PreviousHash { get; } = previousHash;

    /// <summary>Gets the hash of the event.</summary>
    public string EventHash { get; } = eventHash;

    /// <summary>Gets the time of the event (UTC).</summary>
    public DateTime OccurredAt { get; } = occurredAt;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
