// <copyright file="WorkflowSubjectVoter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Delegations;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>
/// Lets the decision endpoint of a document vote on the step of the caller in the running instance of the document, so the
/// levels of the approval hold whichever screen decides.
/// </summary>
/// <param name="instances">The instances.</param>
/// <param name="steps">The steps.</param>
/// <param name="people">The members.</param>
/// <param name="delegations">Who the member stands in for.</param>
/// <param name="recorder">The decisions.</param>
public sealed class WorkflowSubjectVoter(
    IRepository<WorkflowInstance> instances,
    IRepository<WorkflowInstanceStep> steps,
    IWorkflowPeopleDirectory people,
    WorkflowDelegations delegations,
    WorkflowDecisionRecorder recorder)
{
    /// <summary>The pending instance of a document.</summary>
    /// <param name="subjectType">The subject type.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The instance, or <see langword="null"/> when none runs.</returns>
    public async Task<WorkflowInstance?> RunningAsync(string subjectType, Guid documentId, CancellationToken cancellationToken)
    {
        var found = await instances
            .ListAsync(i => i.ApprovableType == subjectType && i.ApprovableId == documentId && i.Status == WorkflowInstanceStatuses.Pending, cancellationToken)
            .ConfigureAwait(false);

        // Lists are untracked: callers close and stamp the instance, so the row is read again to be saved with them.
        return found.Count > 0 ? await instances.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) : null;
    }

    /// <summary>Tells whether an instance still waits for a decision.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a step is pending and the run is not blocked.</returns>
    public Task<bool> IsWaitingAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return IsWaitingCoreAsync(instance, cancellationToken);
    }

    /// <summary>The pending step a member may decide.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="userId">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The step, or <see langword="null"/>.</returns>
    public Task<Guid?> StepForAsync(WorkflowInstance instance, Guid userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return StepForCoreAsync(instance, userId, cancellationToken);
    }

    /// <summary>Records the decision of a member on the pending step and saves it.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="userId">The member.</param>
    /// <param name="approve"><see langword="true"/> to approve.</param>
    /// <param name="comment">The comment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">No pending step is assigned to the member.</exception>
    public async Task VoteAsync(WorkflowInstance instance, Guid userId, bool approve, string? comment, CancellationToken cancellationToken)
    {
        var step = await StepForAsync(instance, userId, cancellationToken).ConfigureAwait(false) ?? throw WorkflowErrors.StepNotAssigned();
        var input = new WorkflowDecisionInput(
            step,
            userId,
            approve ? WorkflowDecisionTypes.Approved : WorkflowDecisionTypes.Rejected,
            string.IsNullOrWhiteSpace(comment) ? null : comment.Trim());
        _ = await recorder.RecordAsync(input, cancellationToken).ConfigureAwait(false);
    }

    private async Task<bool> IsWaitingCoreAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        var id = instance.Id;
        return instance.BlockedAt is null
            && await steps.AnyAsync(s => s.WorkflowInstanceId == id && s.Status == WorkflowStepStatuses.Pending, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> StepForCoreAsync(WorkflowInstance instance, Guid userId, CancellationToken cancellationToken)
    {
        var id = instance.Id;
        var pending = await steps
            .ListAsync(s => s.WorkflowInstanceId == id && s.Status == WorkflowStepStatuses.Pending, cancellationToken)
            .ConfigureAwait(false);
        var role = await people.RoleOfAsync(userId, cancellationToken).ConfigureAwait(false) ?? string.Empty;
        var own = pending.FirstOrDefault(s => s.AssignedUserId == userId
            || (s.AssignedUserId is null && string.Equals(s.AssignedRole, role, StringComparison.Ordinal)));
        if (own is not null)
        {
            return own.Id;
        }

        var active = await delegations.ActiveAsync(cancellationToken).ConfigureAwait(false);
        var amount = WorkflowDelegations.Amount(instance.ContextSnapshotJson);
        return pending
            .FirstOrDefault(s => s.AssignedUserId is { } assignee
                && WorkflowDelegationGraph.StandsIn(active, assignee, userId, instance.ApprovableType, amount))
            ?.Id;
    }
}
