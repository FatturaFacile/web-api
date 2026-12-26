// <copyright file="WorkflowTransitionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Workflows;

/// <summary>An edge of a workflow graph.</summary>
public sealed record WorkflowTransitionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the definition.</summary>
    public Guid WorkflowDefinitionId { get; init; }

    /// <summary>Gets the source node.</summary>
    public Guid FromNodeId { get; init; }

    /// <summary>Gets the target node.</summary>
    public Guid ToNodeId { get; init; }

    /// <summary>Gets the outcome that runs the transition.</summary>
    public string ActionTrigger { get; init; } = string.Empty;

    /// <summary>Gets the priority.</summary>
    public int Priority { get; init; }

    /// <summary>Gets the condition rules.</summary>
    public JsonElement ConditionRules { get; init; }

    /// <summary>Gets the free text condition; never evaluated.</summary>
    public string? ConditionExpression { get; init; }

    /// <summary>Gets the label.</summary>
    public string? Label { get; init; }
}
