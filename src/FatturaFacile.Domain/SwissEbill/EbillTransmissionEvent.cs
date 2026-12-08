// <copyright file="EbillTransmissionEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// One line of the append-only audit trail of a transmission ("ebill_transmission_events").
/// </summary>
public sealed class EbillTransmissionEvent : IEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbillTransmissionEvent"/> class.
    /// </summary>
    /// <param name="transmissionId">The transmission.</param>
    /// <param name="eventType">The type.</param>
    /// <param name="source">Who caused it, one of <see cref="EbillEventSources"/>.</param>
    /// <param name="occurredAt">When it happened.</param>
    public EbillTransmissionEvent(Guid transmissionId, string eventType, string source, DateTime occurredAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventType);
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        Id = Guid.CreateVersion7();
        TransmissionId = transmissionId;
        EventType = eventType;
        Source = source;
        OccurredAt = occurredAt;
    }

    private EbillTransmissionEvent()
    {
    }

    /// <inheritdoc />
    public Guid Id { get; private set; }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the transmission.</summary>
    public Guid TransmissionId { get; }

    /// <summary>Gets the type.</summary>
    public string EventType { get; } = string.Empty;

    /// <summary>Gets the status before.</summary>
    public string? FromStatus { get; private set; }

    /// <summary>Gets the status after.</summary>
    public string? ToStatus { get; private set; }

    /// <summary>Gets who caused it.</summary>
    public string Source { get; } = string.Empty;

    /// <summary>Gets the identifier of the gateway notification.</summary>
    public string? GatewayEventId { get; private set; }

    /// <summary>Gets when it happened.</summary>
    public DateTime OccurredAt { get; }

    /// <summary>Gets the data of the event.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Details { get; private set; }

    /// <summary>Gets the user who caused it.</summary>
    public Guid? CreatedBy { get; private set; }

    /// <summary>Gets when it was written.</summary>
    public DateTime? CreatedAt { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }

    /// <summary>
    /// Sets what changed, before the event is written.
    /// </summary>
    /// <param name="from">The status before.</param>
    /// <param name="to">The status after.</param>
    /// <param name="details">The data of the event.</param>
    public void Describe(string? from, string? to, IReadOnlyDictionary<string, JsonElement>? details)
    {
        FromStatus = from;
        ToStatus = to;
        Details = details is { Count: > 0 } ? details : null;
    }

    /// <summary>
    /// Sets who wrote it, before the event is written.
    /// </summary>
    /// <param name="writtenAt">When it is written.</param>
    /// <param name="userId">The user.</param>
    /// <param name="gatewayEventId">The identifier of the gateway notification.</param>
    public void Sign(DateTime writtenAt, Guid? userId, string? gatewayEventId)
    {
        CreatedAt = writtenAt;
        CreatedBy = userId;
        GatewayEventId = gatewayEventId;
    }
}
