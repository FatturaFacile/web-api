// <copyright file="KpiLedgerData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The posted ledger and its budgets, read once per request. Amounts are summed in memory, as not every provider sums decimals.</summary>
/// <param name="journalLines">The journal lines.</param>
/// <param name="journalEntries">The journal entries.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="budgets">The budgets.</param>
/// <param name="budgetLines">The budget lines.</param>
/// <param name="years">The fiscal years.</param>
/// <param name="executor">The query executor.</param>
public sealed class KpiLedgerData(
    IRepository<JournalLine> journalLines,
    IRepository<JournalEntry> journalEntries,
    IRepository<LedgerAccount> accounts,
    IRepository<LedgerBudget> budgets,
    IRepository<LedgerBudgetLine> budgetLines,
    IRepository<FiscalYear> years,
    IQueryExecutor executor)
{
    private Task<IReadOnlyList<KpiLedgerLine>>? _ledger;
    private Task<IReadOnlyList<KpiBudgetMonth>>? _budget;

    /// <summary>The posted statutory ledger lines, opening balances left out.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<KpiLedgerLine>> LinesAsync(CancellationToken cancellationToken) => _ledger ??= ReadLedgerAsync(cancellationToken);

    /// <summary>The budgeted revenue per month of the live budgets.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<KpiBudgetMonth>> RevenueBudgetAsync(CancellationToken cancellationToken) => _budget ??= ReadBudgetAsync(cancellationToken);

    private async Task<IReadOnlyList<KpiLedgerLine>> ReadLedgerAsync(CancellationToken cancellationToken)
    {
        var query =
            from line in journalLines.Query()
            join entry in journalEntries.Query() on line.JournalEntryId equals entry.Id
            join account in accounts.Query() on line.AccountId equals account.Id
            where (entry.Status == JournalStatuses.Posted || entry.Status == JournalStatuses.Reversed)
                && entry.LedgerType == JournalTypes.StatutoryLedger
                && entry.JournalType != JournalTypes.Opening
            select new
            {
                EntryId = entry.Id,
                entry.EntryNumber,
                entry.PostingDate,
                entry.Description,
                entry.Status,
                entry.CompanyId,
                line.CostCenterId,
                account.AccountType,
                account.ReportingClass,
                line.ExchangeRate,
                line.DebitAmount,
                line.CreditAmount,
                line.FunctionalDebit,
                line.FunctionalCredit,
            };
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(r => new KpiLedgerLine(
                r.EntryId,
                r.EntryNumber,
                r.PostingDate,
                r.Description,
                r.Status,
                r.CompanyId,
                r.CostCenterId,
                r.AccountType,
                r.ReportingClass,
                r.FunctionalDebit ?? (r.DebitAmount * r.ExchangeRate),
                r.FunctionalCredit ?? (r.CreditAmount * r.ExchangeRate))),
        ];
    }

    private async Task<IReadOnlyList<KpiBudgetMonth>> ReadBudgetAsync(CancellationToken cancellationToken)
    {
        var live = (await budgets.ListAsync(b => b.Status != BudgetStatuses.Draft, cancellationToken).ConfigureAwait(false))
            .Where(b => b.Status is not ("rejected" or "archived"))
            .ToDictionary(b => b.Id);
        var budgetIds = live.Keys.ToList();
        var yearIds = live.Values.Select(b => b.FiscalYearId).Distinct().ToList();
        var starts = (await years.ListAsync(y => yearIds.Contains(y.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(y => y.Id, y => y.StartDate);
        var revenue = (await accounts.ListAsync(a => a.AccountType == LedgerAccountTypes.Revenue, cancellationToken).ConfigureAwait(false)).Select(a => a.Id).ToHashSet();
        var rows = await budgetLines.ListAsync(l => budgetIds.Contains(l.BudgetId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Where(l => revenue.Contains(l.AccountId) && starts.ContainsKey(live[l.BudgetId].FiscalYearId)).Select(l =>
            {
                var budget = live[l.BudgetId];
                var start = starts[budget.FiscalYearId];
                return new KpiBudgetMonth(new DateOnly(start.Year, start.Month, 1).AddMonths(l.PeriodNumber - 1), budget.CompanyId, l.CostCenterId, l.Amount);
            }),
        ];
    }
}
