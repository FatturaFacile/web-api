// <copyright file="GetSubscriptionMetricsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SubscriptionBilling.Common;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Metrics;

/// <summary>
/// Handles <see cref="GetSubscriptionMetricsQuery"/> (Laravel "MetricsController::metrics").
/// </summary>
/// <param name="metrics">The metrics.</param>
/// <param name="calendar">The calendar of the active company.</param>
public sealed class GetSubscriptionMetricsQueryHandler(SubscriptionMetrics metrics, ITenantCalendar calendar)
    : IRequestHandler<GetSubscriptionMetricsQuery, SubscriptionMetricsDto>
{
    private const int DefaultWindowDays = 30;

    /// <inheritdoc/>
    public Task<SubscriptionMetricsDto> Handle(GetSubscriptionMetricsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubscriptionMetricsDto> HandleCoreAsync(GetSubscriptionMetricsQuery request, CancellationToken cancellationToken)
    {
        var asOf = request.AsOf ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await metrics.ComputeAsync(asOf, request.WindowDays ?? DefaultWindowDays, cancellationToken).ConfigureAwait(false);
    }
}
