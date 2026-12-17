// <copyright file="SettlementRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Writes the settled figures: the movements out of work in progress, the closed ledger and the variance rows.</summary>
/// <param name="ledgers">The ledgers.</param>
/// <param name="variances">The variances.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="clock">The clock.</param>
public sealed class SettlementRecorder(CostLedgerService ledgers, IRepository<ProductionCostVarianceBreakdown> variances, ICurrentUserService currentUser, TimeProvider clock)
{
    /// <summary>Records a settlement.</summary>
    /// <param name="ledger">The reconciled ledger.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="settlement">What was executed.</param>
    /// <param name="result">What was posted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry of the settlement.</returns>
    public Task<Guid?> RecordAsync(ProductionOrderCostLedger ledger, SettlementPlan plan, ProductionSettlement settlement, ProductionSettlementResult result, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ledger);
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(settlement);
        ArgumentNullException.ThrowIfNull(result);
        return RecordCoreAsync(ledger, plan, settlement, result, cancellationToken);
    }

    private static string? Clip(string? value, int length) => value?.Length > length ? value[..length] : value;

    private static ProductionCostLedgerEntry Movement(string type, string sourceId, DateOnly date, decimal amount, Guid? journal, string description) => new()
    {
        EntryType = type,
        SourceId = sourceId,
        PostingDate = date,
        ActualAmount = LedgerContract.Amount(Math.Abs(amount)),
        WipDelta = LedgerContract.Amount(-amount),
        JournalEntryId = journal,
        Description = description,
    };

    private async Task<Guid?> RecordCoreAsync(ProductionOrderCostLedger ledger, SettlementPlan plan, ProductionSettlement settlement, ProductionSettlementResult result, CancellationToken cancellationToken)
    {
        var date = settlement.PostingDate;
        foreach (var receipt in settlement.CoProducts)
        {
            var movement = Movement(LedgerContract.WipSettlement, $"co-product:{receipt.ItemId}", date, receipt.AllocatedCost, result.CoProductJournalEntryIds.GetValueOrDefault(receipt.ItemId), "Co-product received at allocated cost");
            movement.MfgItemId = receipt.ItemId;
            movement.Quantity = receipt.Quantity;
            _ = await ledgers.SettleEntryAsync(ledger, movement, cancellationToken).ConfigureAwait(false);
        }

        Guid? journal;
        if (string.Equals(settlement.ValuationMethod, LedgerContract.ActualCost, StringComparison.Ordinal))
        {
            _ = await ledgers.SettleEntryAsync(ledger, Movement(LedgerContract.WipSettlement, "main:capitalized", date, result.Capitalized, result.CapitalizationJournalEntryId, "Finished goods capitalised at actual cost"), cancellationToken).ConfigureAwait(false);
            if (result.Remainder != 0m)
            {
                _ = await ledgers.SettleEntryAsync(ledger, Movement(LedgerContract.VariancePosting, "main:remainder", date, result.Remainder, result.VarianceJournalEntryId, "Cost of the units already issued posted to the variance accounts"), cancellationToken).ConfigureAwait(false);
            }

            journal = result.VarianceJournalEntryId ?? result.CapitalizationJournalEntryId;
        }
        else
        {
            journal = result.VarianceJournalEntryId;
            _ = await ledgers.SettleEntryAsync(ledger, Movement(LedgerContract.VariancePosting, "main:variance", date, settlement.ResidualWip, journal, "Production variances posted to the variance accounts"), cancellationToken).ConfigureAwait(false);
        }

        var now = clock.GetUtcNow().UtcDateTime;
        ledger.ValuationMethod = settlement.ValuationMethod;
        ledger.Status = LedgerContract.SettledClosed;
        ledger.CurrentWipBalance = 0m;
        ledger.SettledFinishedGoodsValue = plan.FinishedGoodsValue;
        ledger.TotalVarianceAmount = plan.TotalVariance;
        ledger.ActualUnitCost = plan.ActualUnitCost;
        ledger.StandardUnitCost = plan.StandardUnitCost;
        ledger.CoProductAllocatedCost = plan.Actual!.CoProductAllocated;
        ledger.SettledAt = now;
        ledger.SettledBy = currentUser.UserId;
        ledger.SettlementJournalEntryId = journal;

        var department = plan.VarianceLines.FirstOrDefault(l => l.DepartmentCode is not null)?.DepartmentCode;
        var order = plan.VarianceTotals! with { Label = plan.OrderNumber, ItemId = ledger.ItemId, DepartmentCode = department, StandardCost = plan.StandardForOutput, ActualCost = plan.Actual.MainProduct };
        await AddAsync(ledger, order, LedgerContract.OrderScope, reference: null, DateOnly.FromDateTime(now), cancellationToken).ConfigureAwait(false);
        foreach (var line in plan.VarianceLines)
        {
            await AddAsync(ledger, line, LedgerContract.LineScope, line.Key, DateOnly.FromDateTime(now), cancellationToken).ConfigureAwait(false);
        }

        return journal;
    }

    private Task AddAsync(ProductionOrderCostLedger ledger, VarianceLine line, string scope, string? reference, DateOnly settledOn, CancellationToken cancellationToken)
    {
        var row = new ProductionCostVarianceBreakdown
        {
            CostLedgerId = ledger.Id,
            ProductionOrderId = ledger.ProductionOrderId,
            MfgItemId = line.ItemId,
            WorkCenterId = line.WorkCenterId,
            Scope = scope,
            LineReference = Clip(reference, 60),
            Label = Clip(line.Label, 190),
            DepartmentCode = line.DepartmentCode,
            SettledOn = settledOn,
            StandardCostForOutput = LedgerContract.Amount(line.StandardCost),
            ActualCost = LedgerContract.Amount(line.ActualCost),
        };
        VarianceColumns.CopyFigures(line, row);
        return variances.AddAsync(row, cancellationToken);
    }
}
