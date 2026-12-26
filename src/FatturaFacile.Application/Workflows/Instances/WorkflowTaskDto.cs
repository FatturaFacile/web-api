// <copyright file="WorkflowTaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>An open approval of the caller.</summary>
public sealed record WorkflowTaskDto
{
    /// <summary>Gets the step id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the step id (the name the inbox uses).</summary>
    public Guid StepId { get; init; }

    /// <summary>Gets the instance.</summary>
    public Guid WorkflowInstanceId { get; init; }

    /// <summary>Gets the node.</summary>
    public Guid WorkflowNodeId { get; init; }

    /// <summary>Gets the definition code.</summary>
    public string WorkflowCode { get; init; } = string.Empty;

    /// <summary>Gets the definition name.</summary>
    public string WorkflowName { get; init; } = string.Empty;

    /// <summary>Gets the node name.</summary>
    public string NodeName { get; init; } = string.Empty;

    /// <summary>Gets the subject type.</summary>
    public string ApprovableType { get; init; } = string.Empty;

    /// <summary>Gets the document.</summary>
    public Guid ApprovableId { get; init; }

    /// <summary>Gets the number or title of the document.</summary>
    public string? ApprovableLabel { get; init; }

    /// <summary>Gets the initiator.</summary>
    public Guid InitiatedBy { get; init; }

    /// <summary>Gets the name of the initiator.</summary>
    public string? InitiatorName { get; init; }

    /// <summary>Gets the assigned user.</summary>
    public Guid? AssignedUserId { get; init; }

    /// <summary>Gets the assigned role.</summary>
    public string? AssignedRole { get; init; }

    /// <summary>Gets the delegator (delegations are not available yet).</summary>
    public Guid? ViaDelegationFrom { get; init; }

    /// <summary>Gets the step status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the position in a sequential approval.</summary>
    public int TierLevel { get; init; }

    /// <summary>Gets the due time.</summary>
    public DateTime? DueAt { get; init; }

    /// <summary>Gets a value indicating whether the due time passed.</summary>
    public bool IsOverdue { get; init; }

    /// <summary>Gets the hours left, with one decimal.</summary>
    public string? HoursRemaining { get; init; }

    /// <summary>Gets the escalation level.</summary>
    public int EscalationLevel { get; init; }

    /// <summary>Gets the escalation time.</summary>
    public DateTime? EscalatedAt { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
