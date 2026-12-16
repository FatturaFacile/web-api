// <copyright file="ListCashPoolsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Handles <see cref="ListCashPoolsQuery"/>.</summary>
/// <param name="pools">The pools.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCashPoolsQueryHandler(IRepository<FxCashPool> pools, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListCashPoolsQuery, GridResult<CashPoolDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CashPoolDto>> Handle(ListCashPoolsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<FxCashPool> Filter(IQueryable<FxCashPool> query, CashPoolFilters filters)
    {
        if (!string.IsNullOrWhiteSpace(filters.Status))
        {
            var status = filters.Status.Trim();
            query = query.Where(p => p.Status == status);
        }

        if (string.IsNullOrWhiteSpace(filters.PoolingType))
        {
            return query;
        }

        var type = filters.PoolingType.Trim();
        return query.Where(p => p.PoolingType == type);
    }

    private async Task<GridResult<CashPoolDto>> HandleCoreAsync(ListCashPoolsQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(pools.Query(), request.Filters).OrderBy(p => p.PoolName);
        var result = await gridQuery.ExecuteAsync(source, CashPoolGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<CashPoolDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<CashPoolDto>([.. page.Items.Select(mapper.Map<CashPoolDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
