// <copyright file="ListBaselinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>Handles <see cref="ListBaselinesQuery"/>.</summary>
/// <param name="projects">The project book.</param>
/// <param name="baselines">The baselines.</param>
public sealed class ListBaselinesQueryHandler(
    ProjectBook projects,
    IRepository<PrjWbsBaseline> baselines) : IRequestHandler<ListBaselinesQuery, IReadOnlyList<WbsBaselineDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WbsBaselineDto>> Handle(ListBaselinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<WbsBaselineDto>> HandleCoreAsync(ListBaselinesQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var found = await baselines.ListAsync(b => b.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(b => b.BaselineNumber).Select(BaselineSnapshots.Describe)];
    }
}
