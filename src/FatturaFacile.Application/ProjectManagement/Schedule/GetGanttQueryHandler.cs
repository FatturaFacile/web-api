// <copyright file="GetGanttQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>Handles <see cref="GetGanttQuery"/>.</summary>
/// <param name="projects">The project book.</param>
/// <param name="network">The task network.</param>
/// <param name="assignments">The assignments.</param>
public sealed class GetGanttQueryHandler(
    ProjectBook projects,
    TaskNetwork network,
    IRepository<PrjTaskAssignment> assignments) : IRequestHandler<GetGanttQuery, GanttDto>
{
    /// <inheritdoc/>
    public Task<GanttDto> Handle(GetGanttQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static GanttTaskDto Bar(PrjTask task, TaskScheduleDto schedule, IReadOnlyList<PrjTaskAssignment> people, IReadOnlyList<PrjTaskDependency> links) => new()
    {
        Id = task.Id,
        TaskNumber = task.TaskNumber,
        WbsCode = task.WbsCode,
        Title = task.Title,
        ParentTaskId = task.ParentTaskId,
        PhaseId = task.PhaseId,
        Status = task.Status,
        ProgressPercentage = task.ProgressPercentage,
        PlannedStartDate = task.PlannedStartDate,
        PlannedEndDate = task.PlannedEndDate,
        BaselineStartDate = task.BaselineStartDate,
        BaselineEndDate = task.BaselineEndDate,
        ActualStartDate = task.ActualStartDate,
        ActualEndDate = task.ActualEndDate,
        StartVarianceDays = task.BaselineStartDate is { } start ? task.PlannedStartDate.DayNumber - start.DayNumber : null,
        FinishVarianceDays = task.BaselineEndDate is { } end ? task.PlannedEndDate.DayNumber - end.DayNumber : null,
        EstimatedHours = task.EstimatedHours,
        ActualHours = task.ActualHours,
        AssigneeUserIds = [.. people.Where(a => a.TaskId == task.Id).Select(a => a.UserId)],
        Dependencies = [.. links.Where(d => d.SuccessorTaskId == task.Id).Select(d => new GanttLinkDto(d.Id, d.PredecessorTaskId, d.DependencyType, d.LagDays))],
        EarlyStart = schedule.EarlyStart,
        EarlyFinish = schedule.EarlyFinish,
        LateStart = schedule.LateStart,
        LateFinish = schedule.LateFinish,
        TotalFloatDays = schedule.TotalFloatDays,
        IsCritical = schedule.IsCritical,
    };

    private async Task<GanttDto> HandleCoreAsync(GetGanttQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var described = await projects.DescribeAsync(project, cancellationToken).ConfigureAwait(false);
        var (tasks, links) = await network.LoadAsync(project.Id, cancellationToken).ConfigureAwait(false);
        List<Guid> ids = [.. tasks.Select(t => t.Id)];
        var people = await assignments.ListAsync(a => ids.Contains(a.TaskId), cancellationToken).ConfigureAwait(false);
        var path = TaskNetwork.Compute(project, tasks, links);
        return new GanttDto
        {
            ProjectId = project.Id,
            ProjectName = project.Name,
            PlannedStartDate = project.PlannedStartDate,
            PlannedEndDate = project.PlannedEndDate,
            BaselineStartDate = project.BaselineStartDate,
            BaselineEndDate = project.BaselineEndDate,
            ProgressPercentage = project.ProgressPercentage,
            ScheduleFinish = path.ProjectFinish,
            CriticalPath = path.CriticalPath,
            Phases = described.Phases ?? [],
            Milestones = described.Milestones ?? [],
            Tasks = [.. tasks.Select(task => Bar(task, path.Tasks[task.Id], people, links))],
        };
    }
}
