// <copyright file="InventoryPeriodLedgerReconciler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Inventory.Book;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Reconciles the inventory accounts of the general ledger with the closings of a period (the legacy "reconcileLedger"): once every
/// active, non virtual warehouse of the tenant is closed for the period, the difference between the total of their valuations and the
/// ledger balance at the period end is posted as one journal (debit inventory and credit the gain account, or the reverse), and the
/// closings record the balance and the difference. Posting against the balance of the moment makes a closing after a reopening post
/// only what changed.
/// </summary>
/// <param name="closings">The closings.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="ledger">The general ledger view of the inventory book.</param>
/// <param name="accounts">The ledger accounts of the closing journal.</param>
/// <param name="poster">The ledger poster of other modules.</param>
public sealed class InventoryPeriodLedgerReconciler(
    IRepository<InventoryPeriodClosing> closings,
    IRepository<Warehouse> warehouses,
    InventoryBookLedger ledger,
    InventoryClosingAccounts accounts,
    LedgerSourcePoster poster)
{
    /// <summary>
    /// Reconciles the ledger after a warehouse was closed (and saved).
    /// </summary>
    /// <param name="closing">The closing that was just made.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the ledger is reconciled, or when other warehouses are still open.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The journal cannot be posted.</exception>
    public Task ReconcileAsync(InventoryPeriodClosing closing, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(closing);
        return ReconcileCoreAsync(closing, cancellationToken);
    }

    private async Task ReconcileCoreAsync(InventoryPeriodClosing closing, CancellationToken cancellationToken)
    {
        var period = closing.Period;
        var closedIds = (await closings.ListAsync(c => c.Period == period && c.Status == InventoryPeriodClosing.Closed, cancellationToken).ConfigureAwait(false)).Select(c => c.Id).ToArray();
        var closed = new List<InventoryPeriodClosing>(closedIds.Length);
        foreach (var id in closedIds)
        {
            closed.Add(await closings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryPeriodClosing), id));
        }

        var closedWarehouses = closed.Select(c => c.WarehouseId).ToArray();
        var pending = await warehouses.AnyAsync(w => w.IsActive && !w.IsVirtual && !closedWarehouses.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        if (pending)
        {
            return;
        }

        var total = closed.Sum(c => c.TotalValuation);
        var balance = InventoryMath.Amount(await ledger.BalanceAsync(closing.PeriodEnd, cancellationToken).ConfigureAwait(false));
        var delta = InventoryMath.Amount(total - balance);
        Guid? journalId = null;
        if (delta != 0m)
        {
            journalId = await PostAsync(closing, delta, total, balance, cancellationToken).ConfigureAwait(false);
        }

        foreach (var each in closed)
        {
            each.RecordLedger(balance, delta, journalId);
            closings.Update(each);
        }
    }

    private async Task<Guid> PostAsync(InventoryPeriodClosing closing, decimal delta, decimal total, decimal balance, CancellationToken cancellationToken)
    {
        var set = await accounts.EnsureAsync(closing.CompanyId, cancellationToken).ConfigureAwait(false);
        var amount = Math.Abs(delta);
        var description = string.Create(CultureInfo.InvariantCulture, $"Inventory closing {closing.Period}: valuation {total:0.00} against ledger {balance:0.00}");
        var counter = delta > 0m ? set.GainAccountId : set.LossAccountId;
        var inventory = new JournalPostingLine { AccountId = set.InventoryAccountId, DebitAmount = delta > 0m ? amount : 0m, CreditAmount = delta > 0m ? 0m : amount, Description = description };
        var variance = new JournalPostingLine { AccountId = counter, DebitAmount = delta > 0m ? 0m : amount, CreditAmount = delta > 0m ? amount : 0m, Description = description };
        try
        {
            var posted = await poster.PostAsync(
                new SourcePosting(JournalTypes.InventoryPeriodClosingSource, Guid.CreateVersion7(), closing.PeriodEnd, description, [inventory, variance], closing.Period),
                cancellationToken).ConfigureAwait(false);
            return posted.Entry.Id;
        }
        catch (RequestValidationException)
        {
            throw InventoryErrors.LedgerPeriodIsLocked(closing.PeriodEnd);
        }
    }
}
