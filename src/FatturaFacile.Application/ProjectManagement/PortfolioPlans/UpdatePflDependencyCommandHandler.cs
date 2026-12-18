// <copyright file="UpdatePflDependencyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="UpdatePflDependencyCommand"/>.</summary>
/// <param name="book">The project lookup.</param>
/// <param name="schedule">The plan of the project.</param>
/// <param name="dependencies">The links between nodes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdatePflDependencyCommandHandler(
    PflProjectBook book,
    PflSchedule schedule,
    IRepository<PflDependency> dependencies,
    IMapper mapper) : IRequestHandler<UpdatePflDependencyCommand, PflDependencyDto>
{
    /// <inheritdoc/>
    public Task<PflDependencyDto> Handle(UpdatePflDependencyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PflDependencyDto> HandleCoreAsync(UpdatePflDependencyCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var link = await schedule.RequireDependencyAsync(project.Id, request.DependencyId, cancellationToken).ConfigureAwait(false);
        link.DependencyType = request.DependencyType.Value ?? link.DependencyType;
        link.LagDays = request.LagDays.Value ?? link.LagDays;
        dependencies.Update(link);
        _ = await schedule.RefreshAsync(project, rollup: false, criticalPath: true, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PflDependencyDto>(link);
    }
}
