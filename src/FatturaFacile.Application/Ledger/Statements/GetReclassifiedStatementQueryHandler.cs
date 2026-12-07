// <copyright file="GetReclassifiedStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Handles <see cref="GetReclassifiedStatementQuery"/>: an income statement scheme reads the postings of the year without the closing
/// journals, a balance sheet scheme everything up to the last day of the year; see <see cref="SchemeEvaluator"/>.
/// </summary>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="schemes">The statement scheme repository.</param>
/// <param name="rows">The statement scheme row repository.</param>
/// <param name="reader">The postings reader.</param>
/// <param name="currency">The accounting currency.</param>
public sealed class GetReclassifiedStatementQueryHandler(
    StatementCalendar calendar,
    IRepository<StatementScheme> schemes,
    IRepository<StatementSchemeRow> rows,
    LedgerReportReader reader,
    AccountingCurrency currency) : IRequestHandler<GetReclassifiedStatementQuery, ReclassifiedStatementDto>
{
    /// <inheritdoc/>
    public Task<ReclassifiedStatementDto> Handle(GetReclassifiedStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReclassifiedStatementDto> HandleCoreAsync(GetReclassifiedStatementQuery query, CancellationToken cancellationToken)
    {
        var schemeId = query.SchemeId!.Value;
        var scheme = await schemes.GetByIdAsync(schemeId, cancellationToken).ConfigureAwait(false) ?? throw LedgerErrors.StatementSchemeMissing();
        var year = await calendar.YearAsync(query.FiscalYearId!.Value, cancellationToken).ConfigureAwait(false);
        var ordered = (await rows.ListAsync(r => r.SchemeId == schemeId, cancellationToken).ConfigureAwait(false)).OrderBy(r => r.SortOrder).ToList();
        var incomeStatement = string.Equals(scheme.StatementType, StatementSchemeRules.IncomeStatement, StringComparison.Ordinal);
        var filter = ReportFilter.From(ledger: null, costCenterId: null, profitCenterId: null, projectId: null);
        DateOnly? first = incomeStatement ? year.StartDate : null;
        var movements = await reader.MovementsAsync(first, year.EndDate, filter, excludeClosing: incomeStatement, cancellationToken).ConfigureAwait(false);
        var code = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        return new ReclassifiedStatementDto(
            scheme.Id,
            scheme.Name,
            scheme.StatementType,
            year.Id,
            first is { } start ? LedgerDateFormat.Day(start) : null,
            LedgerDateFormat.Day(year.EndDate),
            code,
            SchemeEvaluator.Evaluate(ordered, movements, incomeStatement));
    }
}
