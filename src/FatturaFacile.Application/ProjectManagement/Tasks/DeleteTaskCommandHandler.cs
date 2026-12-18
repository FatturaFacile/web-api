// <copyright file="DeleteTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Handles <see cref="DeleteTaskCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The project book.</param>
/// <param name="book">The task book.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="dependencies">The dependencies.</param>
/// <param name="costs">The cost entries.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="time">The time entries.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteTaskCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    TaskBook book,
    IRepository<PrjTask> tasks,
    IRepository<PrjTaskAssignment> assignments,
    IRepository<PrjTaskDependency> dependencies,
    IRepository<PrjCostEntry> costs,
    IRepository<PrjCostAllocation> allocations,
    IRepository<PrjTimeEntry> time,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteTaskCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var project = await projects.RequireAsync(task.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);

        if (await time.AnyAsync(t => t.TaskId == task.Id, cancellationToken).ConfigureAwait(false))
        {
            throw TimesheetErrors.TaskHasTime();
        }

        if (await costs.AnyAsync(c => c.TaskId == task.Id, cancellationToken).ConfigureAwait(false)
            || await allocations.AnyAsync(a => a.TaskId == task.Id, cancellationToken).ConfigureAwait(false))
        {
            throw CostingErrors.TaskHasCosts();
        }

        if (await tasks.AnyAsync(t => t.ParentTaskId == task.Id, cancellationToken).ConfigureAwait(false))
        {
            throw PrjErrors.TaskHasSubtasks();
        }

        foreach (var link in await dependencies.ListAsync(d => d.PredecessorTaskId == task.Id || d.SuccessorTaskId == task.Id, cancellationToken).ConfigureAwait(false))
        {
            dependencies.Remove(link);
        }

        foreach (var assignment in await assignments.ListAsync(a => a.TaskId == task.Id, cancellationToken).ConfigureAwait(false))
        {
            assignments.Remove(assignment);
        }

        tasks.Remove(task);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
