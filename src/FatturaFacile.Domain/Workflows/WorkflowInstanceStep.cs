// <copyright file="WorkflowInstanceStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>The task of one approver on one approval node.</summary>
public sealed class WorkflowInstanceStep : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the instance.</summary>
    public Guid WorkflowInstanceId { get; set; }

    /// <summary>Gets or sets the approval node.</summary>
    public Guid WorkflowNodeId { get; set; }

    /// <summary>Gets or sets the assigned user.</summary>
    public Guid? AssignedUserId { get; set; }

    /// <summary>Gets or sets the assigned tenant role, used when no user is assigned.</summary>
    public string? AssignedRole { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = WorkflowStepStatuses.Pending;

    /// <summary>Gets or sets the position in a sequential approval, from 1.</summary>
    public int TierLevel { get; set; } = 1;

    /// <summary>Gets or sets the entry into the node that created the step: a node entered again starts a new vote.</summary>
    public int Activation { get; set; } = 1;

    /// <summary>Gets or sets the due time.</summary>
    public DateTime? DueAt { get; set; }

    /// <summary>Gets or sets the decision time.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets when the reminder of the escalation rule was recorded.</summary>
    public DateTime? RemindedAt { get; set; }

    /// <summary>Gets or sets the matrix tiers that open after this level, as a JSON list; null when there are none.</summary>
    public string? PendingTiersJson { get; set; }

    /// <summary>Gets or sets the escalation time.</summary>
    public DateTime? EscalatedAt { get; set; }

    /// <summary>Gets or sets the escalation level.</summary>
    public int EscalationLevel { get; set; }

    /// <summary>Gets or sets the concurrency token.</summary>
    public int LockVersion { get; set; } = 1;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
