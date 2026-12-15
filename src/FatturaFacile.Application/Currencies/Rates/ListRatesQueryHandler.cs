// <copyright file="ListRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using MediatR;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>Lists the rates that were not superseded.</summary>
/// <param name="rates">The rates.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListRatesQueryHandler(IRepository<ExchangeRate> rates, IGridQuery gridQuery) : IRequestHandler<ListRatesQuery, GridResult<ExchangeRateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ExchangeRateDto>> Handle(ListRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private IQueryable<ExchangeRate> Filtered(ListRatesQuery request)
    {
        var source = rates.Query().Where(r => r.SupersededBy == null);
        if (request.Base is { } from)
        {
            var code = from.ToUpperInvariant();
            source = source.Where(r => r.Source == code);
        }

        if (request.Quote is { } to)
        {
            var code = to.ToUpperInvariant();
            source = source.Where(r => r.Target == code);
        }

        if (request.RateType is { } type)
        {
            source = source.Where(r => r.RateType == type);
        }

        if (IsoDate.TryParse(request.From, out var first))
        {
            source = source.Where(r => r.EffectiveDate >= first);
        }

        if (IsoDate.TryParse(request.To, out var last))
        {
            source = source.Where(r => r.EffectiveDate <= last);
        }

        return source.OrderByDescending(r => r.EffectiveDate).ThenBy(r => r.Source).ThenBy(r => r.Target).ThenByDescending(r => r.Version);
    }

    private async Task<GridResult<ExchangeRateDto>> HandleCoreAsync(ListRatesQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(Filtered(request), ExchangeRateGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ExchangeRateDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(RateFormat.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<ExchangeRateDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
