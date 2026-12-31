// <copyright file="WorkflowDelegations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Delegations;

/// <summary>Who stands in for whom right now.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="instances">The instances.</param>
/// <param name="steps">The steps.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class WorkflowDelegations(
    IRepository<WorkflowDelegation> delegations,
    IRepository<WorkflowInstance> instances,
    IRepository<WorkflowInstanceStep> steps,
    IQueryExecutor executor,
    IDateTimeProvider clock)
{
    /// <summary>The amount the server recorded for the document of an instance.</summary>
    /// <param name="contextSnapshotJson">The context of the instance.</param>
    /// <returns>The amount, when there is one.</returns>
    public static decimal? Amount(string contextSnapshotJson)
    {
        var context = WorkflowJson.Element(contextSnapshotJson);
        return context.ValueKind == JsonValueKind.Object && context.TryGetProperty("amount", out var amount) && amount.TryGetDecimal(out var value)
            ? value
            : null;
    }

    /// <summary>The delegations in force at this moment.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delegations.</returns>
    public Task<IReadOnlyList<WorkflowDelegation>> ActiveAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        return delegations.ListAsync(d => d.IsActive && d.StartsAt <= now && d.EndsAt >= now, cancellationToken);
    }

    /// <summary>The pending steps of other members that a member may decide, never of the own requests.</summary>
    /// <param name="userId">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The steps.</returns>
    public async Task<IReadOnlyList<WorkflowDelegatedStep>> StepsForAsync(Guid userId, CancellationToken cancellationToken)
    {
        var active = await ActiveAsync(cancellationToken).ConfigureAwait(false);
        List<Guid> delegators = [.. WorkflowDelegationGraph.DelegatorsOf(active, userId)];
        if (delegators.Count == 0)
        {
            return [];
        }

        var candidates =
            from step in steps.Query()
            where step.Status == WorkflowStepStatuses.Pending && step.AssignedUserId != null && delegators.Contains(step.AssignedUserId.Value)
            join instance in instances.Query() on step.WorkflowInstanceId equals instance.Id
            where instance.Status == WorkflowInstanceStatuses.Pending && instance.InitiatorUserId != userId
            select new { StepId = step.Id, InstanceId = instance.Id, Assignee = step.AssignedUserId!.Value, instance.ApprovableType, instance.ContextSnapshotJson };
        var found = await executor.ToListAsync(candidates, cancellationToken).ConfigureAwait(false);
        return
        [
            .. found
                .Where(c => WorkflowDelegationGraph.StandsIn(active, c.Assignee, userId, c.ApprovableType, Amount(c.ContextSnapshotJson)))
                .Select(c => new WorkflowDelegatedStep(c.StepId, c.InstanceId)),
        ];
    }
}
