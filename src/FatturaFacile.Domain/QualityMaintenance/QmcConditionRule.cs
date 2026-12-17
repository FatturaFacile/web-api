// <copyright file="QmcConditionRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>A threshold watched on a parameter of an asset.</summary>
public sealed class QmcConditionRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the parameter.</summary>
    public string ParameterCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the unit.</summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets a value indicating whether values above or below the threshold alarm.</summary>
    public string Direction { get; set; } = "above";

    /// <summary>Gets or sets the warning threshold.</summary>
    public decimal WarningThreshold { get; set; }

    /// <summary>Gets or sets the critical threshold.</summary>
    public decimal CriticalThreshold { get; set; }

    /// <summary>Gets or sets the maintenance plan.</summary>
    public Guid? PlanId { get; set; }

    /// <summary>Gets or sets a value indicating whether a critical reading opens a work order.</summary>
    public bool AutoWorkOrder { get; set; }

    /// <summary>Gets or sets the hours between two automatic work orders.</summary>
    public int CooldownHours { get; set; } = 24;

    /// <summary>Gets or sets a value indicating whether the rule is watched.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets when the rule last opened a work order.</summary>
    public DateTime? LastTriggeredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
