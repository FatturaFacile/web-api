// <copyright file="WorkflowDecisionRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Delegations;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Application.Workflows.Remote;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>
/// Records a decision and saves it. Only the assignee or a delegate decides, never on the own request; the version of the
/// instance serialises concurrent votes.
/// </summary>
/// <param name="steps">The steps.</param>
/// <param name="instances">The instances.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="people">The members.</param>
/// <param name="loader">The run loader.</param>
/// <param name="engine">The engine.</param>
/// <param name="trail">The audit chain.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="delegations">Who the member stands in for.</param>
/// <param name="notifier">The approval links of the next approvers.</param>
/// <param name="outcomes">What happens to the documents of closed instances.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one decision.")]
public sealed class WorkflowDecisionRecorder(
    IRepository<WorkflowInstanceStep> steps,
    IRepository<WorkflowInstance> instances,
    IRepository<WorkflowApprovalDecision> decisions,
    IWorkflowPeopleDirectory people,
    WorkflowRunLoader loader,
    WorkflowEngine engine,
    WorkflowAuditTrail trail,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    WorkflowDelegations delegations,
    WorkflowApprovalNotifier notifier,
    WorkflowOutcomeDispatcher outcomes)
{
    /// <summary>Records the decision.</summary>
    /// <param name="input">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The step.</returns>
    public Task<WorkflowInstanceStep> RecordAsync(WorkflowDecisionInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return RecordCoreAsync(input, cancellationToken);
    }

    private static string StepStatus(string decision) => decision switch
    {
        WorkflowDecisionTypes.Approved => WorkflowStepStatuses.Approved,
        WorkflowDecisionTypes.Abstained => WorkflowStepStatuses.Abstained,
        WorkflowDecisionTypes.RequestChanges => WorkflowStepStatuses.ChangesRequested,
        _ => WorkflowStepStatuses.Rejected,
    };

    private async Task<WorkflowInstanceStep> RecordCoreAsync(WorkflowDecisionInput input, CancellationToken cancellationToken)
    {
        var (run, step) = await AuthorizeAsync(input.StepId, input.UserId, cancellationToken).ConfigureAwait(false);
        // A delegate votes as themselves; the effective user is the assignee being replaced.
        var me = input.UserId;
        run.ActorId = me;
        var onBehalfOf = step.AssignedUserId is { } assignee && assignee != me ? assignee : (Guid?)null;
        var decision = input.Decision;
        var comment = input.Comment;
        var reassigned = string.Equals(decision, WorkflowDecisionTypes.Reassign, StringComparison.Ordinal);
        await (reassigned
            ? ReassignAsync(run, step, me, input.ReassignToUserId!.Value, cancellationToken)
            : CheckVoteAsync(run, step, me, decision, cancellationToken)).ConfigureAwait(false);

        var vote = new WorkflowApprovalDecision
        {
            WorkflowInstanceId = run.Instance.Id,
            WorkflowInstanceStepId = step.Id,
            UserId = me,
            EffectiveUserId = onBehalfOf ?? me,
            Decision = decision,
            Comment = comment,
            IpAddress = input.IpAddress,
            UserAgent = input.UserAgent is { Length: > 512 } agent ? agent[..512] : input.UserAgent,
            SignaturePayloadJson = input.SignaturePayloadJson,
            Channel = input.Channel,
            DecidedAt = clock.UtcNow,
        };
        vote.AssignTenant(run.Instance.TenantId);
        await decisions.AddAsync(vote, cancellationToken).ConfigureAwait(false);
        run.Touch(step);
        await trail.RecordAsync(
            run.Instance,
            reassigned ? WorkflowAuditEvents.Reassigned : WorkflowAuditEvents.Decided,
            me,
            step.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["decision"] = decision,
                ["comment"] = comment,
                ["assignee"] = reassigned ? step.AssignedUserId : null,
                ["on_behalf_of"] = onBehalfOf,
            },
            cancellationToken).ConfigureAwait(false);

        if (!reassigned)
        {
            step.Status = StepStatus(decision);
            step.CompletedAt = clock.UtcNow;
            if (string.Equals(decision, WorkflowDecisionTypes.RequestChanges, StringComparison.Ordinal))
            {
                run.Instance.ClosingReason = "changes_requested";
                await engine.CloseAsync(run, WorkflowInstanceStatuses.Rejected, WorkflowAuditEvents.Rejected, me, cancellationToken)
                    .ConfigureAwait(false);
            }
            else
            {
                await engine.SettleAsync(run, step, cancellationToken).ConfigureAwait(false);
            }
        }

        await notifier.NotifyAsync(run.Instance, reassigned ? [step, .. run.Added] : run.Added, cancellationToken).ConfigureAwait(false);
        await engine.SaveStepsAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await outcomes.CompleteAsync(cancellationToken).ConfigureAwait(false);
        return step;
    }

    private async Task<(WorkflowRun Run, WorkflowInstanceStep Step)> AuthorizeAsync(Guid stepId, Guid me, CancellationToken cancellationToken)
    {
        var found = await steps.ListAsync(s => s.Id == stepId, cancellationToken).ConfigureAwait(false);
        var step = found.Count > 0 ? found[0] : throw WorkflowErrors.StepNotFound();
        var instance = await instances.GetByIdAsync(step.WorkflowInstanceId, cancellationToken).ConfigureAwait(false)
            ?? throw WorkflowErrors.StepNotFound();
        var role = await people.RoleOfAsync(me, cancellationToken).ConfigureAwait(false) ?? string.Empty;
        var assigned = step.AssignedUserId == me
            || (step.AssignedUserId is null && string.Equals(step.AssignedRole, role, StringComparison.Ordinal));
        if (!assigned && !await IsDelegateAsync(step, instance, me, cancellationToken).ConfigureAwait(false))
        {
            throw WorkflowErrors.StepNotAssigned();
        }

        if (instance.InitiatorUserId == me || WorkflowMakers.Read(instance.ContextSnapshotJson).Contains(me))
        {
            throw WorkflowErrors.SelfApproval();
        }

        if (!string.Equals(step.Status, WorkflowStepStatuses.Pending, StringComparison.Ordinal))
        {
            var votes = await decisions.ListAsync(d => d.WorkflowInstanceStepId == stepId, cancellationToken).ConfigureAwait(false);
            throw WorkflowErrors.StepDecided(votes.OrderByDescending(v => v.DecidedAt).FirstOrDefault());
        }

        if (!string.Equals(instance.Status, WorkflowInstanceStatuses.Pending, StringComparison.Ordinal))
        {
            throw WorkflowErrors.InstanceClosed();
        }

        var run = await loader.LoadAsync(instance, cancellationToken).ConfigureAwait(false);
        return (run, run.Steps.First(s => s.Id == stepId));
    }

    private async Task<bool> IsDelegateAsync(WorkflowInstanceStep step, WorkflowInstance instance, Guid me, CancellationToken cancellationToken)
    {
        if (step.AssignedUserId is not { } assignee)
        {
            return false;
        }

        var active = await delegations.ActiveAsync(cancellationToken).ConfigureAwait(false);
        return WorkflowDelegationGraph.StandsIn(
            active,
            assignee,
            me,
            instance.ApprovableType,
            WorkflowDelegations.Amount(instance.ContextSnapshotJson));
    }

    private Task<bool> HasVotedAsync(WorkflowRun run, WorkflowInstanceStep step, Guid userId, CancellationToken cancellationToken)
    {
        List<Guid> activation = [.. run.LatestActivation(step.WorkflowNodeId).Select(s => s.Id)];
        return decisions
            .AnyAsync(
                d => activation.Contains(d.WorkflowInstanceStepId) && d.UserId == userId && d.Decision != WorkflowDecisionTypes.Reassign,
                cancellationToken);
    }

    private async Task CheckVoteAsync(WorkflowRun run, WorkflowInstanceStep step, Guid me, string decision, CancellationToken cancellationToken)
    {
        if (string.Equals(decision, WorkflowDecisionTypes.Abstained, StringComparison.Ordinal)
            && string.Equals(run.Nodes[step.WorkflowNodeId].AssigneeType, WorkflowAssigneeTypes.UserListSequential, StringComparison.Ordinal))
        {
            throw WorkflowErrors.AbstentionNotAllowed();
        }

        if (await HasVotedAsync(run, step, me, cancellationToken).ConfigureAwait(false))
        {
            throw WorkflowErrors.DuplicateVote();
        }
    }

    private async Task ReassignAsync(WorkflowRun run, WorkflowInstanceStep step, Guid me, Guid target, CancellationToken cancellationToken)
    {
        var holdsStep = run.LatestActivation(step.WorkflowNodeId)
            .Any(s => s.AssignedUserId == target && string.Equals(s.Status, WorkflowStepStatuses.Pending, StringComparison.Ordinal));
        var excluded = holdsStep || target == me || target == run.Instance.InitiatorUserId;
        if (excluded
            || await people.RoleOfAsync(target, cancellationToken).ConfigureAwait(false) is null
            || await HasVotedAsync(run, step, target, cancellationToken).ConfigureAwait(false))
        {
            throw WorkflowErrors.ReassignmentInvalid();
        }

        step.AssignedUserId = target;
        step.AssignedRole = null;
    }
}
