// <copyright file="StockValueKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Application.StatutoryFinancials;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics;

/// <summary>Stock on hand today at the moving average cost, next to the balance of the inventory accounts.</summary>
/// <param name="quants">The stock quants.</param>
/// <param name="items">The stock items.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="classes">The reporting classes of the accounts.</param>
/// <param name="context">The shared context.</param>
public sealed class StockValueKpiCalculator(
    IRepository<StockQuant> quants,
    IRepository<StockItem> items,
    StatutoryLedgerReader ledger,
    AccountReportingClasses classes,
    KpiContext context) : IKpiCalculator
{
    /// <inheritdoc/>
    public string Key => AnalyticsVocabulary.StockValue;

    /// <inheritdoc/>
    public string Label => "Stock value";

    /// <inheritdoc/>
    public string Unit => AnalyticsVocabulary.UnitCurrency;

    /// <inheritdoc/>
    public string Kind => AnalyticsVocabulary.KindSnapshot;

    /// <inheritdoc/>
    public string RequiredModule => "inventory";

    /// <inheritdoc/>
    public async Task<KpiFigure> CalculateAsync(ReportPeriod period, CancellationToken cancellationToken)
    {
        var today = await context.TodayAsync(cancellationToken).ConfigureAwait(false);
        var onHand = await OnHandAsync(cancellationToken).ConfigureAwait(false);
        var empty = onHand.Count == 0;
        return new KpiFigure(
            empty ? null : KpiAmounts.Text(onHand.Sum(s => s.Quantity * s.Item.CurrentMovingAverageCost)),
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["as_of"] = today,
                ["cost_basis"] = "current_moving_average_cost",
                ["item_count"] = onHand.Count,
                ["total_quantity"] = empty ? null : KpiAmounts.Text(onHand.Sum(s => s.Quantity), 4),
                ["items_without_cost"] = onHand.Count(s => s.Item.CurrentMovingAverageCost == 0m),
                ["ledger_inventory_balance"] = await LedgerBalanceAsync(today, cancellationToken).ConfigureAwait(false),
            });
    }

    /// <inheritdoc/>
    public async Task<KpiTable> TableAsync(ReportPeriod period, int limit, CancellationToken cancellationToken)
    {
        var onHand = await OnHandAsync(cancellationToken).ConfigureAwait(false);
        return new KpiTable(
            ["sku", "item", "quantity", "unit_cost", "value"],
            [
                .. onHand
                    .OrderByDescending(s => s.Quantity * s.Item.CurrentMovingAverageCost)
                    .Take(limit)
                    .Select(s => (IReadOnlyList<object?>)[
                        s.Item.Sku,
                        s.Item.Name,
                        KpiAmounts.Text(s.Quantity, 4),
                        KpiAmounts.Text(s.Item.CurrentMovingAverageCost, 4),
                        KpiAmounts.Text(s.Quantity * s.Item.CurrentMovingAverageCost),
                    ]),
            ]);
    }

    private async Task<List<(StockItem Item, decimal Quantity)>> OnHandAsync(CancellationToken cancellationToken)
    {
        // Decimal predicates are not portable between SQLite and PostgreSQL: the positive quants are picked in memory.
        var all = await quants.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var totals = all.Where(q => q.QuantityOnHand > 0m)
            .GroupBy(q => q.StockItemId)
            .ToDictionary(g => g.Key, g => g.Sum(q => q.QuantityOnHand));
        var ids = totals.Keys.ToList();
        var found = await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        return [.. found.Select(i => (i, totals[i.Id]))];
    }

    private async Task<string?> LedgerBalanceAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var balances = await ledger.CumulativeAsync(new DateOnly(today.Year, 1, 1), today, companyId: null, cancellationToken).ConfigureAwait(false);
        var byAccount = await classes.LoadAsync(cancellationToken).ConfigureAwait(false);
        var inventory = balances
            .Where(b => byAccount.TryGetValue(b.AccountId, out var found) && string.Equals(found, ReportingClasses.Inventory, StringComparison.Ordinal))
            .ToList();
        return inventory.Count == 0 ? null : KpiAmounts.Text(inventory.Sum(b => b.Debit - b.Credit));
    }
}
