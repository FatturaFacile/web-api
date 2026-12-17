// <copyright file="CreateMilestoneCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>Handles <see cref="CreateMilestoneCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The project book.</param>
/// <param name="book">The milestone book.</param>
/// <param name="milestones">The milestones.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateMilestoneCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    MilestoneBook book,
    IRepository<PrjMilestone> milestones,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateMilestoneCommand, ProjectMilestoneDto>
{
    /// <inheritdoc/>
    public Task<ProjectMilestoneDto> Handle(CreateMilestoneCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProjectMilestoneDto> HandleCoreAsync(CreateMilestoneCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        TaskBook.EnsureOpen(project);
        await book.CheckPhaseAsync(project.Id, request.PhaseId.Value, cancellationToken).ConfigureAwait(false);
        var milestone = new PrjMilestone { ProjectId = project.Id };
        MilestoneBook.Apply(milestone, request);
        milestone.AssignCompany(project.CompanyId);
        await milestones.AddAsync(milestone, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProjectMilestoneDto>(milestone);
    }
}
