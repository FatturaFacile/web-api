// <copyright file="WorkflowEscalationRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>An escalation rule.</summary>
public sealed record WorkflowEscalationRuleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the reminder hours.</summary>
    public int ReminderHours { get; init; }

    /// <summary>Gets the escalation hours.</summary>
    public int EscalationHours { get; init; }

    /// <summary>Gets the kind of target.</summary>
    public string EscalateToType { get; init; } = string.Empty;

    /// <summary>Gets the target.</summary>
    public string? EscalateToId { get; init; }

    /// <summary>Gets the automatic decision.</summary>
    public string AutoAction { get; init; } = string.Empty;
}
