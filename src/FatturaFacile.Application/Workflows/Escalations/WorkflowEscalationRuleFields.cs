// <copyright file="WorkflowEscalationRuleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>An escalation rule as sent.</summary>
public sealed record WorkflowEscalationRuleFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the reminder hours.</summary>
    public Optional<int?> ReminderHours { get; init; }

    /// <summary>Gets the escalation hours.</summary>
    public Optional<int?> EscalationHours { get; init; }

    /// <summary>Gets the kind of target.</summary>
    public Optional<string?> EscalateToType { get; init; }

    /// <summary>Gets the target.</summary>
    public Optional<string?> EscalateToId { get; init; }

    /// <summary>Gets the automatic decision.</summary>
    public Optional<string?> AutoAction { get; init; }
}
