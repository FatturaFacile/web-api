// <copyright file="AiAuditTrail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// One entry of the append-only, hash chained audit trail of the AI layer (table "ai_audit_trails"): every inference,
/// suggestion and human decision. Each entry carries the hash of the previous entry of the tenant, so a removed or edited entry
/// breaks the chain. The entry is never updated or deleted.
/// </summary>
public sealed class AiAuditTrail : IEntity, ITenantEntity
{
    /// <summary>Longest event type.</summary>
    public const int EventTypeMaxLength = 40;

    /// <summary>Longest subject type.</summary>
    public const int SubjectTypeMaxLength = 40;

    /// <summary>Longest subject identifier.</summary>
    public const int SubjectIdMaxLength = 64;

    /// <summary>Length of a hash (a SHA-256 in hexadecimal).</summary>
    public const int HashLength = 64;

    private AiAuditTrail()
    {
        EventType = string.Empty;
        Hash = string.Empty;
    }

    /// <inheritdoc/>
    public Guid Id { get; private set; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the position of the entry in the chain of the tenant, from 1.</summary>
    public long Sequence { get; private set; }

    /// <summary>Gets the kind of event.</summary>
    public string EventType { get; private set; }

    /// <summary>Gets the person who caused the event.</summary>
    public Guid? ActorUserId { get; private set; }

    /// <summary>Gets the type of the record the event is about.</summary>
    public string? SubjectType { get; private set; }

    /// <summary>Gets the record the event is about.</summary>
    public string? SubjectId { get; private set; }

    /// <summary>Gets the provider involved.</summary>
    public string? Provider { get; private set; }

    /// <summary>Gets the model involved.</summary>
    public string? Model { get; private set; }

    /// <summary>Gets the confidence of the proposal involved.</summary>
    public decimal? Confidence { get; private set; }

    /// <summary>Gets the data of the event, a JSON object without personal data.</summary>
    public string? PayloadJson { get; private set; }

    /// <summary>Gets the hash of the previous entry of the tenant.</summary>
    public string? PreviousHash { get; private set; }

    /// <summary>Gets the hash of this entry.</summary>
    public string Hash { get; private set; }

    /// <summary>Gets when the entry was written, to the second.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Creates the entry that follows another one in the chain of a tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="sequence">The position in the chain, from 1.</param>
    /// <param name="eventType">The kind of event.</param>
    /// <param name="occurredAt">When the event happened (UTC); the entry keeps it to the second.</param>
    /// <param name="previousHash">The hash of the previous entry, or <see langword="null"/> for the first one.</param>
    /// <param name="details">What the event is about and its data.</param>
    /// <returns>The entry with its hash.</returns>
    public static AiAuditTrail Create(Guid? tenantId, long sequence, string eventType, DateTime occurredAt, string? previousHash, AiAuditDetails details)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventType);
        ArgumentNullException.ThrowIfNull(details);
        ArgumentOutOfRangeException.ThrowIfLessThan(sequence, 1L);
        var createdAt = new DateTime(occurredAt.Ticks - (occurredAt.Ticks % TimeSpan.TicksPerSecond), DateTimeKind.Utc);
        var confidence = details.Confidence is { } value ? Math.Round(value, 2, MidpointRounding.AwayFromZero) : (decimal?)null;
        var entry = new AiAuditTrail
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            Sequence = sequence,
            EventType = eventType,
            ActorUserId = details.ActorUserId,
            SubjectType = details.SubjectType,
            SubjectId = details.SubjectId,
            Provider = details.Provider,
            Model = details.Model,
            Confidence = confidence,
            PayloadJson = details.PayloadJson,
            PreviousHash = previousHash,
            CreatedAt = createdAt,
        };
        entry.Hash = AiAuditHasher.Hash(entry, tenantId, previousHash);
        return entry;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
