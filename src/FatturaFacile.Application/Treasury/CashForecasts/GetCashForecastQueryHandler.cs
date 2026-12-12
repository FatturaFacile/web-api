// <copyright file="GetCashForecastQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// Handles <see cref="GetCashForecastQuery"/>.
/// </summary>
/// <param name="forecasts">The forecasts.</param>
/// <param name="lines">The lines.</param>
public sealed class GetCashForecastQueryHandler(IRepository<CashForecast> forecasts, IRepository<CashForecastLine> lines)
    : IRequestHandler<GetCashForecastQuery, CashForecastDetailDto>
{
    /// <inheritdoc/>
    public Task<CashForecastDetailDto> Handle(GetCashForecastQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CashForecastDetailDto> HandleCoreAsync(GetCashForecastQuery query, CancellationToken cancellationToken)
    {
        var forecast = await forecasts.GetByIdAsync(query.ForecastId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.CashForecastNotFound();
        var rows = await lines.ListAsync(l => l.CashForecastId == forecast.Id, cancellationToken).ConfigureAwait(false);
        var ordered = rows.OrderBy(l => l.ProjectedDate).ThenBy(l => l.FlowType, StringComparer.Ordinal).ThenBy(l => l.Id).ToList();
        return CashForecastPresenter.Present(forecast, ordered);
    }
}
