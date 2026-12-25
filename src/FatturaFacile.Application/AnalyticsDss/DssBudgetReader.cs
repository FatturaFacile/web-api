// <copyright file="DssBudgetReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Reads the approved (else latest) ledger budget of a range in the reporting currency.</summary>
/// <param name="budgets">The budgets.</param>
/// <param name="lines">The budget lines.</param>
/// <param name="years">The fiscal years.</param>
/// <param name="accounts">The accounts.</param>
public sealed class DssBudgetReader(
    IRepository<LedgerBudget> budgets,
    IRepository<LedgerBudgetLine> lines,
    IRepository<FiscalYear> years,
    IRepository<LedgerAccount> accounts)
{
    /// <summary>Reads the budget of the filtered period.</summary>
    /// <param name="workspace">The workspace.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    internal async Task<DssBudgetFigures> ReadAsync(DssWorkspace workspace, CancellationToken cancellationToken)
    {
        var filter = workspace.Filter;
        var candidates = (await budgets.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .Where(b => b.CompanyId is not { } company || filter.IncludesEntity(company))
            .OrderByDescending(b => string.Equals(b.Status, BudgetStatuses.Approved, StringComparison.Ordinal))
            .ThenByDescending(b => b.Version)
            .ToList();
        var yearIds = candidates.ConvertAll(b => b.FiscalYearId);
        var periods = (await years.ListAsync(y => yearIds.Contains(y.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(y => y.Id, y => (y.StartDate, y.EndDate));
        var categories = (await accounts.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .ToDictionary(a => a.Id, a => DssAccountClassifier.Classify(a.AccountCode, a.AccountType, a.ReconciliationType));
        var totals = new Dictionary<DssCategory, decimal>();
        var cache = new Dictionary<Guid, IReadOnlyList<LedgerBudgetLine>>();

        for (var month = new DateOnly(filter.From.Year, filter.From.Month, 1); month <= filter.To; month = month.AddMonths(1))
        {
            var budget = candidates.Find(b => periods.TryGetValue(b.FiscalYearId, out var year) && month >= year.StartDate && month <= year.EndDate);
            if (budget is null)
            {
                continue;
            }

            if (!cache.TryGetValue(budget.Id, out var rows))
            {
                var budgetId = budget.Id;
                rows = await lines.ListAsync(l => l.BudgetId == budgetId, cancellationToken).ConfigureAwait(false);
                cache[budgetId] = rows;
            }

            var start = periods[budget.FiscalYearId].StartDate;
            var period = ((month.Year - start.Year) * 12) + month.Month - start.Month + 1;
            var rate = workspace.Fx.Rate(workspace.Directory.TenantCurrency, filter.Currency, month.AddMonths(1).AddDays(-1)) ?? 1m;
            foreach (var line in rows.Where(l => l.PeriodNumber == period && IncludesCenter(filter, l.CostCenterId)))
            {
                if (categories.TryGetValue(line.AccountId, out var category) && category is DssCategory.Revenue or DssCategory.Cogs or DssCategory.Opex or DssCategory.Depreciation)
                {
                    totals[category] = totals.GetValueOrDefault(category) + (line.Amount * rate);
                }
            }
        }

        return new DssBudgetFigures(
            Round(totals, DssCategory.Revenue),
            Round(totals, DssCategory.Cogs),
            Round(totals, DssCategory.Opex),
            Round(totals, DssCategory.Depreciation),
            totals.Count > 0);
    }

    private static bool IncludesCenter(DssFilter filter, Guid? costCenterId) =>
        filter.CostCenterIds.Count == 0 || (costCenterId is { } center && filter.CostCenterIds.Contains(center));

    private static decimal Round(Dictionary<DssCategory, decimal> totals, DssCategory category) =>
        Math.Round(totals.GetValueOrDefault(category), 4, MidpointRounding.AwayFromZero);
}
