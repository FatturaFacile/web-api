// <copyright file="ListPositionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Handles <see cref="ListPositionsQuery"/>.</summary>
/// <param name="positions">The positions.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPositionsQueryHandler(IRepository<Position> positions, IGridQuery gridQuery, IMapper mapper) : IRequestHandler<ListPositionsQuery, GridResult<PositionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PositionDto>> Handle(ListPositionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PositionDto>> HandleCoreAsync(ListPositionsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(positions.Query().OrderBy(x => x.Code), OrganizationListing.Positions, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PositionDto>);
    }
}
