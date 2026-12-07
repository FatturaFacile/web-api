// <copyright file="GetPeriodTrialBalanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using MediatR;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Handles <see cref="GetPeriodTrialBalanceQuery"/>: the trial balance of the days of the period, built by the ledger report.
/// </summary>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="service">The trial balance service.</param>
public sealed class GetPeriodTrialBalanceQueryHandler(StatementCalendar calendar, TrialBalanceReportService service)
    : IRequestHandler<GetPeriodTrialBalanceQuery, TrialBalanceReportDto>
{
    /// <inheritdoc/>
    public Task<TrialBalanceReportDto> Handle(GetPeriodTrialBalanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TrialBalanceReportDto> HandleCoreAsync(GetPeriodTrialBalanceQuery query, CancellationToken cancellationToken)
    {
        var period = await calendar.PeriodAsync(query.FiscalPeriodId!.Value, cancellationToken).ConfigureAwait(false);
        var range = new GetTrialBalanceReportQuery { From = period.StartDate, To = period.EndDate, PresentationCurrency = query.PresentationCurrency };
        return await service.BuildAsync(range, cancellationToken).ConfigureAwait(false);
    }
}
