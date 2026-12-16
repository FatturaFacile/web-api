// <copyright file="ListRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Handles <see cref="ListRunsQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRunsQueryHandler(IRepository<ApportionmentRun> runs, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRunsQuery, GridResult<RunDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RunDto>> Handle(ListRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RunDto>> HandleCoreAsync(ListRunsQuery request, CancellationToken cancellationToken)
    {
        var selection = request.Filter.Apply(runs.Query())
            .OrderByDescending(r => r.PeriodKey)
            .ThenByDescending(r => r.CreatedAt);
        var result = await gridQuery.ExecuteAsync(selection, RunListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RunDto>);
    }
}
