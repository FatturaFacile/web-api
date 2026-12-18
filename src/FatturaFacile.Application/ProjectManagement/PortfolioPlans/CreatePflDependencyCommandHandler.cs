// <copyright file="CreatePflDependencyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="CreatePflDependencyCommand"/>.</summary>
/// <param name="book">The project lookup.</param>
/// <param name="schedule">The plan of the project.</param>
/// <param name="dependencies">The links between nodes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreatePflDependencyCommandHandler(
    PflProjectBook book,
    PflSchedule schedule,
    IRepository<PflDependency> dependencies,
    IMapper mapper) : IRequestHandler<CreatePflDependencyCommand, PflDependencyDto>
{
    /// <inheritdoc/>
    public Task<PflDependencyDto> Handle(CreatePflDependencyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PflDependencyDto> HandleCoreAsync(CreatePflDependencyCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var link = new PflDependency
        {
            ProjectId = project.Id,
            PredecessorNodeId = request.PredecessorNodeId.Value!.Value,
            SuccessorNodeId = request.SuccessorNodeId.Value!.Value,
            DependencyType = request.DependencyType.Value ?? PflVocabulary.FinishToStart,
            LagDays = request.LagDays.Value ?? 0,
        };
        link.AssignCompany(project.CompanyId);
        await dependencies.AddAsync(link, cancellationToken).ConfigureAwait(false);
        _ = await schedule.RefreshAsync(project, rollup: false, criticalPath: true, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PflDependencyDto>(link);
    }
}
