// <copyright file="GetBaselineVarianceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>Handles <see cref="GetBaselineVarianceQuery"/>.</summary>
/// <param name="projects">The project book.</param>
/// <param name="baselines">The baselines.</param>
/// <param name="nodes">The nodes.</param>
public sealed class GetBaselineVarianceQueryHandler(
    ProjectBook projects,
    IRepository<PrjWbsBaseline> baselines,
    IRepository<PrjWbsNode> nodes) : IRequestHandler<GetBaselineVarianceQuery, BaselineVarianceDto>
{
    /// <inheritdoc/>
    public Task<BaselineVarianceDto> Handle(GetBaselineVarianceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BaselineVarianceDto> HandleCoreAsync(GetBaselineVarianceQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var baseline = await baselines.GetByIdAsync(request.BaselineId, cancellationToken).ConfigureAwait(false);
        if (baseline is null || baseline.ProjectId != project.Id)
        {
            throw PrjErrors.BaselineNotFound();
        }

        var found = await nodes.ListAsync(n => n.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        return BaselineVariance.Compare(baseline, found);
    }
}
