// <copyright file="WorkflowTransitionFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows;

/// <summary>The fields of a transition sent by the caller.</summary>
public record WorkflowTransitionFields
{
    /// <summary>Gets the source node.</summary>
    public Optional<Guid?> FromNodeId { get; init; }

    /// <summary>Gets the target node.</summary>
    public Optional<Guid?> ToNodeId { get; init; }

    /// <summary>Gets the outcome.</summary>
    public Optional<string?> ActionTrigger { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>Gets the condition rules, as JSON.</summary>
    public Optional<string?> ConditionRulesJson { get; init; }

    /// <summary>Gets the free text condition.</summary>
    public Optional<string?> ConditionExpression { get; init; }

    /// <summary>Gets the label.</summary>
    public Optional<string?> Label { get; init; }
}
