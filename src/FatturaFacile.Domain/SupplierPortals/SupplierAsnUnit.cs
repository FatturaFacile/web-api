// <copyright file="SupplierAsnUnit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>
/// A pallet or box of a shipping notice, identified by its SSCC.
/// </summary>
public sealed class SupplierAsnUnit : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets or sets the notice.
    /// </summary>
    public Guid AsnId { get; set; }

    /// <summary>
    /// Gets or sets the serial shipping container code.
    /// </summary>
    public string Sscc { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets pallet or box.
    /// </summary>
    public string UnitType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the gross weight.
    /// </summary>
    public decimal? GrossWeightKg { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
