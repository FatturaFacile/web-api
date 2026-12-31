// <copyright file="WorkflowHistoryEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>A decision the caller took.</summary>
public sealed record WorkflowHistoryEntryDto
{
    /// <summary>Gets the decision id.</summary>
    public Guid DecisionId { get; init; }

    /// <summary>Gets the decision.</summary>
    public string Decision { get; init; } = string.Empty;

    /// <summary>Gets the comment.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets the decision time.</summary>
    public DateTime DecidedAt { get; init; }

    /// <summary>Gets in whose name, when not the caller.</summary>
    public Guid? OnBehalfOf { get; init; }

    /// <summary>Gets the step.</summary>
    public Guid StepId { get; init; }

    /// <summary>Gets the instance.</summary>
    public Guid WorkflowInstanceId { get; init; }

    /// <summary>Gets the definition code.</summary>
    public string? WorkflowCode { get; init; }

    /// <summary>Gets the definition name.</summary>
    public string? WorkflowName { get; init; }

    /// <summary>Gets the subject type.</summary>
    public string ApprovableType { get; init; } = string.Empty;

    /// <summary>Gets the document.</summary>
    public Guid ApprovableId { get; init; }

    /// <summary>Gets the number or title of the document.</summary>
    public string? ApprovableLabel { get; init; }

    /// <summary>Gets the node name.</summary>
    public string? StepName { get; init; }
}
