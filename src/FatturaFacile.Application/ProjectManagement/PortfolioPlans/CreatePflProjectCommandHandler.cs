// <copyright file="CreatePflProjectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="CreatePflProjectCommand"/>.</summary>
/// <param name="projects">The portfolio projects.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreatePflProjectCommandHandler(
    IRepository<PflProject> projects,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreatePflProjectCommand, PflProjectDto>
{
    /// <inheritdoc/>
    public Task<PflProjectDto> Handle(CreatePflProjectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PflProjectDto> HandleCoreAsync(CreatePflProjectCommand request, CancellationToken cancellationToken)
    {
        var project = new PflProject();
        PflProjectBook.Apply(project, request);
        PflProjectBook.EnsureDates(project);
        await projects.AddAsync(project, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PflProjectDto>(project);
    }
}
