// <copyright file="GovAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>An internal audit with scope, team and dates (table "gov_audits").</summary>
public sealed class GovAudit : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version that stops concurrent changes from losing each other.</summary>
    public int LockVersion { get; }

    /// <summary>Gets or sets the plan it belongs to.</summary>
    public Guid? AuditPlanId { get; set; }

    /// <summary>Gets or sets the progressive code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of audit.</summary>
    public string AuditType { get; set; } = string.Empty;

    /// <summary>Gets or sets the scope.</summary>
    public string Scope { get; set; } = string.Empty;

    /// <summary>Gets or sets the objectives.</summary>
    public string? Objectives { get; set; }

    /// <summary>Gets or sets the member who leads it.</summary>
    public Guid LeadAuditorId { get; set; }

    /// <summary>Gets or sets the other members of the team.</summary>
    public IList<Guid> TeamMemberIds { get; set; } = [];

    /// <summary>Gets or sets the planned start.</summary>
    public DateOnly PlannedStart { get; set; }

    /// <summary>Gets or sets the planned end.</summary>
    public DateOnly PlannedEnd { get; set; }

    /// <summary>Gets or sets the actual start.</summary>
    public DateOnly? ActualStart { get; set; }

    /// <summary>Gets or sets the actual end.</summary>
    public DateOnly? ActualEnd { get; set; }

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = GovAuditStatuses.Planned;

    /// <summary>Gets or sets the conclusion.</summary>
    public string? Conclusion { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
