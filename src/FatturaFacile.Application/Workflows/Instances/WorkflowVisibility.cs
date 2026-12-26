// <copyright file="WorkflowVisibility.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Who sees an instance: workflow administrators, the initiator, its approvers, and members who may read the documents of its type.</summary>
/// <param name="instances">The instances.</param>
/// <param name="steps">The steps.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="caller">The caller.</param>
public sealed class WorkflowVisibility(
    IRepository<WorkflowInstance> instances,
    IRepository<WorkflowInstanceStep> steps,
    IRepository<WorkflowApprovalDecision> decisions,
    WorkflowCaller caller)
{
    /// <summary>Narrows a query to what the caller sees.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IQueryable<WorkflowInstance>> ScopeAsync(CancellationToken cancellationToken)
    {
        var query = instances.Query();
        if (await caller.IsDesignerAsync(cancellationToken).ConfigureAwait(false))
        {
            return query;
        }

        List<string> types = [];
        foreach (var type in WorkflowSubjects.Modules.Keys)
        {
            if (await caller.MayReadSubjectAsync(type, cancellationToken).ConfigureAwait(false))
            {
                types.Add(type);
            }
        }

        var me = caller.UserId;
        var role = await caller.RoleAsync(cancellationToken).ConfigureAwait(false);
        var tasks = steps.Query();
        var votes = decisions.Query();
        return query.Where(i => i.InitiatorUserId == me
            || types.Contains(i.ApprovableType)
            || tasks.Any(s => s.WorkflowInstanceId == i.Id && (s.AssignedUserId == me || (s.AssignedUserId == null && s.AssignedRole == role)))
            || votes.Any(d => d.WorkflowInstanceId == i.Id && d.UserId == me));
    }

    /// <summary>The instance, when it exists and the caller sees it.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    /// <exception cref="EntityNotFoundException">The instance does not exist.</exception>
    /// <exception cref="ForbiddenAccessException">The caller cannot see it.</exception>
    public async Task<WorkflowInstance> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var instance = await instances.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw WorkflowErrors.InstanceNotFound();
        var visible = await caller.MayReadSubjectAsync(instance.ApprovableType, cancellationToken).ConfigureAwait(false)
            || await IsParticipantAsync(instance, cancellationToken).ConfigureAwait(false);
        return visible ? instance : throw WorkflowErrors.InstanceForbidden();
    }

    /// <summary>The instance, when the caller may see its audit trail: administrators, the initiator and its approvers.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    /// <exception cref="EntityNotFoundException">The instance does not exist.</exception>
    /// <exception cref="ForbiddenAccessException">The caller cannot see it.</exception>
    public async Task<WorkflowInstance> RequireAuditableAsync(Guid id, CancellationToken cancellationToken)
    {
        var instance = await instances.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw WorkflowErrors.InstanceNotFound();
        return await IsParticipantAsync(instance, cancellationToken).ConfigureAwait(false) ? instance : throw WorkflowErrors.InstanceForbidden();
    }

    private async Task<bool> IsParticipantAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        var me = caller.UserId;
        var id = instance.Id;
        if (instance.InitiatorUserId == me || await caller.IsDesignerAsync(cancellationToken).ConfigureAwait(false))
        {
            return true;
        }

        var role = await caller.RoleAsync(cancellationToken).ConfigureAwait(false);
        return await steps.AnyAsync(
                s => s.WorkflowInstanceId == id && (s.AssignedUserId == me || (s.AssignedUserId == null && s.AssignedRole == role)),
                cancellationToken).ConfigureAwait(false)
            || await decisions.AnyAsync(d => d.WorkflowInstanceId == id && d.UserId == me, cancellationToken).ConfigureAwait(false);
    }
}
