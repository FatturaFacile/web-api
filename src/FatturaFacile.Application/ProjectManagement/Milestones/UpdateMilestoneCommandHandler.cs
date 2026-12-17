// <copyright file="UpdateMilestoneCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>Handles <see cref="UpdateMilestoneCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The project book.</param>
/// <param name="book">The milestone book.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateMilestoneCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    MilestoneBook book,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UpdateMilestoneCommand, ProjectMilestoneDto>
{
    /// <inheritdoc/>
    public Task<ProjectMilestoneDto> Handle(UpdateMilestoneCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProjectMilestoneDto> HandleCoreAsync(UpdateMilestoneCommand request, CancellationToken cancellationToken)
    {
        var milestone = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var project = await projects.RequireAsync(milestone.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        TaskBook.EnsureOpen(project);
        await book.CheckPhaseAsync(project.Id, request.PhaseId.Value, cancellationToken).ConfigureAwait(false);
        if (milestone.IsBilled)
        {
            throw PrjErrors.MilestoneBilled();
        }

        MilestoneBook.Apply(milestone, request);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProjectMilestoneDto>(milestone);
    }
}
