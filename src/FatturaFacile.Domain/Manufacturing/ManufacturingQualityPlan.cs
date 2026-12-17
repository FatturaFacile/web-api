// <copyright file="ManufacturingQualityPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>An inspection plan.</summary>
public sealed class ManufacturingQualityPlan : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the tenant.</summary>
    public string PlanCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets receipt, in_process or final.</summary>
    public string InspectionType { get; set; } = string.Empty;

    /// <summary>Gets or sets the inspected item.</summary>
    public Guid? ItemId { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the number of defects still accepted.</summary>
    public int AcceptanceDefectLimit { get; set; }

    /// <summary>Gets or sets a value indicating whether the plan is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
