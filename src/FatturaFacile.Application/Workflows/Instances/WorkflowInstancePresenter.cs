// <copyright file="WorkflowInstancePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Builds the responses about instances and steps.</summary>
/// <param name="definitions">The definitions, including deleted ones.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="steps">The steps.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="people">The member names.</param>
/// <param name="labels">The document labels.</param>
/// <param name="mapper">The mapper.</param>
public sealed class WorkflowInstancePresenter(
    IWorkflowDefinitionHistory definitions,
    IRepository<WorkflowNode> nodes,
    IRepository<WorkflowInstanceStep> steps,
    IRepository<WorkflowApprovalDecision> decisions,
    IWorkflowPeopleDirectory people,
    WorkflowSubjectLabels labels,
    IMapper mapper)
{
    /// <summary>The instances without their steps.</summary>
    /// <param name="instances">The instances.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyList<WorkflowInstanceDto>> ListAsync(IReadOnlyList<WorkflowInstance> instances, CancellationToken cancellationToken)
    {
        var found = await definitions.ListIncludingDeletedAsync([.. instances.Select(i => i.WorkflowDefinitionId).Distinct()], cancellationToken)
            .ConfigureAwait(false);
        var byId = found.ToDictionary(d => d.Id);
        var names = await people.NamesAsync([.. instances.Select(i => i.InitiatorUserId).Distinct()], cancellationToken).ConfigureAwait(false);
        var titles = await labels.ReadAsync(instances.Select(i => (i.ApprovableType, i.ApprovableId)), cancellationToken).ConfigureAwait(false);
        return
        [
            .. instances.Select(i =>
            {
                var definition = byId.GetValueOrDefault(i.WorkflowDefinitionId);
                return mapper.Map<WorkflowInstanceDto>(i) with
                {
                    WorkflowCode = definition?.Code,
                    WorkflowName = definition?.Name,
                    Definition = definition is null ? null : mapper.Map<WorkflowDefinitionDto>(definition),
                    InitiatorName = names.GetValueOrDefault(i.InitiatorUserId),
                    ApprovableLabel = titles.GetValueOrDefault(i.ApprovableId),
                };
            }),
        ];
    }

    /// <summary>One instance with its steps and decisions.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<WorkflowInstanceDto> ReadAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return ReadCoreAsync(instance, cancellationToken);
    }

    /// <summary>Steps with their node names and decisions.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyList<WorkflowInstanceStepDto>> StepsAsync(IReadOnlyList<WorkflowInstanceStep> rows, CancellationToken cancellationToken)
    {
        List<Guid> stepIds = [.. rows.Select(s => s.Id)];
        List<Guid> nodeIds = [.. rows.Select(s => s.WorkflowNodeId).Distinct()];
        var graphNodes = await nodes.ListAsync(n => nodeIds.Contains(n.Id), cancellationToken).ConfigureAwait(false);
        var votes = await decisions.ListAsync(d => stepIds.Contains(d.WorkflowInstanceStepId), cancellationToken).ConfigureAwait(false);
        var names = await people.NamesAsync([.. votes.Select(v => v.UserId).Distinct()], cancellationToken).ConfigureAwait(false);
        var nodeNames = graphNodes.ToDictionary(n => n.Id, n => n.Name);
        var byStep = votes.OrderBy(v => v.DecidedAt).ThenBy(v => v.Id).ToLookup(v => v.WorkflowInstanceStepId);
        return
        [
            .. rows.OrderBy(s => s.Activation).ThenBy(s => s.TierLevel).ThenBy(s => s.Id).Select(s => mapper.Map<WorkflowInstanceStepDto>(s) with
            {
                Name = nodeNames.GetValueOrDefault(s.WorkflowNodeId),
                Decisions = [.. byStep[s.Id].Select(v => mapper.Map<WorkflowDecisionDto>(v) with { UserName = names.GetValueOrDefault(v.UserId) })],
            }),
        ];
    }

    private async Task<WorkflowInstanceDto> ReadCoreAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        var header = (await ListAsync([instance], cancellationToken).ConfigureAwait(false))[0];
        var id = instance.Id;
        var rows = await steps.ListAsync(s => s.WorkflowInstanceId == id, cancellationToken).ConfigureAwait(false);
        var presented = await StepsAsync(rows, cancellationToken).ConfigureAwait(false);
        return header with
        {
            Steps = presented,
            CurrentStepId = presented.FirstOrDefault(s => string.Equals(s.Status, WorkflowStepStatuses.Pending, StringComparison.Ordinal))?.Id,
        };
    }
}
