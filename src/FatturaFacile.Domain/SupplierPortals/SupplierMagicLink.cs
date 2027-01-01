// <copyright file="SupplierMagicLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>A single-use access link sent to a supplier; only the hash of its token is stored.</summary>
public sealed class SupplierMagicLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the purpose.</summary>
    public string Purpose { get; set; } = string.Empty;

    /// <summary>Gets or sets the RFQ or purchase order the link is about.</summary>
    public Guid? SubjectId { get; set; }

    /// <summary>Gets or sets the recipient address.</summary>
    public string SentTo { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 of the token.</summary>
    public string TokenHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the expiry.</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>Gets or sets the redemption time.</summary>
    public DateTime? RedeemedAt { get; set; }

    /// <summary>Gets or sets the revocation time.</summary>
    public DateTime? RevokedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
