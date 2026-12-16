// <copyright file="ListMarketRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>Handles <see cref="ListMarketRatesQuery"/>.</summary>
/// <param name="rates">The market rates.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMarketRatesQueryHandler(IRepository<FxMarketRate> rates, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListMarketRatesQuery, GridResult<MarketRateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<MarketRateDto>> Handle(ListMarketRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<FxMarketRate> Filter(IQueryable<FxMarketRate> query, MarketRateFilters filters)
    {
        if (!string.IsNullOrWhiteSpace(filters.BaseCurrency))
        {
            var baseCurrency = filters.BaseCurrency.Trim().ToUpperInvariant();
            query = query.Where(r => r.BaseCurrency == baseCurrency);
        }

        if (!string.IsNullOrWhiteSpace(filters.QuoteCurrency))
        {
            var quoteCurrency = filters.QuoteCurrency.Trim().ToUpperInvariant();
            query = query.Where(r => r.QuoteCurrency == quoteCurrency);
        }

        if (!string.IsNullOrWhiteSpace(filters.Source))
        {
            var source = filters.Source.Trim().ToLowerInvariant();
            query = query.Where(r => r.Source == source);
        }

        if (DateOnly.TryParse(filters.Date, CultureInfo.InvariantCulture, out var date))
        {
            query = query.Where(r => r.RateDate <= date);
        }

        return int.TryParse(filters.TenorDays, NumberStyles.Integer, CultureInfo.InvariantCulture, out var tenor) ? query.Where(r => r.TenorDays == tenor) : query;
    }

    private async Task<GridResult<MarketRateDto>> HandleCoreAsync(ListMarketRatesQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(rates.Query(), request.Filters)
            .OrderByDescending(r => r.RateDate)
            .ThenBy(r => r.BaseCurrency)
            .ThenBy(r => r.QuoteCurrency)
            .ThenBy(r => r.TenorDays);
        var result = await gridQuery.ExecuteAsync(source, MarketRateGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<MarketRateDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<MarketRateDto>([.. page.Items.Select(mapper.Map<MarketRateDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
