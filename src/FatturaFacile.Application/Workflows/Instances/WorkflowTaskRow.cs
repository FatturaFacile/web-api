// <copyright file="WorkflowTaskRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>An open step joined with its instance, node and definition.</summary>
public sealed record WorkflowTaskRow
{
    /// <summary>Gets the step.</summary>
    public Guid StepId { get; init; }

    /// <summary>Gets the instance.</summary>
    public Guid InstanceId { get; init; }

    /// <summary>Gets the node.</summary>
    public Guid NodeId { get; init; }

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

    /// <summary>Gets the initiator.</summary>
    public Guid InitiatedBy { get; init; }

    /// <summary>Gets the assigned user.</summary>
    public Guid? AssignedUserId { get; init; }

    /// <summary>Gets the assigned role.</summary>
    public string? AssignedRole { get; init; }

    /// <summary>Gets the step status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the position in a sequential approval.</summary>
    public int TierLevel { get; init; }

    /// <summary>Gets the due time.</summary>
    public DateTime? DueAt { get; init; }

    /// <summary>Gets the escalation level.</summary>
    public int EscalationLevel { get; init; }

    /// <summary>Gets the escalation time.</summary>
    public DateTime? EscalatedAt { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
