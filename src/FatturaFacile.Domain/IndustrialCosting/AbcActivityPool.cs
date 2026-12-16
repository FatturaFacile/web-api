// <copyright file="AbcActivityPool.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>An activity pool of the activity based costing.</summary>
public sealed class AbcActivityPool : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the center that carries the activity.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of activity.</summary>
    public string ActivityType { get; set; } = ActivityTypes.Custom;

    /// <summary>Gets or sets the cost driver.</summary>
    public Guid? DriverId { get; set; }

    /// <summary>Gets or sets the cost of the activity.</summary>
    public decimal TotalActivityCost { get; set; }

    /// <summary>Gets or sets the driver volume.</summary>
    public decimal TotalDriverVolume { get; set; }

    /// <summary>Gets or sets the cost per driver unit.</summary>
    public decimal CalculatedRatePerDriverUnit { get; set; }

    /// <summary>Gets or sets the standard cost per driver unit.</summary>
    public decimal StandardRatePerDriverUnit { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
