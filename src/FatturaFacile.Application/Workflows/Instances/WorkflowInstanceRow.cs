// <copyright file="WorkflowInstanceRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>An instance joined with the name of its definition, for the grid.</summary>
public sealed record WorkflowInstanceRow
{
    /// <summary>Gets the instance.</summary>
    public WorkflowInstance Instance { get; init; } = null!;

    /// <summary>Gets the definition code.</summary>
    public string? WorkflowCode { get; init; }

    /// <summary>Gets the definition name.</summary>
    public string? WorkflowName { get; init; }
}
