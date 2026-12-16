// <copyright file="ControllingCostCenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Controlling;

/// <summary>
/// A cost center of the controlling module (Mod 064): a node of a tree of responsibilities that the analytical ledger, the jobs and
/// the overhead allocation point at. The Laravel table "analytical_cost_centers"; it is neither the flat dimension list of the general
/// ledger nor the center tree of the analytical accounting module.
/// </summary>
public sealed class ControllingCostCenter : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the parent center, or null for a root.</summary>
    public Guid? ParentId { get; set; }

    /// <summary>Gets or sets the code, unique in the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the type: production, commercial, administrative, auxiliary_service or profit_center.</summary>
    public string CenterType { get; set; } = "production";

    /// <summary>Gets or sets the user who answers for the center.</summary>
    public Guid? ResponsibleUserId { get; set; }

    /// <summary>Gets or sets a value indicating whether the center is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the first day the center is valid.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the last day the center is valid.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
