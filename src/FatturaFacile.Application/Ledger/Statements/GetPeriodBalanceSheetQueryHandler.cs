// <copyright file="GetPeriodBalanceSheetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using MediatR;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Handles <see cref="GetPeriodBalanceSheetQuery"/>: the balance sheet at the last day of the period, built by the ledger report.
/// </summary>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="service">The balance sheet service.</param>
public sealed class GetPeriodBalanceSheetQueryHandler(StatementCalendar calendar, BalanceSheetReportService service)
    : IRequestHandler<GetPeriodBalanceSheetQuery, BalanceSheetReportDto>
{
    /// <inheritdoc/>
    public Task<BalanceSheetReportDto> Handle(GetPeriodBalanceSheetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BalanceSheetReportDto> HandleCoreAsync(GetPeriodBalanceSheetQuery query, CancellationToken cancellationToken)
    {
        var period = await calendar.PeriodAsync(query.FiscalPeriodId!.Value, cancellationToken).ConfigureAwait(false);
        return await service.BuildAsync(period.EndDate, compareAsOf: null, query.PresentationCurrency, ledger: null, cancellationToken).ConfigureAwait(false);
    }
}
