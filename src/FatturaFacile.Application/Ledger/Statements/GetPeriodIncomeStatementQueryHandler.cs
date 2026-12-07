// <copyright file="GetPeriodIncomeStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using MediatR;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Handles <see cref="GetPeriodIncomeStatementQuery"/>: the income statement of the days of the period, built by the ledger report.
/// </summary>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="service">The income statement service.</param>
public sealed class GetPeriodIncomeStatementQueryHandler(StatementCalendar calendar, IncomeStatementReportService service)
    : IRequestHandler<GetPeriodIncomeStatementQuery, IncomeStatementReportDto>
{
    /// <inheritdoc/>
    public Task<IncomeStatementReportDto> Handle(GetPeriodIncomeStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IncomeStatementReportDto> HandleCoreAsync(GetPeriodIncomeStatementQuery query, CancellationToken cancellationToken)
    {
        var period = await calendar.PeriodAsync(query.FiscalPeriodId!.Value, cancellationToken).ConfigureAwait(false);
        var range = new GetIncomeStatementReportQuery { From = period.StartDate, To = period.EndDate, PresentationCurrency = query.PresentationCurrency };
        return await service.BuildAsync(range, cancellationToken).ConfigureAwait(false);
    }
}
