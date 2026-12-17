// <copyright file="GetOrderCostSheetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Handles <see cref="GetOrderCostSheetQuery"/>.</summary>
/// <param name="ledgers">The ledgers.</param>
/// <param name="planner">The planner.</param>
/// <param name="variances">The stored variances.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOrderCostSheetQueryHandler(CostLedgerService ledgers, SettlementPlanner planner, IRepository<ProductionCostVarianceBreakdown> variances, IMapper mapper)
    : IRequestHandler<GetOrderCostSheetQuery, CostSheet>
{
    /// <inheritdoc/>
    public Task<CostSheet> Handle(GetOrderCostSheetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<CostBucket> Buckets(CostingOrder order, ProductionOrderCostLedger? ledger)
    {
        var target = order.TargetQuantity;
        (string Key, decimal Planned, decimal Actual)[] rows;
        if (ledger is null)
        {
            rows =
            [
                ("material", order.StandardUnitMaterialCost * target, order.ActualMaterialCost), ("labor", order.StandardUnitLaborCost * target, order.ActualLaborCost),
                ("machine", 0m, 0m), ("subcontracting", order.StandardUnitSubcontractCost * target, order.ActualSubcontractCost),
                ("overhead", order.StandardUnitOverheadCost * target, order.ActualOverheadCost),
            ];
        }
        else
        {
            rows =
            [
                ("material", ledger.PlannedMaterialCost, ledger.ActualMaterialCost), ("labor", ledger.PlannedLaborCost, ledger.ActualLaborCost),
                ("machine", ledger.PlannedMachineCost, ledger.ActualMachineCost), ("subcontracting", ledger.PlannedSubcontractingCost, ledger.ActualSubcontractingCost),
                ("overhead", ledger.PlannedOverheadCost, ledger.AppliedOverheadCost),
            ];
        }

        return [.. rows.Select(r => new CostBucket(r.Key, LedgerContract.Amount(r.Planned), LedgerContract.Amount(r.Actual), LedgerContract.Amount(r.Actual - r.Planned)))];
    }

    private static List<WaterfallStep> Waterfall(SettlementPlan plan, VarianceLine totals) =>
    [
        new("standard_cost", "total", plan.StandardForOutput),
        .. VarianceColumns.All.Select(column => new WaterfallStep(column.Name, "delta", column.Get(totals))),
        new("actual_cost", "total", plan.Actual!.MainProduct),
    ];

    private async Task<CostSheet> HandleCoreAsync(GetOrderCostSheetQuery request, CancellationToken cancellationToken)
    {
        var order = await ledgers.OrderAsync(request.OrderId, cancellationToken).ConfigureAwait(false);
        var ledger = await ledgers.FindAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var plan = order.IsNotStarted
            ? null
            : await planner.PlanAsync(order, ledger, ledger?.ValuationMethod ?? LedgerContract.StandardCost, cancellationToken).ConfigureAwait(false);
        var settled = string.Equals(ledger?.Status, LedgerContract.SettledClosed, StringComparison.Ordinal);
        var waterfall = new List<WaterfallStep>();
        if (plan is not null)
        {
            var stored = settled
                ? await variances.ListAsync(v => v.ProductionOrderId == order.Id && v.Scope == LedgerContract.OrderScope, cancellationToken).ConfigureAwait(false)
                : [];
            waterfall = Waterfall(plan, stored.Count > 0 ? VarianceColumns.ToLine(stored[0]) : plan.VarianceTotals!);
        }

        return new(
            new(order.Id, order.Number, order.Status, order.ItemId, order.ItemCode, order.ItemName, order.TargetQuantity, order.CompletedQuantity, order.ScrappedQuantity, order.UnitOfMeasure),
            ledger is null ? null : mapper.Map<OrderCostLedgerDto>(ledger) with { OrderStatus = order.Status },
            Buckets(order, ledger),
            ledger?.CurrentWipBalance ?? order.WipBalance,
            order.StandardUnitCost,
            plan?.ActualUnitCost ?? 0m,
            waterfall,
            plan,
            settled);
    }
}
