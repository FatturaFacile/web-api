// <copyright file="GetProjectForecastQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Reports;

/// <summary>Handles <see cref="GetProjectForecastQuery"/>: a read that computes the figures and writes nothing.</summary>
/// <param name="projects">The projects.</param>
/// <param name="reader">The reader.</param>
public sealed class GetProjectForecastQueryHandler(ProjectBook projects, ProfitabilityReader reader) : IRequestHandler<GetProjectForecastQuery, ProjectForecastDto>
{
    /// <inheritdoc/>
    public Task<ProjectForecastDto> Handle(GetProjectForecastQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProjectForecastDto> HandleCoreAsync(GetProjectForecastQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        return await reader.ForecastAsync(project, cancellationToken).ConfigureAwait(false);
    }
}
