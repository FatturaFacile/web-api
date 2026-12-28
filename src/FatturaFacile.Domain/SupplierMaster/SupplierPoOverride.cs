// <copyright file="SupplierPoOverride.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierMaster;

/// <summary>An audited override of the supplier compliance gate ("supplier_po_overrides").</summary>
public sealed class SupplierPoOverride : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the covered stages, comma separated.</summary>
    public string Actions { get; set; } = string.Empty;

    /// <summary>Gets or sets the justification.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>Gets or sets the last valid day.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets who granted it.</summary>
    public Guid? GrantedBy { get; set; }

    /// <summary>Gets or sets when it was revoked.</summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>Gets or sets who revoked it.</summary>
    public Guid? RevokedBy { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
