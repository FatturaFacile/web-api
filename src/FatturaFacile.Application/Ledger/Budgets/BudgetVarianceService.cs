// <copyright file="BudgetVarianceService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Compares a budget with the actual postings (Laravel "LedgerBudgetService::variance"): per account, the budget of the periods
/// against what was posted on the natural side of the account; a variance above zero is favorable for a revenue and unfavorable for a cost.
/// </summary>
/// <param name="store">The budget store.</param>
/// <param name="actuals">The actual postings reader.</param>
/// <param name="accounts">The account repository.</param>
public sealed class BudgetVarianceService(LedgerBudgetStore store, BudgetActualsReader actuals, IRepository<LedgerAccount> accounts)
{
    /// <summary>
    /// Builds the variance report of a budget.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="periodFrom">The first period.</param>
    /// <param name="periodTo">The last period.</param>
    /// <param name="costCenterId">The cost center to limit the report to, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<BudgetVarianceDto> BuildAsync(LedgerBudget budget, int periodFrom, int periodTo, Guid? costCenterId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(budget);
        return BuildCoreAsync(budget, periodFrom, periodTo, costCenterId, cancellationToken);
    }

    private static BudgetVarianceRowDto Row(LedgerAccount account, decimal budgeted, decimal actual)
    {
        var variance = actual - budgeted;
        var isRevenue = string.Equals(account.NormalBalance, NormalBalances.Credit, StringComparison.Ordinal);
        return new BudgetVarianceRowDto(
            account.Id,
            account.AccountCode,
            account.Name,
            account.AccountType,
            AccrualAmounts.Text4(budgeted),
            AccrualAmounts.Text4(actual),
            AccrualAmounts.Text4(variance),
            budgeted == 0m ? null : AccrualAmounts.Text(AccrualAmounts.Round2(variance / budgeted * 100m)),
            isRevenue ? variance >= 0m : variance <= 0m);
    }

    private async Task<BudgetVarianceDto> BuildCoreAsync(LedgerBudget budget, int periodFrom, int periodTo, Guid? costCenterId, CancellationToken cancellationToken)
    {
        var planned = (await store.LinesAsync(budget.Id, cancellationToken).ConfigureAwait(false))
            .Where(l => l.PeriodNumber >= periodFrom && l.PeriodNumber <= periodTo && (costCenterId is null || l.CostCenterId == costCenterId))
            .ToList();
        var posted = (await actuals.ReadAsync(budget.FiscalYearId, cancellationToken).ConfigureAwait(false))
            .Where(a => a.PeriodNumber >= periodFrom && a.PeriodNumber <= periodTo && (costCenterId is null || a.CostCenterId == costCenterId))
            .ToList();
        var ids = planned.Select(l => l.AccountId).Concat(posted.Select(a => a.AccountId)).Distinct().ToList();
        var known = ids.Count == 0 ? [] : await accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var rows = known
            .OrderBy(a => a.AccountCode, StringComparer.Ordinal)
            .Select(a => Row(a, planned.Where(l => l.AccountId == a.Id).Sum(l => l.Amount), posted.Where(p => p.AccountId == a.Id).Sum(p => p.Natural(a.NormalBalance))))
            .ToList();
        var budgeted = rows.Sum(r => AccrualAmounts.Parse(r.Budget));
        var actual = rows.Sum(r => AccrualAmounts.Parse(r.Actual));
        return new BudgetVarianceDto(
            budget.Id,
            budget.Name,
            budget.Version,
            budget.FiscalYearId,
            periodFrom,
            periodTo,
            costCenterId,
            rows,
            new BudgetVarianceTotalsDto(AccrualAmounts.Text4(budgeted), AccrualAmounts.Text4(actual), AccrualAmounts.Text4(actual - budgeted)));
    }
}
