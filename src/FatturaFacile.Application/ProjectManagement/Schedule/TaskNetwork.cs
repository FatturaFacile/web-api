// <copyright file="TaskNetwork.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.Projects;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>
/// The critical path of the tasks of a project in calendar days: a task lasts from its planned start to its planned end and
/// starts as early as its predecessors allow, never before the project start.
/// </summary>
/// <param name="tasks">The tasks.</param>
/// <param name="dependencies">The dependencies.</param>
public sealed class TaskNetwork(IRepository<PrjTask> tasks, IRepository<PrjTaskDependency> dependencies)
{
    /// <summary>Computes the schedule of loaded tasks.</summary>
    /// <param name="project">The project.</param>
    /// <param name="found">The tasks.</param>
    /// <param name="links">The links between them.</param>
    /// <returns>The critical path.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The links contain a cycle.</exception>
    public static CriticalPathDto Compute(PrjProject project, IReadOnlyList<PrjTask> found, IReadOnlyList<PrjTaskDependency> links)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(found);
        ArgumentNullException.ThrowIfNull(links);
        if (found.Count == 0)
        {
            return new CriticalPathDto(project.PlannedStartDate, project.PlannedEndDate, 0, [], new Dictionary<Guid, TaskScheduleDto>());
        }

        var first = found.Min(t => t.PlannedStartDate);
        var origin = first < project.PlannedStartDate ? first : project.PlannedStartDate;

        // Every transient node starts at the origin, so only the links move a task; its duration is kept.
        var nodes = found
            .Select(t => new WbsNode
            {
                Id = t.Id,
                NodeType = WbsNodeType.WorkPackage,
                StartDate = origin,
                EndDate = origin.AddDays(Math.Max(0, t.PlannedEndDate.DayNumber - t.PlannedStartDate.DayNumber)),
            })
            .ToList();
        var edges = links
            .Select(d => new TaskDependency
            {
                PredecessorNodeId = d.PredecessorTaskId,
                SuccessorNodeId = d.SuccessorTaskId,
                DependencyType = TypeOf(d.DependencyType),
                LagDays = d.LagDays,
            })
            .ToList();
        var result = CriticalPathEngine.Calculate(nodes, edges, origin);
        if (result.HasCycle)
        {
            throw PrjErrors.ScheduleCycle();
        }

        var finish = result.ProjectFinish!.Value;
        return new CriticalPathDto(
            origin,
            finish,
            finish.DayNumber - origin.DayNumber + 1,
            result.CriticalPath,
            result.Nodes.ToDictionary(n => n.NodeId, n => new TaskScheduleDto(n.EarlyStart, n.EarlyFinish, n.LateStart, n.LateFinish, n.TotalFloatDays, n.IsCritical)));
    }

    /// <summary>Loads the tasks of a project with their links.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tasks in WBS order and the links.</returns>
    public async Task<(IReadOnlyList<PrjTask> Tasks, IReadOnlyList<PrjTaskDependency> Links)> LoadAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var found = await tasks.ListAsync(t => t.ProjectId == projectId, cancellationToken).ConfigureAwait(false);
        List<Guid> ids = [.. found.Select(t => t.Id)];
        var links = await dependencies.ListAsync(d => ids.Contains(d.SuccessorTaskId), cancellationToken).ConfigureAwait(false);
        IReadOnlyList<PrjTask> ordered = [.. found.OrderBy(t => t.SortOrder).ThenBy(t => t.PlannedStartDate).ThenBy(t => t.Id)];
        return (ordered, links);
    }

    private static DependencyType TypeOf(string type) => type switch
    {
        "start_to_start" => DependencyType.SS,
        "finish_to_finish" => DependencyType.FF,
        "start_to_finish" => DependencyType.SF,
        _ => DependencyType.FS,
    };
}
