// <copyright file="DeletePflProjectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="DeletePflProjectCommand"/>.</summary>
/// <param name="book">The project reader.</param>
/// <param name="projects">The portfolio projects.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePflProjectCommandHandler(
    PflProjectBook book,
    IRepository<PflProject> projects,
    IUnitOfWork unitOfWork) : IRequestHandler<DeletePflProjectCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePflProjectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePflProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        projects.Remove(project);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
