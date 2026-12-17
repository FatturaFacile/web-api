// <copyright file="GetCriticalPathQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>Handles <see cref="GetCriticalPathQuery"/>.</summary>
/// <param name="projects">The project book.</param>
/// <param name="network">The task network.</param>
public sealed class GetCriticalPathQueryHandler(
    ProjectBook projects,
    TaskNetwork network) : IRequestHandler<GetCriticalPathQuery, CriticalPathDto>
{
    /// <inheritdoc/>
    public Task<CriticalPathDto> Handle(GetCriticalPathQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CriticalPathDto> HandleCoreAsync(GetCriticalPathQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var (tasks, links) = await network.LoadAsync(project.Id, cancellationToken).ConfigureAwait(false);
        return TaskNetwork.Compute(project, tasks, links);
    }
}
