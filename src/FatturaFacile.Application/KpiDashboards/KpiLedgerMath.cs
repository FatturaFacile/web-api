// <copyright file="KpiLedgerMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Sums of the posted ledger and the intercompany eliminations, shared by the finance indicators.</summary>
/// <param name="ledger">The ledger.</param>
/// <param name="treasury">The exchange rates and intercompany documents.</param>
public sealed class KpiLedgerMath(KpiLedgerData ledger, KpiTreasuryData treasury)
{
    /// <summary>
    /// Net of the accounts of some types between two days: credit minus debit for credit-natural sums, debit minus
    /// credit otherwise. Without a first day it is a balance.
    /// </summary>
    /// <param name="filter">The filter.</param>
    /// <param name="types">The account types.</param>
    /// <param name="from">The first day, or <see langword="null"/>.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="reportingClass">The reporting class, or <see langword="null"/> for any.</param>
    /// <param name="creditNatural">Whether credits are positive.</param>
    /// <returns>The sum.</returns>
    public async Task<decimal> NetAsync(
        KpiFilter filter,
        string[] types,
        DateOnly? from,
        DateOnly to,
        CancellationToken cancellationToken,
        string? reportingClass = null,
        bool creditNatural = false)
    {
        var lines = await ledger.LinesAsync(cancellationToken).ConfigureAwait(false);
        var sum = InScope(lines, filter, from, to)
            .Where(l => types.Contains(l.AccountType, StringComparer.Ordinal)
                && (reportingClass is null || string.Equals(l.ReportingClass, reportingClass, StringComparison.Ordinal)))
            .Sum(l => l.Debit - l.Credit);
        return KpiMath.Round(creditNatural ? -sum : sum);
    }

    /// <summary>Revenue, cost of goods and expenses of every month of a range, with their natural sign.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The months in order.</returns>
    public async Task<IReadOnlyList<(DateOnly Month, decimal Revenue, decimal Cogs, decimal Expense)>> MonthlyAsync(
        KpiFilter filter,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken)
    {
        var lines = await ledger.LinesAsync(cancellationToken).ConfigureAwait(false);
        var byMonth = InScope(lines, filter, from, to).ToLookup(l => new DateOnly(l.Date.Year, l.Date.Month, 1));
        return
        [
            .. KpiMath.Months(from, to).Select(month =>
            {
                var rows = byMonth[month].ToList();
                decimal Sum(string type) => rows.Where(l => string.Equals(l.AccountType, type, StringComparison.Ordinal)).Sum(l => l.Debit - l.Credit);
                return (month, KpiMath.Round(-Sum(LedgerAccountTypes.Revenue)), KpiMath.Round(Sum(LedgerAccountTypes.Cogs)), KpiMath.Round(Sum(LedgerAccountTypes.Expense)));
            }),
        ];
    }

    /// <summary>The intercompany amounts between two legal entities that are both in scope.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The eliminations.</returns>
    public Task<KpiEliminations> EliminationsAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return EliminationsAsyncCoreAsync(filter, cancellationToken);
    }

    private static IEnumerable<KpiLedgerLine> InScope(IReadOnlyList<KpiLedgerLine> lines, KpiFilter filter, DateOnly? from, DateOnly to)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var first = from ?? DateOnly.MinValue;
        return lines
            .Where(l => KpiFilter.Between(l.Date, first, to) && filter.Covers(l.CompanyId, l.CostCenterId));
    }

    private async Task<KpiEliminations> EliminationsAsyncCoreAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        if (!filter.Eliminate)
        {
            return KpiEliminations.None;
        }

        var scope = filter.CompanyIds.Count > 0 ? filter.CompanyIds : await treasury.CompanyIdsAsync(cancellationToken).ConfigureAwait(false);
        if (scope.Count < 2)
        {
            return KpiEliminations.None;
        }

        var fx = await treasury.FxAsync(cancellationToken).ConfigureAwait(false);
        var transactions = (await treasury.IntercompanyAsync(cancellationToken).ConfigureAwait(false))
            .Where(t => scope.Contains(t.SellerCompanyId) && scope.Contains(t.BuyerCompanyId) && t.TransactionDate <= filter.To)
            .ToList();
        var flows = transactions.Where(t => t.TransactionDate >= filter.From).ToList();
        decimal Net(CorporateIntercompanyTransaction t) => fx.ToAccounting(t.Currency, t.NetAmount, t.TransactionDate);
        var goods = flows.Where(t => string.Equals(t.TransactionType, CorporateIntercompanyVocabulary.Goods, StringComparison.Ordinal)).Sum(Net);
        var revenue = flows.Sum(Net);

        return new KpiEliminations(
            KpiMath.Round(revenue),
            KpiMath.Round(goods),
            KpiMath.Round(revenue - goods),
            KpiMath.Round(transactions.Sum(t => fx.ToAccounting(t.Currency, t.GrossAmount, t.TransactionDate))));
    }
}
