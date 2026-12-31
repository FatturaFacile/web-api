// <copyright file="WorkflowNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>A node of a workflow graph.</summary>
public sealed class WorkflowNode : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The step timeout used when none is given, in hours.</summary>
    public const int DefaultTimeoutHours = 48;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the definition.</summary>
    public Guid WorkflowDefinitionId { get; set; }

    /// <summary>Gets or sets the key, unique within the definition.</summary>
    public string NodeKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind, one of <see cref="WorkflowNodeTypes"/>.</summary>
    public string NodeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the voting rule, one of <see cref="WorkflowApprovalTypes"/>.</summary>
    public string? ApprovalType { get; set; }

    /// <summary>Gets or sets the kind of assignee, one of <see cref="WorkflowAssigneeTypes"/>.</summary>
    public string? AssigneeType { get; set; }

    /// <summary>Gets or sets the assignee: a user id, a role, or comma separated user ids.</summary>
    public string? AssigneeId { get; set; }

    /// <summary>Gets or sets the step timeout in hours.</summary>
    public int? TimeoutHours { get; set; } = DefaultTimeoutHours;

    /// <summary>Gets or sets the escalation rule.</summary>
    public Guid? EscalationRuleId { get; set; }

    /// <summary>Gets or sets the business calendar of the time limits; null uses the default calendar.</summary>
    public Guid? BusinessCalendarId { get; set; }

    /// <summary>Gets or sets the designer metadata (position included), as JSON.</summary>
    public string UiMetadataJson { get; set; } = "{}";

    /// <summary>Gets or sets the free configuration of the designer, as JSON. It is never evaluated.</summary>
    public string ConfigJson { get; set; } = "{}";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
