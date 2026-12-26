// <copyright file="ListMyTasksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Lists the open approvals of the caller.</summary>
/// <param name="tasks">The open steps.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="executor">The query executor.</param>
/// <param name="people">The member names.</param>
/// <param name="labels">The document labels.</param>
/// <param name="clock">The clock.</param>
/// <param name="caller">The caller.</param>
public sealed class ListMyTasksQueryHandler(
    WorkflowTaskQueries tasks,
    IRepository<WorkflowApprovalDecision> decisions,
    IGridQuery grid,
    IQueryExecutor executor,
    IWorkflowPeopleDirectory people,
    WorkflowSubjectLabels labels,
    IDateTimeProvider clock,
    WorkflowCaller caller)
    : IRequestHandler<ListMyTasksQuery, WorkflowTaskPage>
{
    private static readonly GridColumnMap<WorkflowTaskRow> _columns = new GridColumnMap<WorkflowTaskRow>()
        .Add("workflow_name", r => r.WorkflowName)
        .Add("instance.definition.name", r => r.WorkflowName)
        .Add("workflow_code", r => r.WorkflowCode)
        .Add("approvable_type", r => r.ApprovableType)
        .Add("instance.approvable_type", r => r.ApprovableType)
        .Add("node_name", r => r.NodeName)
        .Add("node.name", r => r.NodeName)
        .Add("assigned_role", r => r.AssignedRole)
        .Add("tier_level", r => r.TierLevel)
        .Add("due_at", r => r.DueAt)
        .Add("created_at", r => r.CreatedAt);

    /// <inheritdoc/>
    public Task<WorkflowTaskPage> Handle(ListMyTasksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowTaskPage> HandleCoreAsync(ListMyTasksQuery request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var open = await tasks.OpenAsync(cancellationToken).ConfigureAwait(false);
        var pending = await executor.CountAsync(open, cancellationToken).ConfigureAwait(false);
        var breached = await executor.CountAsync(open.Where(r => r.DueAt != null && r.DueAt < now), cancellationToken).ConfigureAwait(false);
        var escalated = await executor.CountAsync(open.Where(r => r.EscalatedAt != null), cancellationToken).ConfigureAwait(false);

        var me = caller.UserId;
        var selection = open;
        selection = request.State switch
        {
            WorkflowTaskStates.Overdue => selection.Where(r => r.DueAt != null && r.DueAt < now),
            WorkflowTaskStates.Escalated => selection.Where(r => r.EscalatedAt != null),
            WorkflowTaskStates.Delegated => selection.Where(r => r.AssignedUserId != null && r.AssignedUserId != me),
            _ => selection,
        };
        if (!string.IsNullOrWhiteSpace(request.DefinitionCode))
        {
            var code = request.DefinitionCode;
            selection = selection.Where(r => r.WorkflowCode == code);
        }

        if (!string.IsNullOrWhiteSpace(request.ApprovableType))
        {
            var type = request.ApprovableType;
            selection = selection.Where(r => r.ApprovableType == type);
        }

        var ordered = selection.OrderBy(r => r.DueAt).ThenBy(r => r.CreatedAt).ThenBy(r => r.StepId);
        var result = await grid.ExecuteAsync(ordered, _columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return new WorkflowTaskPage(GridResult.FromValues<WorkflowTaskDto>(values), pending, breached, escalated);
        }

        var found = result.Page!;
        var items = await PresentAsync(found.Items, now, cancellationToken).ConfigureAwait(false);
        var paged = GridResult.FromPage(new GridPagedResult<WorkflowTaskDto>(items, found.Total, found.CurrentPage, found.PerPage));
        return new WorkflowTaskPage(paged, pending, breached, escalated);
    }

    private async Task<IReadOnlyList<WorkflowTaskDto>> PresentAsync(IReadOnlyList<WorkflowTaskRow> rows, DateTime now, CancellationToken cancellationToken)
    {
        var names = await people.NamesAsync([.. rows.Select(r => r.InitiatedBy).Distinct()], cancellationToken).ConfigureAwait(false);
        var titles = await labels.ReadAsync(rows.Select(r => (r.ApprovableType, r.ApprovableId)), cancellationToken).ConfigureAwait(false);
        List<Guid> stepIds = [.. rows.Select(r => r.StepId)];
        var handOvers = await decisions.ListAsync(d => stepIds.Contains(d.WorkflowInstanceStepId), cancellationToken).ConfigureAwait(false);
        var byStep = handOvers.ToLookup(d => d.WorkflowInstanceStepId);
        return
        [
            .. rows.Select(r => new WorkflowTaskDto
            {
                Id = r.StepId,
                StepId = r.StepId,
                WorkflowInstanceId = r.InstanceId,
                WorkflowNodeId = r.NodeId,
                WorkflowCode = r.WorkflowCode,
                WorkflowName = r.WorkflowName,
                NodeName = r.NodeName,
                ApprovableType = r.ApprovableType,
                ApprovableId = r.ApprovableId,
                ApprovableLabel = titles.GetValueOrDefault(r.ApprovableId),
                InitiatedBy = r.InitiatedBy,
                InitiatorName = names.GetValueOrDefault(r.InitiatedBy),
                AssignedUserId = r.AssignedUserId,
                AssignedRole = r.AssignedRole,
                Status = r.Status,
                TierLevel = r.TierLevel,
                DueAt = r.DueAt,
                IsOverdue = r.DueAt < now,
                HoursRemaining = r.DueAt is { } due ? Math.Round((due - now).TotalHours, 1, MidpointRounding.AwayFromZero).ToString("0.0", CultureInfo.InvariantCulture) : null,
                EscalationLevel = r.EscalationLevel,
                EscalatedAt = r.EscalatedAt,
                CreatedAt = r.CreatedAt,
                ViaDelegationFrom = r.AssignedUserId is { } assignee && assignee != caller.UserId ? assignee : null,
            }),
        ];
    }
}
