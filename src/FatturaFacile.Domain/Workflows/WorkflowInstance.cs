// <copyright file="WorkflowInstance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>One run of a published definition for one document.</summary>
public sealed class WorkflowInstance : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IOptimisticallyLocked
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company of the document.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the definition that is run.</summary>
    public Guid WorkflowDefinitionId { get; set; }

    /// <summary>Gets or sets the version of the definition.</summary>
    public int WorkflowDefinitionVersion { get; set; } = 1;

    /// <summary>Gets or sets the subject type of the document.</summary>
    public string ApprovableType { get; set; } = string.Empty;

    /// <summary>Gets or sets the document.</summary>
    public Guid ApprovableId { get; set; }

    /// <summary>Gets or sets the user who asked for the approval.</summary>
    public Guid InitiatorUserId { get; set; }

    /// <summary>Gets or sets the node the run stands on.</summary>
    public Guid? CurrentNodeId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = WorkflowInstanceStatuses.Pending;

    /// <summary>Gets or sets the values the conditions are evaluated against, as a JSON object.</summary>
    public string ContextSnapshotJson { get; set; } = "{}";

    /// <summary>Gets or sets the start time.</summary>
    public DateTime StartedAt { get; set; }

    /// <summary>Gets or sets the completion time.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets the withdrawal time.</summary>
    public DateTime? WithdrawnAt { get; set; }

    /// <summary>Gets or sets why the instance was closed.</summary>
    public string? ClosingReason { get; set; }

    /// <summary>Gets or sets why the run cannot go on.</summary>
    public string? BlockedReason { get; set; }

    /// <summary>Gets or sets when the run stopped.</summary>
    public DateTime? BlockedAt { get; set; }

    /// <summary>Gets or sets the number of audit entries of the instance.</summary>
    public int AuditSequence { get; set; }

    /// <summary>Gets or sets the hash of the newest audit entry.</summary>
    public string? LastAuditHash { get; set; }

    /// <summary>Gets or sets the concurrency token: every change of the run raises it, so two decisions cannot interleave.</summary>
    public int LockVersion { get; set; } = 1;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
