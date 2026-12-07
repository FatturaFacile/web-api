// <copyright file="ConsolidatedStatementService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Builds the consolidated statements of a run (Laravel "ConsolidatedStatementService"): the trial balance, the income statement, the
/// balance sheet and a statement scheme, all in the group currency. The balances of the members and the lines of the adjustments are put
/// together by account of the group chart, and the figures are laid out by the same builders as the ledger reports.
/// </summary>
/// <param name="store">The run store.</param>
/// <param name="schemes">The statement scheme repository.</param>
/// <param name="schemeRows">The statement scheme row repository.</param>
public sealed class ConsolidatedStatementService(
    ConsolidationRunStore store,
    IRepository<StatementScheme> schemes,
    IRepository<StatementSchemeRow> schemeRows)
{
    private static readonly string Book = ReportFilter.From(ledger: null, costCenterId: null, profitCenterId: null, projectId: null).LedgerType;

    /// <summary>
    /// Builds the trial balance of a run: the balance of every account of the group chart for the fiscal year to date.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The run does not exist.</exception>
    public async Task<TrialBalanceReportDto> TrialBalanceAsync(Guid runId, CancellationToken cancellationToken)
    {
        var (run, movements) = await LoadAsync(runId, cancellationToken).ConfigureAwait(false);
        var section = TrialBalanceCalculator.Build(run.YearStart, run.PeriodEnd, [], movements, twoColumns: true, ScaleOf(run));
        return new TrialBalanceReportDto(
            Book,
            run.GroupCurrency,
            run.GroupCurrency,
            PresentationRate: null,
            TrialBalanceReportService.TwoColumns,
            section.From,
            section.To,
            section.Rows,
            section.Totals,
            string.Equals(section.Totals.BalanceDebit, section.Totals.BalanceCredit, StringComparison.Ordinal),
            Comparison: null);
    }

    /// <summary>
    /// Builds the income statement of a run for the fiscal year to date.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The run does not exist.</exception>
    public async Task<IncomeStatementReportDto> IncomeStatementAsync(Guid runId, CancellationToken cancellationToken)
    {
        var (run, movements) = await LoadAsync(runId, cancellationToken).ConfigureAwait(false);
        return IncomeStatementReportService.Compose(Book, ScaleOf(run), run.YearStart, run.PeriodEnd, compareFrom: null, compareTo: null, movements, compared: null);
    }

    /// <summary>
    /// Builds the balance sheet of a run at the end of the period.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The run does not exist.</exception>
    public async Task<BalanceSheetReportDto> BalanceSheetAsync(Guid runId, CancellationToken cancellationToken)
    {
        var (run, movements) = await LoadAsync(runId, cancellationToken).ConfigureAwait(false);
        return BalanceSheetReportService.Compose(Book, ScaleOf(run), run.PeriodEnd, compareAsOf: null, movements, compared: null);
    }

    /// <summary>
    /// Lays out the figures of a run by a statement scheme: an income statement scheme reads the fiscal year to date, a balance sheet scheme
    /// the balances at the end of the period.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="schemeId">The statement scheme.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The run or the scheme does not exist.</exception>
    public async Task<ConsolidatedReclassifiedDto> ReclassifiedAsync(Guid runId, Guid schemeId, CancellationToken cancellationToken)
    {
        var (run, movements) = await LoadAsync(runId, cancellationToken).ConfigureAwait(false);
        var scheme = await schemes.GetByIdAsync(schemeId, cancellationToken).ConfigureAwait(false) ?? throw LedgerErrors.StatementSchemeMissing();
        var ordered = (await schemeRows.ListAsync(r => r.SchemeId == schemeId, cancellationToken).ConfigureAwait(false)).OrderBy(r => r.SortOrder).ToList();
        var incomeStatement = string.Equals(scheme.StatementType, StatementSchemeRules.IncomeStatement, StringComparison.Ordinal);
        return new ConsolidatedReclassifiedDto(
            run.Id,
            scheme.Id,
            scheme.Name,
            scheme.StatementType,
            incomeStatement ? LedgerDateFormat.Day(run.YearStart) : null,
            LedgerDateFormat.Day(run.PeriodEnd),
            run.GroupCurrency,
            SchemeEvaluator.Evaluate(ordered, movements, incomeStatement));
    }

    private static PresentationScale ScaleOf(ConsolidationRun run) => PresentationScale.None(run.GroupCurrency);

    private async Task<(ConsolidationRun Run, IReadOnlyList<AccountMovement> Movements)> LoadAsync(Guid runId, CancellationToken cancellationToken)
    {
        var run = await store.GetAsync(runId, cancellationToken).ConfigureAwait(false);
        var balances = await store.BalancesAsync(run.Id, cancellationToken).ConfigureAwait(false);
        var lines = await store.LinesAsync(run.Id, cancellationToken).ConfigureAwait(false);
        return (run, ConsolidatedMovements.Build(balances, lines));
    }
}
