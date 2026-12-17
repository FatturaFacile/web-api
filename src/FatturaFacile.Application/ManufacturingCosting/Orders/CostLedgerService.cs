// <copyright file="CostLedgerService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Keeps the cost ledger of an order: opens it with the planned cost, appends the immutable entries and aligns the actual figures with the
/// order, the book of record of the manufacturing module.</summary>
/// <param name="ledgers">The ledgers.</param>
/// <param name="entries">The entries.</param>
/// <param name="versions">The standard cost versions.</param>
/// <param name="breakdowns">The item summaries.</param>
/// <param name="source">The production orders.</param>
/// <param name="currency">The accounting currency.</param>
public sealed class CostLedgerService(
    IRepository<ProductionOrderCostLedger> ledgers,
    IRepository<ProductionCostLedgerEntry> entries,
    IRepository<StandardCostRollupVersion> versions,
    IRepository<StandardCostItemBreakdown> breakdowns,
    IProductionOrderSource source,
    AccountingCurrency currency)
{
    /// <summary>Aligns the actual figures and the balance of an unsettled ledger with the order.</summary>
    /// <param name="ledger">The ledger to change.</param>
    /// <param name="order">The source figures.</param>
    public static void Reconcile(ProductionOrderCostLedger ledger, CostingOrder order)
    {
        ArgumentNullException.ThrowIfNull(ledger);
        ArgumentNullException.ThrowIfNull(order);
        if (string.Equals(ledger.Status, LedgerContract.SettledClosed, StringComparison.Ordinal))
        {
            return;
        }

        var machine = Math.Min(ledger.ActualMachineCost, order.ActualOverheadCost);
        ledger.ActualMaterialCost = Round(order.ActualMaterialCost);
        ledger.ActualLaborCost = Round(order.ActualLaborCost);
        ledger.ActualSubcontractingCost = Round(order.ActualSubcontractCost);
        ledger.ActualMachineCost = Round(machine);
        ledger.AppliedOverheadCost = Round(order.ActualOverheadCost - machine);
        ledger.CurrentWipBalance = Round(order.WipBalance);
        ledger.CompletedQuantity = order.CompletedQuantity;
        ledger.ScrappedQuantity = order.ScrappedQuantity;
        ledger.TargetQuantity = order.TargetQuantity;
        ledger.StandardUnitCost = LedgerContract.Rate(order.StandardUnitCost);
        if (string.Equals(ledger.Status, LedgerContract.Open, StringComparison.Ordinal) && order.ActualCost > 0m)
        {
            ledger.Status = LedgerContract.WipActive;
        }
    }

    /// <summary>Finds an order.</summary>
    /// <param name="orderId">The order identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is none.</exception>
    public async Task<CostingOrder> OrderAsync(Guid orderId, CancellationToken cancellationToken) =>
        await source.FindOrderAsync(orderId, cancellationToken).ConfigureAwait(false) ?? throw CostingErrors.OrderNotFound();

    /// <summary>Finds the ledger of an order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger, or null.</returns>
    public async Task<ProductionOrderCostLedger?> FindAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var found = await ledgers.ListAsync(l => l.ProductionOrderId == orderId, cancellationToken).ConfigureAwait(false);

        // Lists are not tracked: reload by id so that the changes of the ledger are saved.
        return found.Count > 0 ? await ledgers.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) : null;
    }

    /// <summary>Finds the ledger of an order, opening it on first use.</summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger.</returns>
    public Task<ProductionOrderCostLedger> EnsureAsync(CostingOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return EnsureCoreAsync(order, cancellationToken);
    }

    /// <summary>Moves the buckets and the balance of a ledger and appends the entry.</summary>
    /// <param name="ledger">The ledger.</param>
    /// <param name="posting">The posting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    public Task<ProductionCostLedgerEntry> PostAsync(ProductionOrderCostLedger ledger, LedgerPosting posting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ledger);
        ArgumentNullException.ThrowIfNull(posting);
        var amount = Round(posting.Amount);
        var delta = amount;
        switch (posting.EntryType)
        {
            case LedgerContract.LaborTime:
                ledger.ActualLaborCost += amount;
                ledger.ActualLaborMinutes += posting.Minutes ?? 0m;
                break;
            case LedgerContract.MachineTime:
                ledger.ActualMachineCost += amount;
                ledger.ActualMachineMinutes += posting.Minutes ?? 0m;
                break;
            case LedgerContract.OverheadAbsorption:
                ledger.AppliedOverheadCost += amount;
                break;
            default:
                ledger.ByProductScrapCredit += amount;
                delta = -amount;
                break;
        }

        ledger.CurrentWipBalance = Round(ledger.CurrentWipBalance + delta);
        if (string.Equals(ledger.Status, LedgerContract.Open, StringComparison.Ordinal))
        {
            ledger.Status = LedgerContract.WipActive;
        }

        // Time entries carry minutes as quantity and are rated per hour.
        var timed = string.Equals(posting.EntryType, LedgerContract.LaborTime, StringComparison.Ordinal) || string.Equals(posting.EntryType, LedgerContract.MachineTime, StringComparison.Ordinal);
        var units = timed ? posting.Quantity / 60m : posting.Quantity;
        return AddAsync(
            new ProductionCostLedgerEntry
            {
                CostLedgerId = ledger.Id,
                ProductionOrderId = ledger.ProductionOrderId,
                EntryType = posting.EntryType,
                PostingDate = posting.PostingDate,
                SourceType = "manual_posting",
                MfgItemId = posting.ItemId,
                WorkCenterId = posting.WorkCenterId,
                Quantity = posting.Quantity,
                StandardRate = LedgerContract.Rate(posting.StandardRate ?? 0m),
                ActualRate = units > 0m ? LedgerContract.Rate(amount / units) : 0m,
                StandardAmount = units > 0m && posting.StandardRate is { } rate ? Round(units * rate) : 0m,
                ActualAmount = amount,
                WipDelta = delta,
                WipBalanceAfter = ledger.CurrentWipBalance,
                JournalEntryId = posting.JournalEntryId,
                Description = posting.Description.Length > 240 ? posting.Description[..240] : posting.Description,
            },
            cancellationToken);
    }

    /// <summary>Appends a settlement movement and moves the balance.</summary>
    /// <param name="ledger">The ledger.</param>
    /// <param name="entry">The entry, without ledger, order and balance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    public Task<ProductionCostLedgerEntry> SettleEntryAsync(ProductionOrderCostLedger ledger, ProductionCostLedgerEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ledger);
        ArgumentNullException.ThrowIfNull(entry);
        ledger.CurrentWipBalance = Round(ledger.CurrentWipBalance + entry.WipDelta);
        entry.CostLedgerId = ledger.Id;
        entry.ProductionOrderId = ledger.ProductionOrderId;
        entry.SourceType = "mfg_production_order_settlement";
        entry.WipBalanceAfter = ledger.CurrentWipBalance;
        return AddAsync(entry, cancellationToken);
    }

    private static decimal Round(decimal value) => LedgerContract.Amount(value);

    private async Task<ProductionOrderCostLedger> EnsureCoreAsync(CostingOrder order, CancellationToken cancellationToken) =>
        await FindAsync(order.Id, cancellationToken).ConfigureAwait(false) ?? await OpenAsync(order, cancellationToken).ConfigureAwait(false);

    private async Task<ProductionCostLedgerEntry> AddAsync(ProductionCostLedgerEntry entry, CancellationToken cancellationToken)
    {
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        return entry;
    }

    private async Task<(Guid? VersionId, decimal MachineUnitCost)> ActiveStandardAsync(CostingOrder order, CancellationToken cancellationToken)
    {
        var date = order.PlannedStartDate;
        var active = await versions.ListAsync(
            v => v.Status == CostingContract.FrozenActive && v.EffectiveFrom <= date && (v.EffectiveTo == null || v.EffectiveTo >= date),
            cancellationToken).ConfigureAwait(false);
        foreach (var version in active.OrderByDescending(v => v.EffectiveFrom))
        {
            var found = await breakdowns.ListAsync(b => b.RollupVersionId == version.Id && b.MfgItemId == order.ItemId, cancellationToken).ConfigureAwait(false);
            if (found.Count > 0)
            {
                return (version.Id, found[0].MachineRunAndSetupCost);
            }
        }

        return (null, 0m);
    }

    private async Task<ProductionOrderCostLedger> OpenAsync(CostingOrder order, CancellationToken cancellationToken)
    {
        var target = order.TargetQuantity;
        var (versionId, machineUnit) = await ActiveStandardAsync(order, cancellationToken).ConfigureAwait(false);
        var overhead = order.StandardUnitOverheadCost * target;
        var machine = Math.Min(machineUnit * target, overhead);
        var ledger = new ProductionOrderCostLedger
        {
            ProductionOrderId = order.Id,
            OrderNumber = order.Number,
            ItemId = order.ItemId,
            ItemCode = order.ItemCode,
            ItemName = order.ItemName,
            StandardCostRollupVersionId = versionId,
            CurrencyCode = await currency.CodeAsync(cancellationToken).ConfigureAwait(false),
            PlannedMaterialCost = Round(order.StandardUnitMaterialCost * target),
            PlannedLaborCost = Round(order.StandardUnitLaborCost * target),
            PlannedMachineCost = Round(machine),
            PlannedSubcontractingCost = Round(order.StandardUnitSubcontractCost * target),
            PlannedOverheadCost = Round(overhead - machine),
            PlannedLaborMinutes = Round(order.Operations.Sum(o => o.PlannedLaborMinutes)),
            PlannedMachineMinutes = Round(order.Operations.Sum(o => o.PlannedSetupMinutes + o.PlannedRunMinutes)),
        };
        Reconcile(ledger, order);
        await ledgers.AddAsync(ledger, cancellationToken).ConfigureAwait(false);
        return ledger;
    }
}
