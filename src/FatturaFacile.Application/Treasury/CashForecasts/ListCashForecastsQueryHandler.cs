// <copyright file="ListCashForecastsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// Handles <see cref="ListCashForecastsQuery"/>.
/// </summary>
/// <param name="forecasts">The forecasts.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListCashForecastsQueryHandler(IRepository<CashForecast> forecasts, IGridQuery gridQuery)
    : IRequestHandler<ListCashForecastsQuery, GridResult<CashForecastDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CashForecastDto>> Handle(ListCashForecastsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CashForecastDto>> HandleCoreAsync(ListCashForecastsQuery request, CancellationToken cancellationToken)
    {
        var source = forecasts.Query().OrderByDescending(f => f.CalculationDate).ThenByDescending(f => f.Id);
        var result = await gridQuery.ExecuteAsync(source, CashForecastGridColumns.Forecasts, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<CashForecastDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(CashForecastPresenter.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<CashForecastDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
