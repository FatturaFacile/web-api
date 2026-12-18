// <copyright file="DeletePflDependencyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="DeletePflDependencyCommand"/>.</summary>
/// <param name="book">The project lookup.</param>
/// <param name="schedule">The plan of the project.</param>
/// <param name="dependencies">The links between nodes.</param>
public sealed class DeletePflDependencyCommandHandler(
    PflProjectBook book,
    PflSchedule schedule,
    IRepository<PflDependency> dependencies) : IRequestHandler<DeletePflDependencyCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePflDependencyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePflDependencyCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var link = await schedule.RequireDependencyAsync(project.Id, request.DependencyId, cancellationToken).ConfigureAwait(false);
        dependencies.Remove(link);
        _ = await schedule.RefreshAsync(project, rollup: false, criticalPath: true, cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
