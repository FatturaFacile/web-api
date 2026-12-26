// <copyright file="WorkflowTransitionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Workflows;
using FluentValidation.Results;

namespace FatturaFacile.Application.Workflows;

/// <summary>The field rules of a transition.</summary>
public static class WorkflowTransitionRules
{
    /// <summary>Checks the outcome, priority and texts of a transition.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="transition">The fields.</param>
    /// <param name="trigger">Whether the outcome is required.</param>
    /// <param name="prefix">The path of the transition in the request.</param>
    public static void Check(ICollection<ValidationFailure> failures, WorkflowTransitionFields transition, Presence trigger, string prefix)
    {
        ArgumentNullException.ThrowIfNull(transition);
        ContractRules.OneOf(failures, prefix + "action_trigger", transition.ActionTrigger, trigger, WorkflowActionTriggers.All);
        if (transition.Priority.Value is < 1 or > 1000)
        {
            ContractRules.Add(failures, prefix + "priority", "The priority field must be between 1 and 1000.");
        }

        ContractRules.Text(failures, prefix + "condition_rules", transition.ConditionRulesJson, Presence.Optional, WorkflowJson.MaxLength);
        ContractRules.Text(failures, prefix + "condition_expression", transition.ConditionExpression, Presence.Optional, 500);
        ContractRules.Text(failures, prefix + "label", transition.Label, Presence.Optional, 100);
    }
}
