// <copyright file="ListResourcesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>Handles <see cref="ListResourcesQuery"/>.</summary>
/// <param name="resources">The resources.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListResourcesQueryHandler(
    IRepository<PrjResource> resources,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListResourcesQuery, GridResult<PersonResourceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PersonResourceDto>> Handle(ListResourcesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PersonResourceDto>> HandleCoreAsync(ListResourcesQuery request, CancellationToken cancellationToken)
    {
        var ordered = resources.Query().OrderBy(x => x.Name).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ResourceListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PersonResourceDto>);
    }
}
