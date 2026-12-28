// <copyright file="WorkflowNodeFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows;

/// <summary>The fields of a node sent by the caller.</summary>
public record WorkflowNodeFields
{
    /// <summary>Gets the key.</summary>
    public Optional<string?> NodeKey { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the kind.</summary>
    public Optional<string?> NodeType { get; init; }

    /// <summary>Gets the voting rule.</summary>
    public Optional<string?> ApprovalType { get; init; }

    /// <summary>Gets the kind of assignee.</summary>
    public Optional<string?> AssigneeType { get; init; }

    /// <summary>Gets the assignee.</summary>
    public Optional<string?> AssigneeId { get; init; }

    /// <summary>Gets the step timeout in hours.</summary>
    public Optional<int?> TimeoutHours { get; init; }

    /// <summary>Gets the escalation rule.</summary>
    public Optional<Guid?> EscalationRuleId { get; init; }

    /// <summary>Gets the business calendar.</summary>
    public Optional<Guid?> BusinessCalendarId { get; init; }

    /// <summary>Gets the designer metadata, as JSON.</summary>
    public Optional<string?> UiMetadataJson { get; init; }

    /// <summary>Gets the designer configuration, as JSON.</summary>
    public Optional<string?> ConfigJson { get; init; }

    /// <summary>Gets the horizontal position.</summary>
    public Optional<int?> PositionX { get; init; }

    /// <summary>Gets the vertical position.</summary>
    public Optional<int?> PositionY { get; init; }
}
