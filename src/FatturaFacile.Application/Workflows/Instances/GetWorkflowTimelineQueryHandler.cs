// <copyright file="GetWorkflowTimelineQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Builds the timeline: the request, every step, every hand-over and the outcome.</summary>
/// <param name="visibility">The visibility rules.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="steps">The steps.</param>
/// <param name="people">The member names.</param>
public sealed class GetWorkflowTimelineQueryHandler(
    WorkflowVisibility visibility,
    WorkflowInstancePresenter presenter,
    IRepository<WorkflowInstanceStep> steps,
    IWorkflowPeopleDirectory people)
    : IRequestHandler<GetWorkflowTimelineQuery, IReadOnlyList<WorkflowTimelineEntryDto>>
{
    private const string Channel = "web";

    /// <inheritdoc/>
    public Task<IReadOnlyList<WorkflowTimelineEntryDto>> Handle(GetWorkflowTimelineQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<WorkflowTimelineEntryDto>> HandleCoreAsync(GetWorkflowTimelineQuery request, CancellationToken cancellationToken)
    {
        var instance = await visibility.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = instance.Id;
        var rows = await steps.ListAsync(s => s.WorkflowInstanceId == id, cancellationToken).ConfigureAwait(false);
        var presented = await presenter.StepsAsync(rows, cancellationToken).ConfigureAwait(false);
        List<Guid> userIds = [instance.InitiatorUserId, .. rows.Where(s => s.AssignedUserId != null).Select(s => s.AssignedUserId!.Value)];
        var names = await people.NamesAsync([.. userIds.Distinct()], cancellationToken).ConfigureAwait(false);

        List<WorkflowTimelineEntryDto> timeline =
        [
            new WorkflowTimelineEntryDto
            {
                Id = "start",
                Type = WorkflowNodeTypes.Start,
                Status = "completed",
                Actor = names.GetValueOrDefault(instance.InitiatorUserId),
                DecidedAt = instance.StartedAt,
            },
        ];
        foreach (var step in presented)
        {
            var decisions = step.Decisions ?? [];
            var final = decisions.LastOrDefault(d => !string.Equals(d.Decision, WorkflowDecisionTypes.Reassign, StringComparison.Ordinal));
            timeline.AddRange(decisions.Where(d => string.Equals(d.Decision, WorkflowDecisionTypes.Reassign, StringComparison.Ordinal)).Select(d => new WorkflowTimelineEntryDto
            {
                Id = d.Id.ToString(),
                Type = "delegation",
                NodeName = step.Name,
                Status = "reassigned",
                Actor = d.UserName,
                DecidedAt = d.DecidedAt,
                Comment = d.Comment,
                Channel = Channel,
            }));
            var assignee = step.AssignedUserId is { } user ? names.GetValueOrDefault(user) : step.AssignedRole;
            timeline.Add(new WorkflowTimelineEntryDto
            {
                Id = step.Id.ToString(),
                Type = WorkflowNodeTypes.Approval,
                NodeName = step.Name,
                Status = step.Status,
                Actor = final?.UserName ?? assignee,
                DecidedAt = step.CompletedAt,
                DueAt = step.DueAt,
                Comment = final?.Comment,
                Channel = final is null ? null : final.Channel ?? Channel,
            });
        }

        if (instance.CompletedAt is { } completed)
        {
            timeline.Add(new WorkflowTimelineEntryDto
            {
                Id = "end",
                Type = WorkflowNodeTypes.End,
                Status = instance.Status,
                DecidedAt = completed,
                Comment = instance.ClosingReason,
            });
        }

        return timeline;
    }
}
