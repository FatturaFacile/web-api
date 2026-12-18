// <copyright file="GetProjectProfitabilityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Reports;

/// <summary>Handles <see cref="GetProjectProfitabilityQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="reader">The reader.</param>
public sealed class GetProjectProfitabilityQueryHandler(ProjectBook projects, ProfitabilityReader reader) : IRequestHandler<GetProjectProfitabilityQuery, ProjectProfitabilityDto>
{
    /// <inheritdoc/>
    public Task<ProjectProfitabilityDto> Handle(GetProjectProfitabilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProjectProfitabilityDto> HandleCoreAsync(GetProjectProfitabilityQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        return await reader.ReportAsync(project, cancellationToken).ConfigureAwait(false);
    }
}
