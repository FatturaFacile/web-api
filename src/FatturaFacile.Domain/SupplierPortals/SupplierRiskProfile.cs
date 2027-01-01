// <copyright file="SupplierRiskProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>The risk flag of a supplier. It informs the buyers and never changes an order.</summary>
public sealed class SupplierRiskProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the level: none, low, medium, high or critical.</summary>
    public string Level { get; set; } = string.Empty;

    /// <summary>Gets or sets the points.</summary>
    public int Score { get; set; }

    /// <summary>Gets or sets the reasons as JSON.</summary>
    public string Reasons { get; set; } = string.Empty;

    /// <summary>Gets or sets when it was calculated.</summary>
    public DateTime EvaluatedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
