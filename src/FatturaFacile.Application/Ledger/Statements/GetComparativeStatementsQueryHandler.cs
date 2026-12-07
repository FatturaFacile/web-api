// <copyright file="GetComparativeStatementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using MediatR;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Handles <see cref="GetComparativeStatementsQuery"/>: the income statement and balance sheet reports of the year, each compared with
/// the previous fiscal year.
/// </summary>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="income">The income statement service.</param>
/// <param name="balance">The balance sheet service.</param>
public sealed class GetComparativeStatementsQueryHandler(StatementCalendar calendar, IncomeStatementReportService income, BalanceSheetReportService balance)
    : IRequestHandler<GetComparativeStatementsQuery, ComparativeStatementsDto>
{
    /// <inheritdoc/>
    public Task<ComparativeStatementsDto> Handle(GetComparativeStatementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComparativeStatementsDto> HandleCoreAsync(GetComparativeStatementsQuery query, CancellationToken cancellationToken)
    {
        var year = await calendar.YearAsync(query.FiscalYearId!.Value, cancellationToken).ConfigureAwait(false);
        var previous = await calendar.PreviousYearAsync(year, cancellationToken).ConfigureAwait(false);
        var range = new GetIncomeStatementReportQuery
        {
            From = year.StartDate,
            To = year.EndDate,
            CompareFrom = previous?.StartDate,
            CompareTo = previous?.EndDate,
        };
        var incomeStatement = await income.BuildAsync(range, cancellationToken).ConfigureAwait(false);
        var balanceSheet = await balance.BuildAsync(year.EndDate, previous?.EndDate, presentationCurrency: null, ledger: null, cancellationToken).ConfigureAwait(false);
        return new ComparativeStatementsDto(year.Id, year.YearCode, previous?.Id, previous?.YearCode, incomeStatement, balanceSheet);
    }
}
