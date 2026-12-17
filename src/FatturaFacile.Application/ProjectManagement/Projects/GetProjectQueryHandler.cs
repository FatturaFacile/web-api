// <copyright file="GetProjectQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Handles <see cref="GetProjectQuery"/>.</summary>
/// <param name="book">The book.</param>
public sealed class GetProjectQueryHandler(ProjectBook book) : IRequestHandler<GetProjectQuery, ProjectDto>
{
    /// <inheritdoc/>
    public Task<ProjectDto> Handle(GetProjectQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProjectDto> HandleCoreAsync(GetProjectQuery request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(project, cancellationToken).ConfigureAwait(false);
    }
}
