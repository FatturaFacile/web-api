// <copyright file="PrjEvmAlertState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The state of one earned value threshold alert (a metric of the project or of a WBS node), so that a breach is notified once.</summary>
public sealed class PrjEvmAlertState : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the task (WBS node); none for the project.</summary>
    public Guid? WbsNodeId { get; set; }

    /// <summary>Gets or sets the metric: cpi, spi or absorption.</summary>
    public string Metric { get; set; } = string.Empty;

    /// <summary>Gets or sets the node id, or project.</summary>
    public string NodeKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the severity: warning or critical.</summary>
    public string Severity { get; set; } = string.Empty;

    /// <summary>Gets or sets the value that breaches.</summary>
    public decimal MetricValue { get; set; }

    /// <summary>Gets or sets the threshold.</summary>
    public decimal Threshold { get; set; }

    /// <summary>Gets or sets a value indicating whether the breach is open.</summary>
    public bool IsOpen { get; set; }

    /// <summary>Gets or sets when the breach opened.</summary>
    public DateTime OpenedAt { get; set; }

    /// <summary>Gets or sets when the breach was resolved.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>Gets or sets when it was last notified.</summary>
    public DateTime? LastNotifiedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
