// <copyright file="ListWorkCentersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Lists the work centers.</summary>
/// <param name="centers">The centers.</param>
/// <param name="gridQuery">The gridQuery.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWorkCentersQueryHandler(IRepository<ManufacturingWorkCenter> centers, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListWorkCentersQuery, GridResult<WorkCenterDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<WorkCenterDto>> Handle(ListWorkCentersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WorkCenterDto>> HandleCoreAsync(ListWorkCentersQuery request, CancellationToken cancellationToken)
    {
        var selection = centers.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            selection = selection.Where(c => c.Status == request.Status);
        }

        var result = await gridQuery.ExecuteAsync(selection.OrderBy(c => c.WorkCenterCode), WorkCenterListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<WorkCenterDto>);
    }
}
