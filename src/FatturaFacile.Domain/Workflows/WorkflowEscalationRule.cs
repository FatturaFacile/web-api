// <copyright file="WorkflowEscalationRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>When a pending step is reminded and escalated, to whom, and what happens when its time limit runs out.</summary>
public sealed class WorkflowEscalationRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the hours after which the assignee is reminded.</summary>
    public int ReminderHours { get; set; }

    /// <summary>Gets or sets the hours after which the step is escalated.</summary>
    public int EscalationHours { get; set; }

    /// <summary>Gets or sets the kind of target, one of <see cref="WorkflowEscalationTargets"/>.</summary>
    public string EscalateToType { get; set; } = WorkflowEscalationTargets.ReportingManager;

    /// <summary>Gets or sets the target: a user id or a role.</summary>
    public string? EscalateToId { get; set; }

    /// <summary>Gets or sets the decision taken at the time limit, one of <see cref="WorkflowAutoActions"/>.</summary>
    public string AutoAction { get; set; } = WorkflowAutoActions.Nothing;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
