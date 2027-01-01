// <copyright file="SupplierComplianceOverride.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>An emergency override that lets a supplier with a blocking document issue still be ordered from or paid until it expires.</summary>
public sealed class SupplierComplianceOverride : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets what it covers: PURCHASE_ORDER, PAYMENT or BOTH.</summary>
    public string Scope { get; set; } = string.Empty;

    /// <summary>Gets or sets why it was granted.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>Gets or sets who granted it.</summary>
    public Guid GrantedBy { get; set; }

    /// <summary>Gets or sets when it was granted.</summary>
    public DateTime GrantedAt { get; set; }

    /// <summary>Gets or sets when it ends.</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>Gets or sets when it was revoked.</summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>Gets or sets who revoked it.</summary>
    public Guid? RevokedBy { get; set; }

    /// <summary>Gets or sets why it was revoked.</summary>
    public string? RevokeReason { get; set; }

    /// <summary>Gets or sets how many orders or payments it let through.</summary>
    public int UseCount { get; set; }

    /// <summary>Gets or sets when it last let one through.</summary>
    public DateTime? LastUsedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
