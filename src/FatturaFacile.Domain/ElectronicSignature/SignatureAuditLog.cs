// <copyright file="SignatureAuditLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>
/// An entry of the append-only audit trail of a signature envelope. Every entry stores the hash of the previous one, so a change
/// of the trail is detectable.
/// </summary>
public sealed class SignatureAuditLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The hash that precedes the first entry of a trail.</summary>
    public const string GenesisHash = "0000000000000000000000000000000000000000000000000000000000000000";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the envelope.</summary>
    public Guid EnvelopeId { get; set; }

    /// <summary>Gets or sets the recipient the entry is about.</summary>
    public Guid? RecipientId { get; set; }

    /// <summary>Gets or sets the position in the trail, from 1 without gaps.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the event, see <see cref="SignatureAuditEvents"/>.</summary>
    public string Event { get; set; } = string.Empty;

    /// <summary>Gets or sets who acted: user, recipient, provider or system.</summary>
    public string ActorType { get; set; } = "system";

    /// <summary>Gets or sets the identifier of the actor.</summary>
    public string? ActorId { get; set; }

    /// <summary>Gets or sets the network address of the actor.</summary>
    public string? IpAddress { get; set; }

    /// <summary>Gets or sets the browser of the actor.</summary>
    public string? UserAgent { get; set; }

    /// <summary>Gets or sets the JSON details of the event.</summary>
    public string? MetadataJson { get; set; }

    /// <summary>Gets or sets the SHA-256 of the document at that moment.</summary>
    public string? DocumentSha256 { get; set; }

    /// <summary>Gets or sets the receipt of the certification authority.</summary>
    public string? Receipt { get; set; }

    /// <summary>Gets or sets the RFC 3161 time stamp token.</summary>
    public string? TimestampToken { get; set; }

    /// <summary>Gets or sets the hash of the previous entry.</summary>
    public string PreviousHash { get; set; } = GenesisHash;

    /// <summary>Gets or sets the hash of this entry.</summary>
    public string EntryHash { get; set; } = string.Empty;

    /// <summary>Gets or sets when the event happened (UTC, to the second).</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
