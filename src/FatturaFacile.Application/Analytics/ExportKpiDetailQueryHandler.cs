// <copyright file="ExportKpiDetailQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Analytics;

/// <summary>Writes the table behind one indicator, capped.</summary>
/// <param name="catalog">The indicators.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class ExportKpiDetailQueryHandler(KpiCatalog catalog, ITenantCalendar calendar) : IRequestHandler<ExportKpiDetailQuery, AnalyticsExport>
{
    /// <summary>The most rows of a detail export.</summary>
    public const int MaxRows = 5000;

    /// <inheritdoc/>
    public Task<AnalyticsExport> Handle(ExportKpiDetailQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AnalyticsExport> HandleCoreAsync(ExportKpiDetailQuery request, CancellationToken cancellationToken)
    {
        var calculator = catalog.Get(request.Kpi);
        if (!await catalog.CanReadAsync(calculator, cancellationToken).ConfigureAwait(false))
        {
            throw AnalyticsErrors.IndicatorForbidden();
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var period = ReportPeriod.Resolve(request.From, request.To, compare: null, today);
        var table = await calculator.TableAsync(period, MaxRows, cancellationToken).ConfigureAwait(false);
        var content = table.Rows.Count == 0 ? AnalyticsCsv.Write(["no_data"], []) : AnalyticsCsv.Write(table.Columns, table.Rows);
        return new AnalyticsExport(calculator.Key + "-detail.csv", content, table.Rows.Count >= MaxRows);
    }
}
