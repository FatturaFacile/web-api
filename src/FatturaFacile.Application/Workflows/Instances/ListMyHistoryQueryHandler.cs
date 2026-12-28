// <copyright file="ListMyHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Lists the decisions of the caller, newest first.</summary>
/// <param name="decisions">The decisions.</param>
/// <param name="instances">The instances.</param>
/// <param name="steps">The steps.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="definitions">The definitions, including deleted ones.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="labels">The document labels.</param>
/// <param name="caller">The caller.</param>
public sealed class ListMyHistoryQueryHandler(
    IRepository<WorkflowApprovalDecision> decisions,
    IRepository<WorkflowInstance> instances,
    IRepository<WorkflowInstanceStep> steps,
    IRepository<WorkflowNode> nodes,
    IWorkflowDefinitionHistory definitions,
    IGridQuery grid,
    WorkflowSubjectLabels labels,
    WorkflowCaller caller)
    : IRequestHandler<ListMyHistoryQuery, GridResult<WorkflowHistoryEntryDto>>
{
    private static readonly GridColumnMap<WorkflowApprovalDecision> _columns = new GridColumnMap<WorkflowApprovalDecision>()
        .Add("decision", d => d.Decision)
        .Add("decided_at", d => d.DecidedAt)
        .Add("comment", d => d.Comment);

    /// <inheritdoc/>
    public Task<GridResult<WorkflowHistoryEntryDto>> Handle(ListMyHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateTime? Midnight(string? day) =>
        string.IsNullOrEmpty(day)
            ? null
            : DateTime.SpecifyKind(DateOnly.ParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);

    private async Task<GridResult<WorkflowHistoryEntryDto>> HandleCoreAsync(ListMyHistoryQuery request, CancellationToken cancellationToken)
    {
        var me = caller.UserId;

        // Joining the instances keeps the decisions within the companies the caller works in.
        var visible = instances.Query();
        var selection = decisions.Query().Where(d => d.UserId == me && visible.Any(i => i.Id == d.WorkflowInstanceId));
        if (!string.IsNullOrEmpty(request.Decision))
        {
            var decision = request.Decision;
            selection = selection.Where(d => d.Decision == decision);
        }

        if (Midnight(request.From) is { } from)
        {
            selection = selection.Where(d => d.DecidedAt >= from);
        }

        if (Midnight(request.To) is { } to)
        {
            var end = to.AddDays(1);
            selection = selection.Where(d => d.DecidedAt < end);
        }

        var ordered = selection.OrderByDescending(d => d.DecidedAt).ThenByDescending(d => d.Id);
        var result = await grid.ExecuteAsync(ordered, _columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<WorkflowHistoryEntryDto>(values);
        }

        var found = result.Page!;
        var items = await PresentAsync(found.Items, me, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<WorkflowHistoryEntryDto>(items, found.Total, found.CurrentPage, found.PerPage));
    }

    private async Task<IReadOnlyList<WorkflowHistoryEntryDto>> PresentAsync(
        IReadOnlyList<WorkflowApprovalDecision> rows,
        Guid me,
        CancellationToken cancellationToken)
    {
        List<Guid> instanceIds = [.. rows.Select(r => r.WorkflowInstanceId).Distinct()];
        List<Guid> stepIds = [.. rows.Select(r => r.WorkflowInstanceStepId).Distinct()];
        var runs = (await instances.ListAsync(i => instanceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var tasks = (await steps.ListAsync(s => stepIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);
        List<Guid> nodeIds = [.. tasks.Values.Select(s => s.WorkflowNodeId).Distinct()];
        var names = (await nodes.ListAsync(n => nodeIds.Contains(n.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(n => n.Id, n => n.Name);
        var found = await definitions.ListIncludingDeletedAsync([.. runs.Values.Select(i => i.WorkflowDefinitionId).Distinct()], cancellationToken)
            .ConfigureAwait(false);
        var byId = found.ToDictionary(d => d.Id);
        var titles = await labels.ReadAsync(runs.Values.Select(i => (i.ApprovableType, i.ApprovableId)), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(r =>
            {
                var run = runs[r.WorkflowInstanceId];
                var definition = byId.GetValueOrDefault(run.WorkflowDefinitionId);
                return new WorkflowHistoryEntryDto
                {
                    DecisionId = r.Id,
                    Decision = r.Decision,
                    Comment = r.Comment,
                    DecidedAt = r.DecidedAt,
                    OnBehalfOf = r.EffectiveUserId == me ? null : r.EffectiveUserId,
                    StepId = r.WorkflowInstanceStepId,
                    WorkflowInstanceId = run.Id,
                    WorkflowCode = definition?.Code,
                    WorkflowName = definition?.Name,
                    ApprovableType = run.ApprovableType,
                    ApprovableId = run.ApprovableId,
                    ApprovableLabel = titles.GetValueOrDefault(run.ApprovableId),
                    StepName = tasks.TryGetValue(r.WorkflowInstanceStepId, out var task) ? names.GetValueOrDefault(task.WorkflowNodeId) : null,
                };
            }),
        ];
    }
}
