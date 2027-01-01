// <copyright file="WorkflowDefinitionProvisioner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows;

/// <summary>
/// Gives the definition a module starts: the published definition of the tenant with its code, else the simplest graph
/// (start, one sequential matrix approval, end).
/// </summary>
/// <param name="definitions">The definitions.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="transitions">The transitions.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class WorkflowDefinitionProvisioner(
    IRepository<WorkflowDefinition> definitions,
    IRepository<WorkflowNode> nodes,
    IRepository<WorkflowTransition> transitions,
    ITenantProvider tenant,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>The hours before a step of a provisioned definition times out.</summary>
    public const int StepTimeoutHours = 720;

    /// <summary>Finds or creates the definition; a new one is saved at once.</summary>
    /// <param name="code">The code.</param>
    /// <param name="name">The name of a new definition.</param>
    /// <param name="subjectType">The subject type.</param>
    /// <param name="nodeKey">The key of the approval node of a new definition.</param>
    /// <param name="recreate">Whether a tenant that retired every definition of the code gets a new one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The definition, or <see langword="null"/> when the tenant retired it.</returns>
    public async Task<WorkflowDefinition?> EnsureAsync(
        string code,
        string name,
        string subjectType,
        string nodeKey,
        bool recreate,
        CancellationToken cancellationToken)
    {
        var known = await definitions.ListAsync(d => d.Code == code, cancellationToken).ConfigureAwait(false);
        var usable = known
            .Where(d => d.IsActive && string.Equals(d.Status, WorkflowDefinitionStatuses.Published, StringComparison.Ordinal)
                && string.Equals(d.TargetEntityType, subjectType, StringComparison.Ordinal))
            .OrderByDescending(d => d.Version)
            .FirstOrDefault();
        if (usable is not null || (known.Count > 0 && !recreate))
        {
            return usable;
        }

        var definition = new WorkflowDefinition
        {
            Code = code,
            Name = name,
            TargetEntityType = subjectType,
            Version = known.Count == 0 ? 1 : known.Max(d => d.Version) + 1,
            Status = WorkflowDefinitionStatuses.Published,
            IsActive = true,
            PublishedAt = clock.UtcNow,
        };
        definition.EnsureIdentity();
        definition.AssignTenant(tenant.TenantId);
        await definitions.AddAsync(definition, cancellationToken).ConfigureAwait(false);

        var start = await AddNodeAsync(definition, "start", WorkflowNodeTypes.Start, approval: false, cancellationToken).ConfigureAwait(false);
        var approval = await AddNodeAsync(definition, nodeKey, WorkflowNodeTypes.Approval, approval: true, cancellationToken).ConfigureAwait(false);
        var end = await AddNodeAsync(definition, "end", WorkflowNodeTypes.End, approval: false, cancellationToken).ConfigureAwait(false);
        await AddTransitionAsync(definition, start, approval, WorkflowActionTriggers.Start, cancellationToken).ConfigureAwait(false);
        await AddTransitionAsync(definition, approval, end, WorkflowActionTriggers.Approved, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return definition;
    }

    private async Task<Guid> AddNodeAsync(WorkflowDefinition definition, string key, string type, bool approval, CancellationToken cancellationToken)
    {
        var node = new WorkflowNode
        {
            WorkflowDefinitionId = definition.Id,
            NodeKey = key,
            Name = approval ? definition.Name : key,
            NodeType = type,
            ApprovalType = approval ? WorkflowApprovalTypes.AndParallel : null,
            AssigneeType = approval ? WorkflowAssigneeTypes.MatrixSequential : null,
            TimeoutHours = approval ? StepTimeoutHours : null,
        };
        node.EnsureIdentity();
        node.AssignTenant(definition.TenantId);
        await nodes.AddAsync(node, cancellationToken).ConfigureAwait(false);
        return node.Id;
    }

    private async Task AddTransitionAsync(WorkflowDefinition definition, Guid from, Guid to, string trigger, CancellationToken cancellationToken)
    {
        var transition = new WorkflowTransition
        {
            WorkflowDefinitionId = definition.Id,
            FromNodeId = from,
            ToNodeId = to,
            ActionTrigger = trigger,
        };
        transition.EnsureIdentity();
        transition.AssignTenant(definition.TenantId);
        await transitions.AddAsync(transition, cancellationToken).ConfigureAwait(false);
    }
}
