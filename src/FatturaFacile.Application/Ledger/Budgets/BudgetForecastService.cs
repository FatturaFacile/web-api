// <copyright file="BudgetForecastService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Builds the rolling forecast of a budget (Laravel "LedgerBudgetService::rollingForecast"): the periods up to the "as of" period are the
/// postings; the later ones keep their budget or, with the "run_rate" method, repeat the average of the periods that are over (the budget
/// again when no period is over).
/// </summary>
/// <param name="store">The budget store.</param>
/// <param name="actuals">The actual postings reader.</param>
/// <param name="accounts">The account repository.</param>
public sealed class BudgetForecastService(LedgerBudgetStore store, BudgetActualsReader actuals, IRepository<LedgerAccount> accounts)
{
    private const string ActualBasis = "actual";
    private const string ForecastBasis = "forecast";

    /// <summary>
    /// Builds the rolling forecast of a budget.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="asOfPeriod">The last period that is over, from 0 to 12.</param>
    /// <param name="method">The forecast method.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The forecast.</returns>
    public Task<BudgetForecastDto> BuildAsync(LedgerBudget budget, int asOfPeriod, string? method, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(budget);
        return BuildCoreAsync(budget, asOfPeriod, method, cancellationToken);
    }

    private static BudgetForecastRowDto Row(LedgerAccount account, IReadOnlyList<LedgerBudgetLine> planned, IReadOnlyList<BudgetActual> posted, int asOfPeriod, string method)
    {
        var actualByPeriod = posted.GroupBy(p => p.PeriodNumber).ToDictionary(g => g.Key, g => g.Sum(p => p.Natural(account.NormalBalance)));
        var budgetByPeriod = planned.GroupBy(l => l.PeriodNumber).ToDictionary(g => g.Key, g => g.Sum(l => l.Amount));
        var actualToDate = Enumerable.Range(LedgerBudgetLine.FirstPeriod, asOfPeriod).Sum(p => actualByPeriod.GetValueOrDefault(p));
        var runRate = asOfPeriod > 0 && string.Equals(method, BudgetForecastMethods.RunRate, StringComparison.Ordinal) ? actualToDate / asOfPeriod : (decimal?)null;
        var periods = new List<BudgetForecastPeriodDto>();
        var remaining = 0m;
        for (var period = LedgerBudgetLine.FirstPeriod; period <= LedgerBudgetLine.LastPeriod; period++)
        {
            var isActual = period <= asOfPeriod;
            var amount = isActual ? actualByPeriod.GetValueOrDefault(period) : runRate ?? budgetByPeriod.GetValueOrDefault(period);
            remaining += isActual ? 0m : amount;
            periods.Add(new BudgetForecastPeriodDto(period, AccrualAmounts.Text4(amount), isActual ? ActualBasis : ForecastBasis));
        }

        var annual = planned.Sum(l => l.Amount);
        var fullYear = actualToDate + remaining;
        return new BudgetForecastRowDto(
            account.Id,
            account.AccountCode,
            account.Name,
            account.AccountType,
            AccrualAmounts.Text4(actualToDate),
            AccrualAmounts.Text4(remaining),
            AccrualAmounts.Text4(fullYear),
            AccrualAmounts.Text4(annual),
            AccrualAmounts.Text4(fullYear - annual),
            periods);
    }

    private async Task<BudgetForecastDto> BuildCoreAsync(LedgerBudget budget, int asOfPeriod, string? method, CancellationToken cancellationToken)
    {
        var resolved = BudgetForecastMethods.Resolve(method);
        var planned = await store.LinesAsync(budget.Id, cancellationToken).ConfigureAwait(false);
        var posted = await actuals.ReadAsync(budget.FiscalYearId, cancellationToken).ConfigureAwait(false);
        var ids = planned.Select(l => l.AccountId).Concat(posted.Select(a => a.AccountId)).Distinct().ToList();
        var known = ids.Count == 0 ? [] : await accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var rows = known
            .OrderBy(a => a.AccountCode, StringComparer.Ordinal)
            .Select(a => Row(a, [.. planned.Where(l => l.AccountId == a.Id)], [.. posted.Where(p => p.AccountId == a.Id)], asOfPeriod, resolved))
            .ToList();
        var forecast = rows.Sum(r => AccrualAmounts.Parse(r.FullYearForecast));
        var budgeted = rows.Sum(r => AccrualAmounts.Parse(r.AnnualBudget));
        var totals = new BudgetForecastTotalsDto(
            AccrualAmounts.Text4(rows.Sum(r => AccrualAmounts.Parse(r.ActualToDate))),
            AccrualAmounts.Text4(rows.Sum(r => AccrualAmounts.Parse(r.ForecastRemaining))),
            AccrualAmounts.Text4(forecast),
            AccrualAmounts.Text4(budgeted),
            AccrualAmounts.Text4(forecast - budgeted));
        return new BudgetForecastDto(budget.Id, budget.Name, budget.Version, budget.FiscalYearId, resolved, asOfPeriod, rows, totals);
    }
}
