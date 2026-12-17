// <copyright file="TaskBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Loads tasks, checks their references and builds their answers.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="dependencies">The dependencies.</param>
/// <param name="phases">The phases.</param>
/// <param name="milestones">The milestones.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TaskBook(
    IRepository<PrjTask> tasks,
    IRepository<PrjTaskAssignment> assignments,
    IRepository<PrjTaskDependency> dependencies,
    IRepository<PrjPhase> phases,
    IRepository<PrjMilestone> milestones,
    IMapper mapper)
{
    /// <summary>Refuses a change of a project that is closed or cancelled.</summary>
    /// <param name="project">The project.</param>
    /// <exception cref="Domain.Exceptions.ConflictException">The project is closed.</exception>
    public static void EnsureOpen(PrjProject project)
    {
        ArgumentNullException.ThrowIfNull(project);
        if (PrjVocabulary.FinalStatuses.Contains(project.Status, StringComparer.Ordinal))
        {
            throw PrjErrors.ProjectClosed(project.Status);
        }
    }

    /// <summary>Loads a task.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The loaded record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The task does not exist.</exception>
    public async Task<PrjTask> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await tasks.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PrjErrors.TaskNotFound();

    /// <summary>Checks that phase, milestone and parent belong to the project and that the parent is not in the subtree.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="taskId">The task being changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A reference does not belong to the project.</exception>
    public Task CheckReferencesAsync(Guid projectId, TaskFields fields, Guid? taskId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return VerifyReferencesAsync(projectId, fields, taskId, cancellationToken);
    }

    /// <summary>Builds the answers of tasks with assignments and predecessors.</summary>
    /// <param name="found">The tasks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers in the order of the tasks.</returns>
    public Task<IReadOnlyList<TaskDto>> DescribeAsync(IReadOnlyList<PrjTask> found, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(found);
        return ComposeAsync(found, cancellationToken);
    }

    /// <summary>Builds the answer of a task.</summary>
    /// <param name="task">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public async Task<TaskDto> DescribeAsync(PrjTask task, CancellationToken cancellationToken) =>
        (await DescribeAsync([task], cancellationToken).ConfigureAwait(false))[0];

    private async Task CheckParentAsync(Guid projectId, Guid parent, Guid? taskId, CancellationToken cancellationToken)
    {
        var all = await tasks.ListAsync(t => t.ProjectId == projectId, cancellationToken).ConfigureAwait(false);
        var parents = all.ToDictionary(t => t.Id, t => t.ParentTaskId);
        if (!parents.ContainsKey(parent))
        {
            throw PrjErrors.ParentTaskInvalid();
        }

        // Walk up from the new parent: meeting the task itself would close a loop.
        var seen = new HashSet<Guid>();
        Guid? current = parent;
        while (current is { } id && seen.Add(id))
        {
            if (id == taskId)
            {
                throw PrjErrors.ParentTaskInvalid();
            }

            current = parents.GetValueOrDefault(id);
        }
    }

    private async Task VerifyReferencesAsync(Guid projectId, TaskFields fields, Guid? taskId, CancellationToken cancellationToken)
    {
        if (fields.PhaseId.Value is { } phase && !await phases.AnyAsync(p => p.Id == phase && p.ProjectId == projectId, cancellationToken).ConfigureAwait(false))
        {
            throw PrjErrors.PhaseNotInProject();
        }

        if (fields.MilestoneId.Value is { } milestone && !await milestones.AnyAsync(m => m.Id == milestone && m.ProjectId == projectId, cancellationToken).ConfigureAwait(false))
        {
            throw PrjErrors.MilestoneNotInProject();
        }

        if (fields.ParentTaskId.Value is { } parent)
        {
            await CheckParentAsync(projectId, parent, taskId, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<IReadOnlyList<TaskDto>> ComposeAsync(IReadOnlyList<PrjTask> found, CancellationToken cancellationToken)
    {
        List<Guid> ids = [.. found.Select(t => t.Id)];
        var people = await assignments.ListAsync(a => ids.Contains(a.TaskId), cancellationToken).ConfigureAwait(false);
        var links = await dependencies.ListAsync(d => ids.Contains(d.SuccessorTaskId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. found.Select(task => mapper.Map<TaskDto>(task) with
            {
                Assignments = mapper.Map<List<TaskAssignmentDto>>(people.Where(a => a.TaskId == task.Id).ToList()),
                Dependencies = mapper.Map<List<TaskDependencyDto>>(links.Where(d => d.SuccessorTaskId == task.Id).ToList()),
            }),
        ];
    }
}
