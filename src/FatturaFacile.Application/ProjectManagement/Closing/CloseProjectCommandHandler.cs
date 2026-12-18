// <copyright file="CloseProjectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>Handles <see cref="CloseProjectCommand"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="closing">The closing of projects.</param>
public sealed class CloseProjectCommandHandler(ProjectBook projects, PrjAccess access, ProjectClosing closing) : IRequestHandler<CloseProjectCommand, ProjectDto>
{
    /// <inheritdoc/>
    public Task<ProjectDto> Handle(CloseProjectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProjectDto> HandleCoreAsync(CloseProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        await closing.CloseAsync(project, request.Reason.Value, cancellationToken).ConfigureAwait(false);
        return await projects.DescribeAsync(project, cancellationToken).ConfigureAwait(false);
    }
}
