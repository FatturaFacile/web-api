// <copyright file="WorkflowTaskQueries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Delegations;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The open steps the caller has to decide.</summary>
/// <param name="instances">The instances.</param>
/// <param name="steps">The steps.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="definitions">The definitions.</param>
/// <param name="caller">The caller.</param>
/// <param name="delegations">Who the caller stands in for.</param>
public sealed class WorkflowTaskQueries(
    IRepository<WorkflowInstance> instances,
    IRepository<WorkflowInstanceStep> steps,
    IRepository<WorkflowNode> nodes,
    IRepository<WorkflowDefinition> definitions,
    WorkflowCaller caller,
    WorkflowDelegations delegations)
{
    /// <summary>The open steps of the caller, of the role of the caller or delegated to the caller, never of the own requests.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IQueryable<WorkflowTaskRow>> OpenAsync(CancellationToken cancellationToken)
    {
        var me = caller.UserId;
        var role = await caller.RoleAsync(cancellationToken).ConfigureAwait(false);
        List<Guid> delegated = [.. (await delegations.StepsForAsync(me, cancellationToken).ConfigureAwait(false)).Select(s => s.StepId)];
        var mine = steps.Query()
            .Where(s => s.AssignedUserId == me || (s.AssignedUserId == null && s.AssignedRole == role))
            .Select(s => s.Id);
        return
            from step in steps.Query()
            where step.Status == WorkflowStepStatuses.Pending && (mine.Contains(step.Id) || delegated.Contains(step.Id))
            join instance in instances.Query() on step.WorkflowInstanceId equals instance.Id
            where instance.Status == WorkflowInstanceStatuses.Pending && instance.InitiatorUserId != me
            join node in nodes.Query() on step.WorkflowNodeId equals node.Id
            join definition in definitions.Query() on instance.WorkflowDefinitionId equals definition.Id
            select new WorkflowTaskRow
            {
                StepId = step.Id,
                InstanceId = instance.Id,
                NodeId = node.Id,
                WorkflowCode = definition.Code,
                WorkflowName = definition.Name,
                NodeName = node.Name,
                ApprovableType = instance.ApprovableType,
                ApprovableId = instance.ApprovableId,
                InitiatedBy = instance.InitiatorUserId,
                AssignedUserId = step.AssignedUserId,
                AssignedRole = step.AssignedRole,
                Status = step.Status,
                TierLevel = step.TierLevel,
                DueAt = step.DueAt,
                EscalationLevel = step.EscalationLevel,
                EscalatedAt = step.EscalatedAt,
                CreatedAt = step.CreatedAt,
            };
    }
}
