// <copyright file="ListHoldingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Handles <see cref="ListHoldingsQuery"/>.</summary>
/// <param name="holdings">The positions.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListHoldingsQueryHandler(IRepository<FxSecuritiesHolding> holdings, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListHoldingsQuery, GridResult<HoldingDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<HoldingDto>> Handle(ListHoldingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<FxSecuritiesHolding> Filter(IQueryable<FxSecuritiesHolding> query, HoldingFilters filters)
    {
        if (!string.IsNullOrWhiteSpace(filters.AssetClass))
        {
            var assetClass = filters.AssetClass.Trim();
            query = query.Where(h => h.AssetClass == assetClass);
        }

        if (!string.IsNullOrWhiteSpace(filters.Status))
        {
            var status = filters.Status.Trim();
            query = query.Where(h => h.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(filters.Currency))
        {
            var currency = filters.Currency.Trim().ToUpperInvariant();
            query = query.Where(h => h.Currency == currency);
        }

        if (string.IsNullOrWhiteSpace(filters.Search))
        {
            return query;
        }

        var term = filters.Search.Trim().ToUpperInvariant();
        return query.Where(h => h.SecurityName.ToUpperInvariant().Contains(term, StringComparison.Ordinal) || h.IsinCode.ToUpperInvariant().Contains(term, StringComparison.Ordinal));
    }

    private async Task<GridResult<HoldingDto>> HandleCoreAsync(ListHoldingsQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(holdings.Query(), request.Filters).OrderBy(h => h.AssetClass).ThenBy(h => h.SecurityName);
        var result = await gridQuery.ExecuteAsync(source, HoldingGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<HoldingDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<HoldingDto>([.. page.Items.Select(mapper.Map<HoldingDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
