// <copyright file="WorkflowInstanceStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>One approval step.</summary>
public sealed record WorkflowInstanceStepDto
{
    /// <summary>Gets the step id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the instance.</summary>
    public Guid WorkflowInstanceId { get; init; }

    /// <summary>Gets the node.</summary>
    public Guid WorkflowNodeId { get; init; }

    /// <summary>Gets the node (the name the application uses).</summary>
    public Guid NodeId { get; init; }

    /// <summary>Gets the node name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the assigned user.</summary>
    public Guid? AssignedUserId { get; init; }

    /// <summary>Gets the assigned user (the name the application uses).</summary>
    public Guid? AssignedToUserId { get; init; }

    /// <summary>Gets the assigned role.</summary>
    public string? AssignedRole { get; init; }

    /// <summary>Gets the assigned role (the name the application uses).</summary>
    public string? AssignedToRole { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the position in a sequential approval.</summary>
    public int TierLevel { get; init; }

    /// <summary>Gets the position in a sequential approval (the name the application uses).</summary>
    public int StepIndex { get; init; }

    /// <summary>Gets the due time.</summary>
    public DateTime? DueAt { get; init; }

    /// <summary>Gets the decision time.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets the decisions.</summary>
    public IReadOnlyList<WorkflowDecisionDto>? Decisions { get; init; }
}
