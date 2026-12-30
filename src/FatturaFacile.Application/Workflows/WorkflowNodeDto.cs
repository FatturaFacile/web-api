// <copyright file="WorkflowNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Workflows;

/// <summary>A node of a workflow graph.</summary>
public sealed record WorkflowNodeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the definition.</summary>
    public Guid WorkflowDefinitionId { get; init; }

    /// <summary>Gets the key.</summary>
    public string NodeKey { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string NodeType { get; init; } = string.Empty;

    /// <summary>Gets the voting rule.</summary>
    public string? ApprovalType { get; init; }

    /// <summary>Gets the kind of assignee.</summary>
    public string? AssigneeType { get; init; }

    /// <summary>Gets the assignee.</summary>
    public string? AssigneeId { get; init; }

    /// <summary>Gets the step timeout in hours.</summary>
    public int? TimeoutHours { get; init; }

    /// <summary>Gets the escalation rule.</summary>
    public Guid? EscalationRuleId { get; init; }

    /// <summary>Gets the business calendar.</summary>
    public Guid? BusinessCalendarId { get; init; }

    /// <summary>Gets the designer metadata.</summary>
    public JsonElement UiMetadata { get; init; }

    /// <summary>Gets the free configuration of the designer.</summary>
    public JsonElement Config { get; init; }

    /// <summary>Gets the horizontal position on the canvas.</summary>
    public int? PositionX { get; init; }

    /// <summary>Gets the vertical position on the canvas.</summary>
    public int? PositionY { get; init; }
}
