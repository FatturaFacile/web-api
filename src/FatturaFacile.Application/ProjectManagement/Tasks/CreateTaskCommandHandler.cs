// <copyright file="CreateTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Handles <see cref="CreateTaskCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The project book.</param>
/// <param name="book">The task book.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateTaskCommandHandler(PrjAccess access, ProjectBook projects, TaskBook book, IRepository<PrjTask> tasks, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateTaskCommand, TaskDto>
{
    /// <inheritdoc/>
    public Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskDto> HandleCoreAsync(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        TaskBook.EnsureOpen(project);
        await book.CheckReferencesAsync(project.Id, request, taskId: null, cancellationToken).ConfigureAwait(false);
        var task = new PrjTask
        {
            ProjectId = project.Id,
            TaskNumber = request.TaskNumber!,
            Title = request.Title.Value!,
            Description = request.Description.Value,
            WbsCode = request.WbsCode.Value,
            SortOrder = request.SortOrder.Value ?? 0,
            PhaseId = request.PhaseId.Value,
            MilestoneId = request.MilestoneId.Value,
            ParentTaskId = request.ParentTaskId.Value,
            Status = request.Status.Value ?? PrjVocabulary.TaskBacklog,
            Priority = request.Priority.Value ?? "medium",
            PlannedStartDate = request.PlannedStartDate.Value!.Value,
            PlannedEndDate = request.PlannedEndDate.Value!.Value,
            EstimatedHours = request.EstimatedHours.Value ?? 0m,
            IsMilestoneDriver = request.IsMilestoneDriver ?? false,
        };
        task.AssignCompany(project.CompanyId);
        await tasks.AddAsync(task, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(task, cancellationToken).ConfigureAwait(false);
    }
}
