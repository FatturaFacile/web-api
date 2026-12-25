// <copyright file="RunReportDefinitionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Analytics;

/// <summary>Runs a saved report for the caller.</summary>
/// <param name="access">Who may see what.</param>
/// <param name="reports">The report builder.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class RunReportDefinitionQueryHandler(ReportDefinitionAccess access, KpiReportService reports, ITenantCalendar calendar)
    : IRequestHandler<RunReportDefinitionQuery, KpiReportDto>
{
    /// <inheritdoc/>
    public Task<KpiReportDto> Handle(RunReportDefinitionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<KpiReportDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var definition = await access.VisibleAsync(id, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var period = ReportPresets.Period(definition, today);
        return await reports.LiveAsync(ReportKpis.Read(definition.KpisJson), period, cancellationToken).ConfigureAwait(false);
    }
}
