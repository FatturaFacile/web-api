// <copyright file="AuditCheckpoint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AuditLedger;

/// <summary>
/// A signed checkpoint of the audit chain (table "audit_checkpoints"): the hash of the chain at a sequence, so that the removal of
/// the tail of the chain is detected. Immutable, except for the external anchor.
/// </summary>
public sealed class AuditCheckpoint : IEntity, ITenantEntity
{
    /// <summary>The daily checkpoint.</summary>
    public const string TypeDaily = "daily";

    /// <summary>The checkpoint of an accounting period.</summary>
    public const string TypePeriod = "period";

    private AuditCheckpoint()
    {
        Type = TypeDaily;
        Hash = string.Empty;
        Signature = string.Empty;
    }

    /// <inheritdoc/>
    public Guid Id { get; private set; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the type, "daily" or "period".
    /// </summary>
    public string Type { get; private set; }

    /// <summary>
    /// Gets the reference of the period ("2026-12-09", "2026-Q4").
    /// </summary>
    public string? PeriodRef { get; private set; }

    /// <summary>
    /// Gets the sequence of the last entry the checkpoint covers.
    /// </summary>
    public long Sequence { get; private set; }

    /// <summary>
    /// Gets the hash of the entry at <see cref="Sequence"/>.
    /// </summary>
    public string Hash { get; private set; }

    /// <summary>
    /// Gets the signature of the checkpoint.
    /// </summary>
    public string Signature { get; private set; }

    /// <summary>
    /// Gets the version of the key that signed the checkpoint.
    /// </summary>
    public int KeyVersion { get; private set; }

    /// <summary>
    /// Gets the instant the checkpoint was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets the instant the checkpoint was anchored outside the system (UTC).
    /// </summary>
    public DateTime? AnchoredAt { get; private set; }

    /// <summary>
    /// Gets the address of the external anchor.
    /// </summary>
    public string? AnchorUri { get; private set; }

    /// <summary>
    /// Creates a checkpoint.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="type">The type.</param>
    /// <param name="periodRef">The period.</param>
    /// <param name="point">The point of the chain the checkpoint seals.</param>
    /// <param name="createdAt">The instant (UTC).</param>
    /// <returns>The checkpoint.</returns>
    public static AuditCheckpoint Create(Guid tenantId, string type, string? periodRef, AuditChainPoint point, DateTime createdAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentNullException.ThrowIfNull(point);

        return new AuditCheckpoint
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            Type = type,
            PeriodRef = periodRef,
            Sequence = point.Sequence,
            Hash = point.Hash,
            Signature = point.Signature,
            KeyVersion = point.KeyVersion,
            CreatedAt = createdAt,
        };
    }

    /// <summary>
    /// Records the external anchor of the checkpoint.
    /// </summary>
    /// <param name="anchoredAt">The instant (UTC).</param>
    /// <param name="anchorUri">The address of the anchor.</param>
    public void Anchor(DateTime anchoredAt, string anchorUri)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(anchorUri);
        AnchoredAt = anchoredAt;
        AnchorUri = anchorUri;
    }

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
