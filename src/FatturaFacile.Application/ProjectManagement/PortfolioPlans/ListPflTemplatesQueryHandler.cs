// <copyright file="ListPflTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="ListPflTemplatesQuery"/>.</summary>
/// <param name="projects">The portfolio projects.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPflTemplatesQueryHandler(
    IRepository<PflProject> projects,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListPflTemplatesQuery, GridResult<PflProjectDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PflProjectDto>> Handle(ListPflTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PflProjectDto>> HandleCoreAsync(ListPflTemplatesQuery request, CancellationToken cancellationToken)
    {
        var ordered = projects.Query().Where(p => p.IsTemplate).OrderBy(p => p.Name).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PflListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PflProjectDto>);
    }
}
