// <copyright file="GetQmcKpiOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Handles <see cref="GetQmcKpiOverviewQuery"/>.</summary>
/// <param name="qms">The quality calculator.</param>
/// <param name="cmms">The maintenance calculator.</param>
/// <param name="alerts">The alert collector.</param>
/// <param name="calendar">The tenant calendar.</param>
public sealed class GetQmcKpiOverviewQueryHandler(QmsKpiCalculator qms, CmmsKpiCalculator cmms, QmcAlertCollector alerts, ITenantCalendar calendar)
    : IRequestHandler<GetQmcKpiOverviewQuery, QmcKpiOverviewDto>
{
    /// <inheritdoc/>
    public Task<QmcKpiOverviewDto> Handle(GetQmcKpiOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcKpiOverviewDto> HandleCoreAsync(GetQmcKpiOverviewQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var period = QmcKpiPeriod.Of(request.From, request.To, today);
        return new QmcKpiOverviewDto
        {
            Qms = await qms.CalculateAsync(period, today, cancellationToken).ConfigureAwait(false),
            Cmms = await cmms.CalculateAsync(period, today, cancellationToken).ConfigureAwait(false),
            Alerts = await alerts.CollectAsync(today, cancellationToken).ConfigureAwait(false),
        };
    }
}
