// <copyright file="OutboxMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Outbox;

/// <summary>
/// An event waiting in, or delivered from, the outbox. The identifier of the row is the identifier of the event.
/// State changes go through <see cref="OutboxStateMachine"/>.
/// </summary>
public sealed class OutboxMessage : IEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets or sets the event identifier (UUIDv7).</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the owning tenant.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the aggregate the event belongs to.</summary>
    public Guid AggregateId { get; set; }

    /// <summary>Gets or sets the event type.</summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>Gets or sets the version of the event contract.</summary>
    public int EventVersion { get; set; }

    /// <summary>Gets or sets the serialized event (JSON).</summary>
    public string Payload { get; set; } = string.Empty;

    /// <summary>Gets or sets the correlation id of the request that raised the event.</summary>
    public string? CorrelationId { get; set; }

    /// <summary>Gets or sets when the fact happened (UTC).</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Gets or sets when the row was written (UTC).</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Gets or sets the position of the event in the stream of its aggregate.</summary>
    public long Sequence { get; set; }

    /// <summary>Gets or sets the delivery state.</summary>
    public OutboxMessageStatus Status { get; set; }

    /// <summary>Gets or sets the number of failed delivery attempts.</summary>
    public int Attempts { get; set; }

    /// <summary>Gets or sets the earliest moment of the next attempt (UTC).</summary>
    public DateTime NextAttemptAt { get; set; }

    /// <summary>Gets or sets the error of the last failed attempt.</summary>
    public string? LastError { get; set; }

    /// <summary>Gets or sets when the message was delivered (UTC).</summary>
    public DateTime? DispatchedAt { get; set; }

    /// <summary>Gets or sets when the message was dead-lettered (UTC).</summary>
    public DateTime? DeadLetteredAt { get; set; }

    /// <summary>Gets or sets how many times an administrator replayed the message.</summary>
    public int ReplayCount { get; set; }

    /// <summary>Gets or sets the token of the relay that holds the message.</summary>
    public Guid? ClaimToken { get; set; }

    /// <summary>Gets or sets when the claim of a relay expires (UTC).</summary>
    public DateTime? LeaseUntil { get; set; }

    /// <summary>Gets or sets the optimistic concurrency version of the row.</summary>
    public int LockVersion { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
