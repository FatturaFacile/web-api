// <copyright file="QmcPlanExtension.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>The quality and maintenance data of a maintenance plan of the asset module.</summary>
public sealed class QmcPlanExtension : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the maintenance plan.</summary>
    public Guid PlanId { get; set; }

    /// <summary>Gets or sets the calendar unit.</summary>
    public string RecurrenceUnit { get; set; } = "monthly";

    /// <summary>Gets or sets the number of units between two executions.</summary>
    public int RecurrenceInterval { get; set; } = 1;

    /// <summary>Gets or sets the safety instructions.</summary>
    public string? SafetyInstructions { get; set; }

    /// <summary>Gets or sets a value indicating whether lockout/tagout is needed.</summary>
    public bool LotoRequired { get; set; }

    /// <summary>Gets or sets the required skills as JSON.</summary>
    public string? RequiredSkills { get; set; }

    /// <summary>Gets or sets the strategy.</summary>
    public string Strategy { get; set; } = "preventive";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
