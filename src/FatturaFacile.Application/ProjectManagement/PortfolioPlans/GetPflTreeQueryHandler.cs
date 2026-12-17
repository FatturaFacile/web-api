// <copyright file="GetPflTreeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="GetPflTreeQuery"/>.</summary>
/// <param name="book">The project reader.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="dependencies">The links.</param>
/// <param name="baselines">The baselines.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPflTreeQueryHandler(
    PflProjectBook book,
    IRepository<PflWbsNode> nodes,
    IRepository<PflDependency> dependencies,
    IRepository<PflBaseline> baselines,
    IMapper mapper) : IRequestHandler<GetPflTreeQuery, PflTreeDto>
{
    /// <inheritdoc/>
    public Task<PflTreeDto> Handle(GetPflTreeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PflTreeDto> HandleCoreAsync(GetPflTreeQuery request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var found = await nodes.ListAsync(n => n.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var links = await dependencies.ListAsync(d => d.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var snapshots = await baselines.ListAsync(b => b.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        return new PflTreeDto
        {
            Project = mapper.Map<PflProjectDto>(project),
            Nodes = mapper.Map<List<PflWbsNodeDto>>(found.OrderBy(n => n.SortOrder).ThenBy(n => n.WbsCode, StringComparer.Ordinal).ToList()),
            Dependencies = mapper.Map<List<PflDependencyDto>>(links.OrderBy(d => d.Id).ToList()),
            Baselines = mapper.Map<List<PflBaselineDto>>(snapshots.OrderByDescending(b => b.BaselineNumber).ToList()),
        };
    }
}
