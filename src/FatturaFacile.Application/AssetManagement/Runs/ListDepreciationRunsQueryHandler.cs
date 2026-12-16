// <copyright file="ListDepreciationRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>Handles <see cref="ListDepreciationRunsQuery"/>.</summary>
/// <param name="runs">The depreciation runs.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListDepreciationRunsQueryHandler(IRepository<DepreciationRun> runs, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListDepreciationRunsQuery, GridResult<DepreciationRunDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DepreciationRunDto>> Handle(ListDepreciationRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DepreciationRunDto>> HandleCoreAsync(ListDepreciationRunsQuery request, CancellationToken cancellationToken)
    {
        var source = runs.Query();
        if (!string.IsNullOrWhiteSpace(request.LedgerType))
        {
            var ledger = AssetLedgers.Normalize(request.LedgerType);
            source = source.Where(r => r.LedgerType == ledger);
        }

        var result = await gridQuery.ExecuteAsync(source.OrderByDescending(r => r.ExecutedAt), DepreciationRunColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<DepreciationRunDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<DepreciationRunDto>([.. page.Items.Select(mapper.Map<DepreciationRunDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
