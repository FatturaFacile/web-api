// <copyright file="WorkflowEscalationRuleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Workflows;
using FluentValidation.Results;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>The field rules of an escalation rule.</summary>
public static class WorkflowEscalationRuleRules
{
    private const int MaxHours = 8760;

    /// <summary>Checks a rule.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="rule">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, WorkflowEscalationRuleFields rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ContractRules.Text(failures, "name", rule.Name, Presence.Required, 255);
        Hours(failures, "reminder_hours", rule.ReminderHours.Value);
        Hours(failures, "escalation_hours", rule.EscalationHours.Value);
        if (rule.EscalationHours.Value <= rule.ReminderHours.Value)
        {
            ContractRules.Add(failures, "escalation_hours", "The escalation hours field must be greater than reminder hours.");
        }

        ContractRules.OneOf(failures, "escalate_to_type", rule.EscalateToType, Presence.Required, WorkflowEscalationTargets.All);
        ContractRules.OneOf(failures, "auto_action", rule.AutoAction, Presence.Optional, WorkflowAutoActions.All);
        var needsTarget = string.Equals(rule.EscalateToType.Value, WorkflowEscalationTargets.SpecificRole, StringComparison.Ordinal)
            || string.Equals(rule.EscalateToType.Value, WorkflowEscalationTargets.SpecificUser, StringComparison.Ordinal);
        ContractRules.Text(failures, "escalate_to_id", rule.EscalateToId, needsTarget ? Presence.Required : Presence.Optional, 255);
    }

    private static void Hours(ICollection<ValidationFailure> failures, string field, int? value)
    {
        if (value is not (>= 1 and <= MaxHours))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be between 1 and 8760.");
        }
    }
}
