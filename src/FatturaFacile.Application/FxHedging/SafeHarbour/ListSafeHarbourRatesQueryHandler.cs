// <copyright file="ListSafeHarbourRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.SafeHarbour;

/// <summary>Handles <see cref="ListSafeHarbourRatesQuery"/>.</summary>
/// <param name="rates">The safe harbour rates.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSafeHarbourRatesQueryHandler(IRepository<FxSafeHarbourRate> rates, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListSafeHarbourRatesQuery, GridResult<SafeHarbourRateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SafeHarbourRateDto>> Handle(ListSafeHarbourRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<FxSafeHarbourRate> Filter(IQueryable<FxSafeHarbourRate> query, SafeHarbourRateFilters filters)
    {
        if (int.TryParse(filters.FiscalYear, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year) && year != 0)
        {
            query = query.Where(r => r.FiscalYear == year);
        }

        if (string.IsNullOrWhiteSpace(filters.Currency))
        {
            return query;
        }

        var currency = filters.Currency.Trim().ToUpperInvariant();
        return query.Where(r => r.Currency == currency);
    }

    private async Task<GridResult<SafeHarbourRateDto>> HandleCoreAsync(ListSafeHarbourRatesQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(rates.Query(), request.Filters)
            .OrderByDescending(r => r.FiscalYear)
            .ThenBy(r => r.Currency)
            .ThenBy(r => r.Direction)
            .ThenBy(r => r.Category);
        var result = await gridQuery.ExecuteAsync(source, SafeHarbourRateGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<SafeHarbourRateDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<SafeHarbourRateDto>([.. page.Items.Select(mapper.Map<SafeHarbourRateDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
