// <copyright file="ListSweepsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Handles <see cref="ListSweepsQuery"/> (Laravel "CashPoolController::sweeps").</summary>
/// <param name="reader">The pool reader.</param>
/// <param name="sweeps">The daily sweeps.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSweepsQueryHandler(CashPoolReader reader, IRepository<FxCashPoolSweep> sweeps, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListSweepsQuery, GridResult<SweepDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SweepDto>> Handle(ListSweepsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<SweepDto>> HandleCoreAsync(ListSweepsQuery request, CancellationToken cancellationToken)
    {
        var pool = await reader.FindAsync(request.PoolId, cancellationToken).ConfigureAwait(false);
        var poolId = pool.Id;
        var query = sweeps.Query().Where(s => s.PoolId == poolId);
        if (FxQueryValues.Day(request.Date) is { } day)
        {
            query = query.Where(s => s.SweepDate == day);
        }

        var source = query.OrderByDescending(s => s.SweepDate).ThenByDescending(s => s.Id);
        var result = await gridQuery.ExecuteAsync(source, SweepGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<SweepDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<SweepDto>([.. page.Items.Select(mapper.Map<SweepDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
