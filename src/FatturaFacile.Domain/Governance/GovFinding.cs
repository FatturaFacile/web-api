// <copyright file="GovFinding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>A weakness found by an audit, a control test or another source (table "gov_findings").</summary>
public sealed class GovFinding : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version that stops concurrent changes from losing each other.</summary>
    public int LockVersion { get; }

    /// <summary>Gets or sets the audit that raised it.</summary>
    public Guid? AuditId { get; set; }

    /// <summary>Gets or sets the control it concerns.</summary>
    public Guid? ControlId { get; set; }

    /// <summary>Gets or sets the risk it concerns.</summary>
    public Guid? RiskId { get; set; }

    /// <summary>Gets or sets the progressive code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets where it comes from.</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the severity.</summary>
    public string Severity { get; set; } = string.Empty;

    /// <summary>Gets or sets the recommendation.</summary>
    public string? Recommendation { get; set; }

    /// <summary>Gets or sets the member who owns it.</summary>
    public Guid? OwnerId { get; set; }

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = GovFindingStatuses.Open;

    /// <summary>Gets or sets why the risk was accepted.</summary>
    public string? AcceptedReason { get; set; }

    /// <summary>Gets or sets when the risk was accepted.</summary>
    public DateTime? AcceptedAt { get; set; }

    /// <summary>Gets or sets who accepted the risk.</summary>
    public Guid? AcceptedBy { get; set; }

    /// <summary>Gets or sets when it was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets who closed it.</summary>
    public Guid? ClosedBy { get; set; }

    /// <summary>Gets or sets the closure notes.</summary>
    public string? ClosureNotes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
