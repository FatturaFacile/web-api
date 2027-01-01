// <copyright file="ProcessWorkflowStepClockCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Calendars;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Application.Workflows.Remote;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>Handles <see cref="ProcessWorkflowStepClockCommand"/>; the working hours of a rule count from the moment the step opened.</summary>
/// <param name="steps">The steps.</param>
/// <param name="instances">The instances.</param>
/// <param name="rules">The escalation rules.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="resolver">The approver resolver.</param>
/// <param name="people">The members.</param>
/// <param name="loader">The run loader.</param>
/// <param name="engine">The engine.</param>
/// <param name="trail">The audit chain.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="calendars">The business calendars.</param>
/// <param name="notifier">The approval links.</param>
/// <param name="outcomes">What happens to the documents of closed instances.</param>
public sealed class ProcessWorkflowStepClockCommandHandler(
    IRepository<WorkflowInstanceStep> steps,
    IRepository<WorkflowInstance> instances,
    IRepository<WorkflowEscalationRule> rules,
    IRepository<WorkflowApprovalDecision> decisions,
    WorkflowApproverResolver resolver,
    IWorkflowPeopleDirectory people,
    WorkflowRunLoader loader,
    WorkflowEngine engine,
    WorkflowAuditTrail trail,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    WorkflowCalendars calendars,
    WorkflowApprovalNotifier notifier,
    WorkflowOutcomeDispatcher outcomes)
    : IRequestHandler<ProcessWorkflowStepClockCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ProcessWorkflowStepClockCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Data(params (string Key, object? Value)[] values) =>
        values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal);

    private async Task<bool> HandleCoreAsync(ProcessWorkflowStepClockCommand request, CancellationToken cancellationToken)
    {
        var id = request.StepId;
        var found = await steps.ListAsync(s => s.Id == id && s.Status == WorkflowStepStatuses.Pending, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return false;
        }

        var instance = await instances.GetByIdAsync(found[0].WorkflowInstanceId, cancellationToken).ConfigureAwait(false);
        if (instance is null || instance.BlockedAt is not null || !string.Equals(instance.Status, WorkflowInstanceStatuses.Pending, StringComparison.Ordinal))
        {
            return false;
        }

        var run = await loader.LoadAsync(instance, cancellationToken).ConfigureAwait(false);
        var step = run.Steps.First(s => s.Id == id);
        var ruleId = run.Nodes[step.WorkflowNodeId].EscalationRuleId;
        var rule = ruleId is { } wanted ? await rules.GetByIdAsync(wanted, cancellationToken).ConfigureAwait(false) : null;
        var now = clock.UtcNow;
        bool changed;
        if (step.DueAt <= now)
        {
            await ExpireAsync(run, step, rule?.AutoAction, cancellationToken).ConfigureAwait(false);
            changed = true;
        }
        else
        {
            changed = rule is not null && await FollowRuleAsync(run, step, rule, now, cancellationToken).ConfigureAwait(false);
        }

        if (changed)
        {
            // Escalated steps have a new approver, like the steps the timeout path opened.
            List<WorkflowInstanceStep> assigned = [.. run.Added];
            if (step.EscalatedAt == now)
            {
                assigned.Add(step);
            }

            await notifier.NotifyAsync(instance, assigned, cancellationToken).ConfigureAwait(false);
            await engine.SaveStepsAsync(run, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await outcomes.CompleteAsync(cancellationToken).ConfigureAwait(false);
        }

        return changed;
    }

    private async Task ExpireAsync(WorkflowRun run, WorkflowInstanceStep step, string? autoAction, CancellationToken cancellationToken)
    {
        if (autoAction is not (WorkflowAutoActions.Approve or WorkflowAutoActions.Reject))
        {
            await engine.TimeOutAsync(run, step, cancellationToken).ConfigureAwait(false);
            return;
        }

        var approve = string.Equals(autoAction, WorkflowAutoActions.Approve, StringComparison.Ordinal);
        var decision = approve ? WorkflowDecisionTypes.Approved : WorkflowDecisionTypes.Rejected;

        // The empty user id is the engine itself.
        var vote = new WorkflowApprovalDecision
        {
            WorkflowInstanceId = run.Instance.Id,
            WorkflowInstanceStepId = step.Id,
            Decision = decision,
            Comment = $"Automatic {autoAction} after the time limit.",
            DecidedAt = clock.UtcNow,
        };
        vote.AssignTenant(run.Instance.TenantId);
        await decisions.AddAsync(vote, cancellationToken).ConfigureAwait(false);
        step.Status = approve ? WorkflowStepStatuses.Approved : WorkflowStepStatuses.Rejected;
        step.CompletedAt = clock.UtcNow;
        run.Touch(step);
        await trail.RecordAsync(
            run.Instance,
            WorkflowAuditEvents.Decided,
            actorId: null,
            step.Id,
            Data(("decision", decision), ("automatic", true)),
            cancellationToken).ConfigureAwait(false);
        await engine.SettleAsync(run, step, cancellationToken).ConfigureAwait(false);
    }

    private async Task<bool> FollowRuleAsync(
        WorkflowRun run,
        WorkflowInstanceStep step,
        WorkflowEscalationRule rule,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var opened = step.CreatedAt ?? now;
        var changed = false;
        var time = await calendars.ForAsync(run.Nodes[step.WorkflowNodeId].BusinessCalendarId, cancellationToken).ConfigureAwait(false);
        if (step.RemindedAt is null && time.Add(opened, rule.ReminderHours) <= now)
        {
            step.RemindedAt = now;
            await trail.RecordAsync(
                run.Instance,
                WorkflowAuditEvents.Reminded,
                actorId: null,
                step.Id,
                Data(("user_id", step.AssignedUserId), ("role", step.AssignedRole)),
                cancellationToken).ConfigureAwait(false);
            changed = true;
        }

        if (step.EscalatedAt is null && time.Add(opened, rule.EscalationHours) <= now)
        {
            await EscalateAsync(run, step, rule, now, cancellationToken).ConfigureAwait(false);
            changed = true;
        }

        if (changed)
        {
            run.Touch(step);
        }

        return changed;
    }

    /// <summary>Hands the step to the target of the rule with a fresh time limit; without a usable one, to the administrators.</summary>
    /// <param name="run">The run.</param>
    /// <param name="step">The step.</param>
    /// <param name="rule">The rule.</param>
    /// <param name="now">The time.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    private async Task EscalateAsync(
        WorkflowRun run,
        WorkflowInstanceStep step,
        WorkflowEscalationRule rule,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var initiator = run.Instance.InitiatorUserId;
        var (approver, how) = await TargetAsync(step, rule, initiator, cancellationToken).ConfigureAwait(false);
        if (approver is null)
        {
            var administrators = await resolver.AdministratorsAsync(initiator, cancellationToken).ConfigureAwait(false);
            approver = administrators.Count > 0 ? administrators[0] : null;
            how = "administrators_fallback";
        }

        step.EscalatedAt = now;
        step.EscalationLevel++;
        if (approver is not null)
        {
            step.AssignedUserId = approver.UserId;
            step.AssignedRole = approver.Role;
            var node = run.Nodes[step.WorkflowNodeId];
            var time = await calendars.ForAsync(node.BusinessCalendarId, cancellationToken).ConfigureAwait(false);
            step.DueAt = node.TimeoutHours is { } hours ? time.Add(now, hours) : null;
        }

        await trail.RecordAsync(
            run.Instance,
            WorkflowAuditEvents.Escalated,
            actorId: null,
            step.Id,
            Data(("to_user_id", approver?.UserId), ("to_role", approver?.Role), ("target", approver is null ? "none" : how), ("rule_id", rule.Id)),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<(WorkflowApprover? Approver, string How)> TargetAsync(
        WorkflowInstanceStep step,
        WorkflowEscalationRule rule,
        Guid initiator,
        CancellationToken cancellationToken)
    {
        if (string.Equals(rule.EscalateToType, WorkflowEscalationTargets.SpecificRole, StringComparison.Ordinal))
        {
            var role = rule.EscalateToId ?? string.Empty;
            var holders = await people.MembersWithRoleAsync(role, cancellationToken).ConfigureAwait(false);
            return (holders.Any(u => u != initiator) ? new WorkflowApprover(UserId: null, role) : null, rule.EscalateToType);
        }

        Guid? userId = Guid.TryParse(rule.EscalateToId, out var named) ? named : null;
        if (string.Equals(rule.EscalateToType, WorkflowEscalationTargets.ReportingManager, StringComparison.Ordinal))
        {
            userId = await people.ManagerOfAsync(step.AssignedUserId ?? initiator, cancellationToken).ConfigureAwait(false);
        }

        var usable = userId is { } user && user != initiator && await people.RoleOfAsync(user, cancellationToken).ConfigureAwait(false) is not null;
        return (usable ? new WorkflowApprover(userId, Role: null) : null, rule.EscalateToType);
    }
}
