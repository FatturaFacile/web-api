// <copyright file="SettleOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Handles <see cref="SettleOrderCommand"/>.</summary>
/// <param name="access">The approval rights.</param>
/// <param name="ledgers">The ledgers.</param>
/// <param name="planner">The planner.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="source">The production orders.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SettleOrderCommandHandler(CostingApprovalAccess access, CostLedgerService ledgers, SettlementPlanner planner, SettlementRecorder recorder, IProductionOrderSource source, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<SettleOrderCommand, SettlementPlan>
{
    /// <inheritdoc/>
    public Task<SettlementPlan> Handle(SettleOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SettlementPlan> HandleCoreAsync(SettleOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await ledgers.OrderAsync(request.OrderId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanSettleAsync(cancellationToken).ConfigureAwait(false);
        if (string.Equals(order.Status, "closed", StringComparison.Ordinal))
        {
            throw CostingErrors.OrderAlreadySettled(order.Number);
        }

        if (!string.Equals(order.Status, "completed", StringComparison.Ordinal))
        {
            throw CostingErrors.OrderNotCompleted(order.Number, order.Status);
        }

        var ledger = await ledgers.EnsureAsync(order, cancellationToken).ConfigureAwait(false);
        if (string.Equals(ledger.Status, LedgerContract.SettledClosed, StringComparison.Ordinal))
        {
            throw CostingErrors.OrderAlreadySettled(order.Number);
        }

        CostLedgerService.Reconcile(ledger, order);
        var plan = await planner.PlanAsync(order, ledger, request.ValuationMethod.Value ?? ledger.ValuationMethod, cancellationToken).ConfigureAwait(false);
        var date = request.PostingDate.Value ?? DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var receipts = plan.CoProducts
            .Where(c => c.AllocatedCost > 0m && c.Quantity > 0m)
            .Select(c => new CoProductReceipt(c.ItemId, c.Quantity, c.AllocatedCost, c.UnitCost))
            .ToList();
        var residual = LedgerContract.Amount(plan.WipBefore - receipts.Sum(r => r.AllocatedCost));
        var result = await source.SettleAsync(new(order.Id, date, plan.ValuationMethod, residual, plan.TotalVariance, receipts), cancellationToken).ConfigureAwait(false);
        var journal = await recorder.RecordAsync(ledger, plan, new(order.Id, date, plan.ValuationMethod, residual, plan.TotalVariance, receipts), result, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return plan with { LedgerId = ledger.Id, JournalEntryId = journal };
    }
}
