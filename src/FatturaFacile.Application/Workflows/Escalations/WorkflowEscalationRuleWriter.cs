// <copyright file="WorkflowEscalationRuleWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>Writes a rule and checks that a named target is a member.</summary>
/// <param name="people">The members.</param>
public sealed class WorkflowEscalationRuleWriter(IWorkflowPeopleDirectory people)
{
    /// <summary>Applies the fields to a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="fields">The validated fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    /// <exception cref="RequestValidationException">The target is not a member.</exception>
    public Task ApplyAsync(WorkflowEscalationRule rule, WorkflowEscalationRuleFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(fields);
        return ApplyCoreAsync(rule, fields, cancellationToken);
    }

    private async Task ApplyCoreAsync(WorkflowEscalationRule rule, WorkflowEscalationRuleFields fields, CancellationToken cancellationToken)
    {
        var type = fields.EscalateToType.Value!;
        var target = string.Equals(type, WorkflowEscalationTargets.ReportingManager, StringComparison.Ordinal) ? null : fields.EscalateToId.Value;
        if (string.Equals(type, WorkflowEscalationTargets.SpecificUser, StringComparison.Ordinal)
            && (!Guid.TryParse(target, out var userId) || await people.RoleOfAsync(userId, cancellationToken).ConfigureAwait(false) is null))
        {
            throw RequestValidationException.ForField("escalate_to_id", "The user is not a member of this company.");
        }

        rule.Name = fields.Name.Value!;
        rule.ReminderHours = fields.ReminderHours.Value!.Value;
        rule.EscalationHours = fields.EscalationHours.Value!.Value;
        rule.EscalateToType = type;
        rule.EscalateToId = target;
        rule.AutoAction = fields.AutoAction.Value ?? WorkflowAutoActions.Nothing;
    }
}
