// <copyright file="UpdatePflProjectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="UpdatePflProjectCommand"/>.</summary>
/// <param name="book">The project reader.</param>
/// <param name="projects">The portfolio projects.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdatePflProjectCommandHandler(
    PflProjectBook book,
    IRepository<PflProject> projects,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UpdatePflProjectCommand, PflProjectDto>
{
    /// <inheritdoc/>
    public Task<PflProjectDto> Handle(UpdatePflProjectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Amount(Optional<decimal?> sent, decimal current) =>
        sent.Value is { } value ? Math.Round(value, 2, MidpointRounding.AwayFromZero) : current;

    private async Task<PflProjectDto> HandleCoreAsync(UpdatePflProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PflProjectBook.Apply(project, request);
        PflProjectBook.EnsureDates(project);
        project.PlannedHours = Amount(request.PlannedHours, project.PlannedHours);
        project.ActualHours = Amount(request.ActualHours, project.ActualHours);
        project.PlannedCost = Amount(request.PlannedCost, project.PlannedCost);
        project.ActualCost = Amount(request.ActualCost, project.ActualCost);
        project.PlannedRevenue = Amount(request.PlannedRevenue, project.PlannedRevenue);
        project.PercentComplete = Amount(request.PercentComplete, project.PercentComplete);
        projects.Update(project);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PflProjectDto>(project);
    }
}
