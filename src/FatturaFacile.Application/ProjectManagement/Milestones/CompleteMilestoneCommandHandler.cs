// <copyright file="CompleteMilestoneCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>Handles <see cref="CompleteMilestoneCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The project book.</param>
/// <param name="book">The milestone book.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CompleteMilestoneCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    MilestoneBook book,
    PrjJournal journal,
    TimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CompleteMilestoneCommand, ProjectMilestoneDto>
{
    /// <inheritdoc/>
    public Task<ProjectMilestoneDto> Handle(CompleteMilestoneCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProjectMilestoneDto> HandleCoreAsync(CompleteMilestoneCommand request, CancellationToken cancellationToken)
    {
        var milestone = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var project = await projects.RequireAsync(milestone.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        TaskBook.EnsureOpen(project);
        if (milestone.IsCompleted)
        {
            throw PrjErrors.MilestoneAlreadyCompleted();
        }

        milestone.IsCompleted = true;
        milestone.CompletedAt = clock.GetUtcNow().UtcDateTime;
        await journal.RecordAsync(
            project,
            "milestone_completed",
            $"Milestone {milestone.Name} completed",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["is_completed"] = false },
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["is_completed"] = true, ["milestone_id"] = milestone.Id },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProjectMilestoneDto>(milestone);
    }
}
