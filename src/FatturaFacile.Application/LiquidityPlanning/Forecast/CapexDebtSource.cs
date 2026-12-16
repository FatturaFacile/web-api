// <copyright file="CapexDebtSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// The approved investment budget (Laravel "CapexDebtSource"): the budget lines of the non-current asset accounts of an approved
/// budget, as estimated outflows in the middle of each budget month. The debt service of the loan schedules is not read: the loan
/// agreements of the treasury are not migrated yet, so the forecast has no debt service and the DSCR does not apply.
/// </summary>
/// <param name="budgets">The budgets.</param>
/// <param name="budgetLines">The budget lines.</param>
/// <param name="fiscalYears">The fiscal years.</param>
/// <param name="accounts">The ledger accounts.</param>
public sealed class CapexDebtSource(
    IRepository<LedgerBudget> budgets,
    IRepository<LedgerBudgetLine> budgetLines,
    IRepository<FiscalYear> fiscalYears,
    IRepository<LedgerAccount> accounts) : IForecastFlowSource
{
    private const int BudgetDay = 15;

    /// <inheritdoc/>
    public Task<IReadOnlyList<ForecastFlow>> FlowsAsync(FlowContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return FlowsCoreAsync(context, cancellationToken);
    }

    private async Task<IReadOnlyList<ForecastFlow>> FlowsCoreAsync(FlowContext context, CancellationToken cancellationToken)
    {
        var approved = await budgets.ListAsync(b => b.Status == BudgetStatuses.Approved, cancellationToken).ConfigureAwait(false);
        if (approved.Count == 0)
        {
            return [];
        }

        var capexAccounts = (await accounts.ListAsync(a => a.ReportingClass == ReportingClasses.NonCurrentAsset, cancellationToken).ConfigureAwait(false)).Select(a => a.Id).ToList();
        if (capexAccounts.Count == 0)
        {
            return [];
        }

        var budgetIds = approved.Select(b => b.Id).ToList();
        var lines = await budgetLines.ListAsync(l => budgetIds.Contains(l.BudgetId) && capexAccounts.Contains(l.AccountId), cancellationToken).ConfigureAwait(false);
        var yearIds = approved.Select(b => b.FiscalYearId).Distinct().ToList();
        var years = (await fiscalYears.ListAsync(y => yearIds.Contains(y.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(y => y.Id);
        var firstOfMonth = new DateOnly(context.Start.Year, context.Start.Month, 1);
        List<ForecastFlow> flows = [];
        foreach (var budget in approved)
        {
            if (!years.TryGetValue(budget.FiscalYearId, out var year))
            {
                continue;
            }

            foreach (var period in lines.Where(l => l.BudgetId == budget.Id).GroupBy(l => l.PeriodNumber))
            {
                var amount = LiquidityFormat.Round2(period.Sum(l => l.Amount));
                var month = year.StartDate.AddMonths(Math.Max(0, period.Key - 1));
                var date = new DateOnly(month.Year, month.Month, BudgetDay);
                if (date >= firstOfMonth && date <= context.End && amount > 0m)
                {
                    flows.Add(new ForecastFlow(context.OnOrAfterStart(date), ForecastFlow.Outflow, ForecastFlow.Estimated, "capex", "Capex " + year.YearCode, amount, "lpApi.category.capex"));
                }
            }
        }

        return flows;
    }
}
