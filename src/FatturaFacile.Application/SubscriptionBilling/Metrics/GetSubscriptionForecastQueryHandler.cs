// <copyright file="GetSubscriptionForecastQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Metrics;

/// <summary>
/// Handles <see cref="GetSubscriptionForecastQuery"/> (Laravel "MetricsController::forecast"); the forecast events for Treasury are not published.
/// </summary>
/// <param name="forecaster">The forecast.</param>
public sealed class GetSubscriptionForecastQueryHandler(SubscriptionForecaster forecaster) : IRequestHandler<GetSubscriptionForecastQuery, SubscriptionForecastDto>
{
    private const int DefaultMonths = 12;

    /// <inheritdoc/>
    public Task<SubscriptionForecastDto> Handle(GetSubscriptionForecastQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return forecaster.ForecastAsync(request.Months ?? DefaultMonths, cancellationToken);
    }
}
