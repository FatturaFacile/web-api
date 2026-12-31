// <copyright file="AssociationAuthorization.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Guardian authorization / consent for a minor member ("assoc_authorizations").
/// </summary>
public sealed class AssociationAuthorization : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the minor member identifier.</summary>
    public Guid MinorMemberId { get; set; }

    /// <summary>Gets or sets the optional guardianship identifier.</summary>
    public Guid? GuardianshipId { get; set; }

    /// <summary>Gets or sets the authorization title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the authorization body text.</summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 hash of the body text.</summary>
    public string BodyHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the status ("pending", "signed", "revoked").</summary>
    public string Status { get; set; } = "pending";

    /// <summary>Gets or sets the optional expiration date.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets when the authorization was signed.</summary>
    public DateTime? SignedAt { get; set; }

    /// <summary>Gets or sets the protected name typed by the signing guardian.</summary>
    public string? SignedNameProtected { get; set; }

    /// <summary>Gets or sets the signer's IP address.</summary>
    public string? SignedIp { get; set; }

    /// <summary>Gets or sets the signer's user agent.</summary>
    public string? SignedUserAgent { get; set; }

    /// <summary>Gets or sets the portal access token identifier used to sign.</summary>
    public Guid? SignedWithTokenId { get; set; }

    /// <summary>Gets or sets when the authorization was revoked.</summary>
    public DateTime? RevokedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
