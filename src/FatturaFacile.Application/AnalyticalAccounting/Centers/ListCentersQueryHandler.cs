// <copyright file="ListCentersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Handles <see cref="ListCentersQuery"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCentersQueryHandler(IRepository<AnalyticalCenter> centers, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListCentersQuery, GridResult<CenterDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CenterDto>> Handle(ListCentersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CenterDto>> HandleCoreAsync(ListCentersQuery request, CancellationToken cancellationToken)
    {
        var selection = request.Filter.Apply(centers.Query()).OrderBy(c => c.Code);
        var result = await gridQuery.ExecuteAsync(selection, CenterListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<CenterDto>);
    }
}
