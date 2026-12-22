// <copyright file="AssociationCredential.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// QR code or RFID badge credential for a member ("assoc_credentials").
/// </summary>
public sealed class AssociationCredential : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Credential kind for signed QR codes.</summary>
    public const string QrKind = "qr";

    /// <summary>Credential kind for physical RFID/NFC badges.</summary>
    public const string BadgeKind = "badge";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the credential kind ("qr" or "badge").</summary>
    public string Kind { get; set; } = QrKind;

    /// <summary>Gets or sets the public random identifier for QR credentials.</summary>
    public string? PublicId { get; set; }

    /// <summary>Gets or sets the blind-index lookup hash for badge credentials.</summary>
    public string? LookupHash { get; set; }

    /// <summary>Gets or sets the optional expiration timestamp.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Gets or sets when the credential was revoked.</summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>Gets or sets the revocation reason.</summary>
    public string? RevokedReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
