// <copyright file="RequisitionBudgetConsumption.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// What a cost center already spent and committed in a calendar year (Laravel
/// "Mod019BudgetAvailabilityAdapter::computeActualSpent" and "computeCommittedAmount").
/// </summary>
/// <param name="analytical">The controlling ledger.</param>
/// <param name="journalLines">The journal lines.</param>
/// <param name="journalEntries">The journal entries.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="requisitions">The requisitions.</param>
/// <param name="requisitionLines">The requisition lines.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="rates">The exchange rates.</param>
/// <param name="executor">The query executor.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One repository per consumption table.")]
public sealed class RequisitionBudgetConsumption(
    IRepository<ControllingLedgerEntry> analytical,
    IRepository<JournalLine> journalLines,
    IRepository<JournalEntry> journalEntries,
    IRepository<LedgerAccount> accounts,
    IRepository<PurchaseRequisition> requisitions,
    IRepository<PurchaseRequisitionLine> requisitionLines,
    IRepository<PurchaseOrder> orders,
    ExchangeRateResolver rates,
    IQueryExecutor executor)
{
    private const string Revenue = "revenue";

    private const string Expense = "expense";

    private const string Rejected = "rejected";

    private const int DefaultRequiredDays = 14;

    /// <summary>
    /// Sums the actual costs of a cost center: the controlling ledger when the budget comes from controlling and it has
    /// entries, else the expense accounts of the posted journal.
    /// </summary>
    /// <param name="costCenterId">The cost center.</param>
    /// <param name="fiscalYear">The year.</param>
    /// <param name="source">The source of the budget.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amount spent.</returns>
    public async Task<decimal> ActualAsync(Guid costCenterId, int fiscalYear, string source, CancellationToken cancellationToken)
    {
        if (string.Equals(source, BudgetAllocation.Controlling, StringComparison.Ordinal))
        {
            var rows = await analytical.ListAsync(e => e.FiscalYear == fiscalYear && e.CostCenterId == costCenterId && e.NatureType != Revenue, cancellationToken).ConfigureAwait(false);
            var total = rows.Sum(e => e.Amount);
            if (total != 0m)
            {
                return total;
            }
        }

        var first = new DateOnly(fiscalYear, 1, 1);
        var last = new DateOnly(fiscalYear, 12, 31);
        var query =
            from line in journalLines.Query()
            join entry in journalEntries.Query() on line.JournalEntryId equals entry.Id
            join account in accounts.Query() on line.AccountId equals account.Id
            where line.CostCenterId == costCenterId
                && (entry.Status == JournalStatuses.Posted || entry.Status == JournalStatuses.Reversed)
                && entry.PostingDate >= first && entry.PostingDate <= last
                && (account.AccountType == Expense || account.AccountClass == Expense)
            select new { line.DebitAmount, line.CreditAmount };
        var posted = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return Math.Max(0m, posted.Sum(p => p.DebitAmount - p.CreditAmount));
    }

    /// <summary>
    /// Sums the open commitments of a cost center in the budget currency: the unconverted part of the requisitions waiting
    /// or approved, and the purchase orders that encumber the budget.
    /// </summary>
    /// <param name="costCenterId">The cost center.</param>
    /// <param name="fiscalYear">The year.</param>
    /// <param name="budgetCurrency">The budget currency.</param>
    /// <param name="excludeRequisitionId">A requisition left out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The committed amount.</returns>
    public async Task<decimal> CommittedAsync(Guid costCenterId, int fiscalYear, string budgetCurrency, Guid? excludeRequisitionId, CancellationToken cancellationToken)
    {
        var committed = await RequisitionsAsync(costCenterId, fiscalYear, budgetCurrency, excludeRequisitionId, cancellationToken).ConfigureAwait(false);
        return committed + await OrdersAsync(costCenterId, fiscalYear, budgetCurrency, cancellationToken).ConfigureAwait(false);
    }

    private async Task<decimal> ConvertAsync(decimal amount, string currency, string budgetCurrency, CancellationToken cancellationToken)
    {
        var from = string.IsNullOrWhiteSpace(currency) ? budgetCurrency : currency;
        var rate = await rates.ResolveAsync(from, budgetCurrency, cancellationToken).ConfigureAwait(false);
        return Math.Round(amount * rate, 2, MidpointRounding.AwayFromZero);
    }

    private async Task<decimal> RequisitionsAsync(Guid costCenterId, int fiscalYear, string budgetCurrency, Guid? excludeRequisitionId, CancellationToken cancellationToken)
    {
        var open = await requisitions.ListAsync(
            r => r.Status == RequisitionStatuses.PendingApproval || r.Status == RequisitionStatuses.Approved
                || r.Status == RequisitionStatuses.PartiallyConverted || r.Status == RequisitionStatuses.Sourcing,
            cancellationToken).ConfigureAwait(false);

        // Laravel fills a missing required-by date with the creation date plus fourteen days.
        var ofYear = open
            .Where(r => r.Id != excludeRequisitionId && (r.RequestedDeliveryDate?.Year ?? r.CreatedAt.AddDays(DefaultRequiredDays).Year) == fiscalYear)
            .ToDictionary(r => r.Id);
        if (ofYear.Count == 0)
        {
            return 0m;
        }

        var ids = ofYear.Keys.ToList();
        var lines = await requisitionLines.ListAsync(l => ids.Contains(l.PurchaseRequisitionId), cancellationToken).ConfigureAwait(false);
        var total = 0m;
        foreach (var line in lines)
        {
            var header = ofYear[line.PurchaseRequisitionId];
            var remaining = line.Quantity - line.ConvertedQuantity;
            if ((line.CostCenterId ?? header.CostCenterId) != costCenterId || remaining <= 0m)
            {
                continue;
            }

            var amount = Math.Round(remaining * line.EstimatedUnitPrice, 2, MidpointRounding.AwayFromZero);
            total += await ConvertAsync(amount, header.Currency, budgetCurrency, cancellationToken).ConfigureAwait(false);
        }

        return total;
    }

    private async Task<decimal> OrdersAsync(Guid costCenterId, int fiscalYear, string budgetCurrency, CancellationToken cancellationToken)
    {
        var first = new DateOnly(fiscalYear, 1, 1);
        var last = new DateOnly(fiscalYear, 12, 31);
        var rows = await orders.ListAsync(
            o => o.CostCenterId == costCenterId && o.IsBudgetEncumbered && o.Status != PurchaseOrderStatus.Cancelled && o.Status != Rejected && o.Date >= first && o.Date <= last,
            cancellationToken).ConfigureAwait(false);
        var total = 0m;
        foreach (var order in rows)
        {
            var amount = order.BudgetCommittedAmount > 0m ? order.BudgetCommittedAmount : order.TotalAmount;
            total += await ConvertAsync(amount, order.Currency, budgetCurrency, cancellationToken).ConfigureAwait(false);
        }

        return total;
    }
}
