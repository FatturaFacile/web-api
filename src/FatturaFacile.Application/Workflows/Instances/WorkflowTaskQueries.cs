// <copyright file="WorkflowTaskQueries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The open steps the caller has to decide.</summary>
/// <param name="instances">The instances.</param>
/// <param name="steps">The steps.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="definitions">The definitions.</param>
/// <param name="caller">The caller.</param>
public sealed class WorkflowTaskQueries(
    IRepository<WorkflowInstance> instances,
    IRepository<WorkflowInstanceStep> steps,
    IRepository<WorkflowNode> nodes,
    IRepository<WorkflowDefinition> definitions,
    WorkflowCaller caller)
{
    /// <summary>The open steps assigned to the caller or to the role of the caller, never of the own requests.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IQueryable<WorkflowTaskRow>> OpenAsync(CancellationToken cancellationToken)
    {
        var me = caller.UserId;
        var role = await caller.RoleAsync(cancellationToken).ConfigureAwait(false);
        return
            from step in steps.Query()
            where step.Status == WorkflowStepStatuses.Pending
                && (step.AssignedUserId == me || (step.AssignedUserId == null && step.AssignedRole == role))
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
