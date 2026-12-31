// <copyright file="GovAuditPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>The annual internal audit plan (table "gov_audit_plans"); there is one per company and year.</summary>
public sealed class GovAuditPlan : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version that stops concurrent changes from losing each other.</summary>
    public int LockVersion { get; }

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = GovAuditPlanStatuses.Draft;

    /// <summary>Gets or sets when it was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets who approved it.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when it was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
