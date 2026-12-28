// <copyright file="KpiReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Analytics;

/// <summary>Answers a KPI report.</summary>
/// <param name="reports">The report builder.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class KpiReportQueryHandler(KpiReportService reports, ITenantCalendar calendar) : IRequestHandler<KpiReportQuery, KpiReportDto>
{
    /// <inheritdoc/>
    public Task<KpiReportDto> Handle(KpiReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<KpiReportDto> HandleCoreAsync(KpiReportQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var period = ReportPeriod.Resolve(request.From, request.To, request.Compare, today);
        return string.Equals(request.Source, AnalyticsVocabulary.SourceSnapshot, StringComparison.Ordinal)
            ? await reports.FromSnapshotsAsync(request.Kpis, period, cancellationToken).ConfigureAwait(false)
            : await reports.LiveAsync(request.Kpis, period, cancellationToken).ConfigureAwait(false);
    }
}
