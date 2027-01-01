// <copyright file="SupplierCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>The outcome of a verification of a supplier (VIES, sanctions, DURC and the like).</summary>
public sealed class SupplierCheck : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the kind of verification.</summary>
    public string CheckType { get; set; } = string.Empty;

    /// <summary>Gets or sets the result: pending, passed or failed.</summary>
    public string Result { get; set; } = string.Empty;

    /// <summary>Gets or sets the day of the check.</summary>
    public DateOnly? CheckedAt { get; set; }

    /// <summary>Gets or sets the last day it holds.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets who recorded it.</summary>
    public Guid? CheckedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
