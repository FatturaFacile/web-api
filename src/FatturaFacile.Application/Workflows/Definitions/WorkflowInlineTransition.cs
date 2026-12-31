// <copyright file="WorkflowInlineTransition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>A transition sent with a new definition, naming its nodes by key.</summary>
public sealed record WorkflowInlineTransition : WorkflowTransitionFields
{
    /// <summary>Gets the key of the source node.</summary>
    public string? From { get; init; }

    /// <summary>Gets the key of the target node.</summary>
    public string? To { get; init; }
}
