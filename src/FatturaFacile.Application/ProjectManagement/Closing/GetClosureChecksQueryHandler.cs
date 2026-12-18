// <copyright file="GetClosureChecksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>Handles <see cref="GetClosureChecksQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="closing">The closing of projects.</param>
public sealed class GetClosureChecksQueryHandler(ProjectBook projects, ProjectClosing closing) : IRequestHandler<GetClosureChecksQuery, ClosureChecksDto>
{
    /// <inheritdoc/>
    public Task<ClosureChecksDto> Handle(GetClosureChecksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClosureChecksDto> HandleCoreAsync(GetClosureChecksQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        return await closing.ChecksAsync(project, cancellationToken).ConfigureAwait(false);
    }
}
