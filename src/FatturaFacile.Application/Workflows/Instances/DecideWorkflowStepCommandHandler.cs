// <copyright file="DecideWorkflowStepCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Delegations;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Records a decision. Only the assignee or a delegate decides, never on the own request; the version of the instance serialises concurrent votes.</summary>
/// <param name="steps">The steps.</param>
/// <param name="instances">The instances.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="people">The members.</param>
/// <param name="caller">The caller.</param>
/// <param name="loader">The run loader.</param>
/// <param name="engine">The engine.</param>
/// <param name="trail">The audit chain.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="delegations">Who the caller stands in for.</param>
public sealed class DecideWorkflowStepCommandHandler(
    IRepository<WorkflowInstanceStep> steps,
    IRepository<WorkflowInstance> instances,
    IRepository<WorkflowApprovalDecision> decisions,
    IWorkflowPeopleDirectory people,
    WorkflowCaller caller,
    WorkflowRunLoader loader,
    WorkflowEngine engine,
    WorkflowAuditTrail trail,
    WorkflowInstancePresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    WorkflowDelegations delegations)
    : IRequestHandler<DecideWorkflowStepCommand, WorkflowInstanceStepDto>
{
    /// <inheritdoc/>
    public Task<WorkflowInstanceStepDto> Handle(DecideWorkflowStepCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string StepStatus(string decision) => decision switch
    {
        WorkflowDecisionTypes.Approved => WorkflowStepStatuses.Approved,
        WorkflowDecisionTypes.Abstained => WorkflowStepStatuses.Abstained,
        WorkflowDecisionTypes.RequestChanges => WorkflowStepStatuses.ChangesRequested,
        _ => WorkflowStepStatuses.Rejected,
    };

    private async Task<WorkflowInstanceStepDto> HandleCoreAsync(DecideWorkflowStepCommand request, CancellationToken cancellationToken)
    {
        var (run, step) = await AuthorizeAsync(request.StepId, cancellationToken).ConfigureAwait(false);
        // A delegate votes as themselves; the effective user is the assignee being replaced.
        var onBehalfOf = step.AssignedUserId is { } assignee && assignee != caller.UserId ? assignee : (Guid?)null;
        var decision = WorkflowDecisionSpellings.Canonical(request.Decision.Value!);
        var comment = string.IsNullOrWhiteSpace(request.Comment.Value) ? null : request.Comment.Value.Trim();
        await (string.Equals(decision, WorkflowDecisionTypes.Reassign, StringComparison.Ordinal)
            ? ReassignAsync(run, step, request.ReassignToUserId.Value!.Value, cancellationToken)
            : CheckVoteAsync(run, step, decision, cancellationToken)).ConfigureAwait(false);

        var vote = new WorkflowApprovalDecision
        {
            WorkflowInstanceId = run.Instance.Id,
            WorkflowInstanceStepId = step.Id,
            UserId = caller.UserId,
            EffectiveUserId = onBehalfOf ?? caller.UserId,
            Decision = decision,
            Comment = comment,
            IpAddress = request.IpAddress,
            UserAgent = request.UserAgent is { Length: > 512 } agent ? agent[..512] : request.UserAgent,
            SignaturePayloadJson = request.SignaturePayloadJson.Value,
            DecidedAt = clock.UtcNow,
        };
        vote.AssignTenant(run.Instance.TenantId);
        await decisions.AddAsync(vote, cancellationToken).ConfigureAwait(false);
        run.Touch(step);
        var reassigned = string.Equals(decision, WorkflowDecisionTypes.Reassign, StringComparison.Ordinal);
        await trail.RecordAsync(
            run.Instance,
            reassigned ? WorkflowAuditEvents.Reassigned : WorkflowAuditEvents.Decided,
            caller.UserId,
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
                await engine.CloseAsync(run, WorkflowInstanceStatuses.Rejected, WorkflowAuditEvents.Rejected, caller.UserId, cancellationToken)
                    .ConfigureAwait(false);
            }
            else
            {
                await engine.SettleAsync(run, step, cancellationToken).ConfigureAwait(false);
            }
        }

        await engine.SaveStepsAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.StepsAsync([step], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<(WorkflowRun Run, WorkflowInstanceStep Step)> AuthorizeAsync(Guid stepId, CancellationToken cancellationToken)
    {
        var found = await steps.ListAsync(s => s.Id == stepId, cancellationToken).ConfigureAwait(false);
        var step = found.Count > 0 ? found[0] : throw WorkflowErrors.StepNotFound();
        var instance = await instances.GetByIdAsync(step.WorkflowInstanceId, cancellationToken).ConfigureAwait(false)
            ?? throw WorkflowErrors.StepNotFound();
        var me = caller.UserId;
        var role = await caller.RoleAsync(cancellationToken).ConfigureAwait(false);
        var assigned = step.AssignedUserId == me
            || (step.AssignedUserId is null && string.Equals(step.AssignedRole, role, StringComparison.Ordinal));
        if (!assigned && !await IsDelegateAsync(step, instance, cancellationToken).ConfigureAwait(false))
        {
            throw WorkflowErrors.StepNotAssigned();
        }

        if (instance.InitiatorUserId == me)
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

    private async Task<bool> IsDelegateAsync(WorkflowInstanceStep step, WorkflowInstance instance, CancellationToken cancellationToken)
    {
        if (step.AssignedUserId is not { } assignee)
        {
            return false;
        }

        var active = await delegations.ActiveAsync(cancellationToken).ConfigureAwait(false);
        return WorkflowDelegationGraph.StandsIn(
            active,
            assignee,
            caller.UserId,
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

    private async Task CheckVoteAsync(WorkflowRun run, WorkflowInstanceStep step, string decision, CancellationToken cancellationToken)
    {
        if (string.Equals(decision, WorkflowDecisionTypes.Abstained, StringComparison.Ordinal)
            && string.Equals(run.Nodes[step.WorkflowNodeId].AssigneeType, WorkflowAssigneeTypes.UserListSequential, StringComparison.Ordinal))
        {
            throw WorkflowErrors.AbstentionNotAllowed();
        }

        if (await HasVotedAsync(run, step, caller.UserId, cancellationToken).ConfigureAwait(false))
        {
            throw WorkflowErrors.DuplicateVote();
        }
    }

    private async Task ReassignAsync(WorkflowRun run, WorkflowInstanceStep step, Guid target, CancellationToken cancellationToken)
    {
        var holdsStep = run.LatestActivation(step.WorkflowNodeId)
            .Any(s => s.AssignedUserId == target && string.Equals(s.Status, WorkflowStepStatuses.Pending, StringComparison.Ordinal));
        var excluded = holdsStep || target == caller.UserId || target == run.Instance.InitiatorUserId;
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
