// <copyright file="CreateProjectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Handles <see cref="CreateProjectCommand"/>.</summary>
/// <param name="factory">The project factory.</param>
/// <param name="book">The project book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateProjectCommandHandler(ProjectFactory factory, ProjectBook book, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProjectCommand, ProjectDto>
{
    /// <inheritdoc/>
    public Task<ProjectDto> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProjectDto> HandleCoreAsync(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await factory.AddAsync(request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(project, cancellationToken).ConfigureAwait(false);
    }
}
