// <copyright file="ListCrmForecastsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Handles <see cref="ListCrmForecastsQuery"/>.</summary>
/// <param name="forecasts">The forecasts.</param>
/// <param name="grid">The grid.</param>
public sealed class ListCrmForecastsQueryHandler(IRepository<CrmSalesForecast> forecasts, IGridQuery grid)
    : IRequestHandler<ListCrmForecastsQuery, GridResult<CrmForecastDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CrmForecastDto>> Handle(ListCrmForecastsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CrmForecastDto>> HandleCoreAsync(ListCrmForecastsQuery request, CancellationToken cancellationToken)
    {
        var period = request.Period;
        var query = forecasts.Query().Where(f => period == null || f.Period == period).OrderByDescending(f => f.Period).ThenBy(f => f.Id);
        var columns = new GridColumnMap<CrmSalesForecast>()
            .Add("period", f => f.Period)
            .Add("status", f => f.Status)
            .Add("user_id", f => f.UserId);
        var page = await grid.ExecuteAsync(query, columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(CrmForecastDto.From);
    }
}
