// <copyright file="UpdateTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Handles <see cref="UpdateTaskCommand"/>: managers, or a person assigned to the task.</summary>
/// <param name="access">The access rules.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="projects">The project book.</param>
/// <param name="book">The task book.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateTaskCommandHandler(
    PrjAccess access,
    ICurrentUserService currentUser,
    IRepository<PrjTaskAssignment> assignments,
    ProjectBook projects,
    TaskBook book,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateTaskCommand, TaskDto>
{
    /// <inheritdoc/>
    public Task<TaskDto> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(PrjTask task, UpdateTaskCommand request)
    {
        task.Title = request.Title.Value ?? task.Title;
        task.SortOrder = request.SortOrder.Value ?? task.SortOrder;
        task.Status = request.Status.Value ?? task.Status;
        task.Priority = request.Priority.Value ?? task.Priority;
        task.PlannedStartDate = request.PlannedStartDate.Value ?? task.PlannedStartDate;
        task.PlannedEndDate = request.PlannedEndDate.Value ?? task.PlannedEndDate;
        task.EstimatedHours = request.EstimatedHours.Value ?? task.EstimatedHours;
        task.ProgressPercentage = request.ProgressPercentage.Value ?? task.ProgressPercentage;
        task.Description = request.Description.HasValue ? request.Description.Value : task.Description;
        task.WbsCode = request.WbsCode.HasValue ? request.WbsCode.Value : task.WbsCode;
        task.PhaseId = request.PhaseId.HasValue ? request.PhaseId.Value : task.PhaseId;
        task.MilestoneId = request.MilestoneId.HasValue ? request.MilestoneId.Value : task.MilestoneId;
        task.ParentTaskId = request.ParentTaskId.HasValue ? request.ParentTaskId.Value : task.ParentTaskId;
        task.ActualStartDate = request.ActualStartDate.HasValue ? request.ActualStartDate.Value : task.ActualStartDate;
        task.ActualEndDate = request.ActualEndDate.HasValue ? request.ActualEndDate.Value : task.ActualEndDate;
    }

    private async Task<TaskDto> HandleCoreAsync(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var project = await projects.RequireAsync(task.ProjectId, cancellationToken).ConfigureAwait(false);
        var userId = currentUser.UserId;
        if (!await assignments.AnyAsync(a => a.TaskId == task.Id && a.UserId == userId, cancellationToken).ConfigureAwait(false))
        {
            await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        }

        TaskBook.EnsureOpen(project);
        await book.CheckReferencesAsync(project.Id, request, task.Id, cancellationToken).ConfigureAwait(false);
        if ((request.PlannedEndDate.Value ?? task.PlannedEndDate) < (request.PlannedStartDate.Value ?? task.PlannedStartDate))
        {
            throw PrjErrors.EndBeforeStart();
        }

        Apply(task, request);
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        if (string.Equals(request.Status.Value, PrjVocabulary.TaskCompleted, StringComparison.Ordinal))
        {
            task.ProgressPercentage = 100m;
            task.ActualEndDate ??= today;
        }
        else if (string.Equals(request.Status.Value, PrjVocabulary.TaskInProgress, StringComparison.Ordinal))
        {
            task.ActualStartDate ??= today;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
