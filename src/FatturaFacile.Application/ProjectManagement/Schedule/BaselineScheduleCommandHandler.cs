// <copyright file="BaselineScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>Handles <see cref="BaselineScheduleCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The project book.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BaselineScheduleCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    IRepository<PrjTask> tasks,
    PrjJournal journal,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<BaselineScheduleCommand, ProjectDto>
{
    /// <inheritdoc/>
    public Task<ProjectDto> Handle(BaselineScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProjectDto> HandleCoreAsync(BaselineScheduleCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        TaskBook.EnsureOpen(project);
        foreach (var task in await tasks.ListAsync(t => t.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
        {
            task.BaselineStartDate = task.PlannedStartDate;
            task.BaselineEndDate = task.PlannedEndDate;
            tasks.Update(task);
        }

        project.BaselineStartDate = project.PlannedStartDate;
        project.BaselineEndDate = project.PlannedEndDate;
        project.BaselinedAt = clock.GetUtcNow().UtcDateTime;
        var after = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["baseline_start_date"] = project.BaselineStartDate,
            ["baseline_end_date"] = project.BaselineEndDate,
        };
        await journal.RecordAsync(project, "schedule_baselined", "Schedule baseline frozen", before: null, after, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await projects.DescribeAsync(project, cancellationToken).ConfigureAwait(false);
    }
}
