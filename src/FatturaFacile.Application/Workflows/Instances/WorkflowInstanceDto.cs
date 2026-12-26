// <copyright file="WorkflowInstanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>A workflow instance.</summary>
public sealed record WorkflowInstanceDto
{
    /// <summary>Gets the instance id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the definition.</summary>
    public Guid WorkflowDefinitionId { get; init; }

    /// <summary>Gets the definition version.</summary>
    public int WorkflowDefinitionVersion { get; init; }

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

    /// <summary>Gets the node the run stands on.</summary>
    public Guid? CurrentNodeId { get; init; }

    /// <summary>Gets the first open step.</summary>
    public Guid? CurrentStepId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the document is locked (never, in this version).</summary>
    public bool LockedFiscalDocument { get; init; }

    /// <summary>Gets the values the conditions read.</summary>
    public JsonElement ContextSnapshot { get; init; }

    /// <summary>Gets the values the conditions read (the name the application uses).</summary>
    public JsonElement Context { get; init; }

    /// <summary>Gets the start time.</summary>
    public DateTime StartedAt { get; init; }

    /// <summary>Gets the completion time.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the initiator.</summary>
    public Guid CreatedBy { get; init; }

    /// <summary>Gets the initiator (the name the application uses).</summary>
    public Guid InitiatorId { get; init; }

    /// <summary>Gets the name of the initiator.</summary>
    public string? InitiatorName { get; init; }

    /// <summary>Gets why the run cannot go on.</summary>
    public string? BlockedReason { get; init; }

    /// <summary>Gets why the instance was closed.</summary>
    public string? ClosingReason { get; init; }

    /// <summary>Gets the definition, without its graph.</summary>
    public WorkflowDefinitionDto? Definition { get; init; }

    /// <summary>Gets the steps, on single instances.</summary>
    public IReadOnlyList<WorkflowInstanceStepDto>? Steps { get; init; }
}
