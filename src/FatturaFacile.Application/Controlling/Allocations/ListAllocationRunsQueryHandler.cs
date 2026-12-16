// <copyright file="ListAllocationRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Handles <see cref="ListAllocationRunsQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAllocationRunsQueryHandler(IRepository<CostAllocationRun> runs, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListAllocationRunsQuery, GridResult<AllocationRunDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AllocationRunDto>> Handle(ListAllocationRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AllocationRunDto>> HandleCoreAsync(ListAllocationRunsQuery request, CancellationToken cancellationToken)
    {
        var selection = runs.Query().OrderByDescending(r => r.FiscalYear).ThenByDescending(r => r.FiscalMonth).ThenByDescending(r => r.CreatedAt);
        var result = await gridQuery.ExecuteAsync(selection, AllocationListing.Runs, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<AllocationRunDto>);
    }
}
