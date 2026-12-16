// <copyright file="ListCostCentersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Handles <see cref="ListCostCentersQuery"/>.</summary>
/// <param name="centers">The cost centers.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCostCentersQueryHandler(IRepository<ControllingCostCenter> centers, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListCostCentersQuery, GridResult<CostCenterDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CostCenterDto>> Handle(ListCostCentersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CostCenterDto>> HandleCoreAsync(ListCostCentersQuery request, CancellationToken cancellationToken)
    {
        var selection = centers.Query().OrderBy(c => c.Code);
        var result = await gridQuery.ExecuteAsync(selection, CostCenterListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<CostCenterDto>);
    }
}
