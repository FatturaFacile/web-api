// <copyright file="SettlementPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ManufacturingCosting.Rollup;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Computes, without writing, the split of the work in progress between the main product, the co-products and the by-products, the actual unit
/// cost, the finished goods value and the variance decomposition.</summary>
/// <param name="rules">The allocation rules.</param>
/// <param name="source">The production orders.</param>
public sealed class SettlementPlanner(IRepository<CoProductAllocationRule> rules, IProductionOrderSource source)
{
    /// <summary>Plans the settlement of an order.</summary>
    /// <param name="order">The order.</param>
    /// <param name="ledger">The ledger, when open.</param>
    /// <param name="method">The requested valuation method.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    public Task<SettlementPlan> PlanAsync(CostingOrder order, ProductionOrderCostLedger? ledger, string method, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return PlanCoreAsync(order, ledger, method, cancellationToken);
    }

    private static decimal Round(decimal value) => LedgerContract.Amount(value);

    /// <summary>A line for the standard and the actual cost no operation carries: one hour with the gaps as rate and cost.</summary>
    /// <param name="lines">The lines.</param>
    /// <param name="kind">labor or machine.</param>
    /// <param name="standardGap">The standard no operation carries.</param>
    /// <param name="actualGap">The actual cost no operation carries.</param>
    private static void Complete(List<TimeVarianceInput> lines, string kind, decimal standardGap, decimal actualGap)
    {
        if (Round(standardGap) != 0m || Round(actualGap) != 0m)
        {
            lines.Add(new($"{kind}_unassigned", Label: null, WorkCenterId: null, DepartmentCode: null, 60m, standardGap, 60m, actualGap));
        }
    }

    private static List<MaterialVarianceInput> Materials(CostingOrder order, decimal flex, decimal standardMaterial, decimal actualMaterial)
    {
        var materials = order.Lines.Select(line =>
        {
            var flexed = line.RequiredQuantity * flex;
            var plannedScrap = Math.Max(flexed - (line.QuantityPerUnit * order.CompletedQuantity), 0m);
            return new MaterialVarianceInput($"line:{line.Id}", line.ItemId, flexed, line.UnitCost, line.ConsumedQuantity, line.IssuedCost, plannedScrap, line.ScrappedQuantity);
        }).ToList();

        // Standard material no line carries (the planned secondary output credit) against the actual credit and the material outside the lines.
        var standardGap = standardMaterial - materials.Sum(m => Round(m.StandardQuantity * m.StandardPrice));
        var actualGap = actualMaterial - materials.Sum(m => Round(m.ActualCost));
        if (Round(standardGap) != 0m || Round(actualGap) != 0m)
        {
            materials.Add(new("joint_cost_credit", ItemId: null, 1m, standardGap, 1m, actualGap, 0m, 0m));
        }

        return materials;
    }

    private async Task<(decimal Allocated, List<CoProductShare> Rows)> CoProductsAsync(CostingOrder order, decimal jointNet, CancellationToken cancellationToken)
    {
        var output = order.CompletedQuantity;
        if (order.Bom is not { } bom || output <= 0m)
        {
            return (0m, []);
        }

        var active = await rules.ListAsync(r => r.BomId == bom.Id && r.IsActive, cancellationToken).ConfigureAwait(false);
        var outputs = BomOutputRules.Outputs(order.ItemId, bom, active)
            .Where(o => !string.Equals(o.ProductType, CostingContract.ByProduct, StringComparison.Ordinal))
            .ToList();
        if (outputs.Count < 2)
        {
            return (0m, []);
        }

        var shares = JointCostAllocator.Allocate(jointNet, outputs);
        var baseQuantity = bom.BaseQuantity > 0m ? bom.BaseQuantity : 1m;
        var rows = outputs
            .Where(o => string.Equals(o.ProductType, CostingContract.CoProduct, StringComparison.Ordinal))
            .Select(o =>
            {
                var share = shares[o.ItemId];
                var quantity = Round(o.Quantity / baseQuantity * output);
                var cost = Round(share.AllocatedCost);
                return new CoProductShare(o.ItemId, quantity, share.SharePercentage, cost, quantity > 0m ? LedgerContract.Rate(cost / quantity) : 0m);
            })
            .ToList();
        return (rows.Sum(r => r.AllocatedCost), rows);
    }

    private async Task<(List<TimeVarianceInput> Labor, List<TimeVarianceInput> Machines)> TimeLinesAsync(CostingOrder order, decimal flex, CancellationToken cancellationToken)
    {
        var found = await source.ListWorkCentersAsync([.. order.Operations.Select(o => o.WorkCenterId).Distinct()], cancellationToken).ConfigureAwait(false);
        var centers = found.ToDictionary(c => c.Id);
        var labor = new List<TimeVarianceInput>();
        var machines = new List<TimeVarianceInput>();
        foreach (var operation in order.Operations.OrderBy(o => o.Sequence))
        {
            _ = centers.TryGetValue(operation.WorkCenterId, out var center);
            var label = $"{operation.Code} · {operation.Name}".Trim(' ', '·');
            labor.Add(new($"operation:{operation.Id}", label, operation.WorkCenterId, center?.DepartmentCode, operation.PlannedLaborMinutes * flex, operation.LaborRate, operation.ActualLaborMinutes, operation.ActualLaborCost));

            var setup = center?.HourlySetupRate ?? 0m;
            var run = center?.HourlyRunRate ?? 0m;
            var plannedMinutes = operation.PlannedSetupMinutes + operation.PlannedRunMinutes;
            var plannedCost = (operation.PlannedSetupMinutes / 60m * setup) + (operation.PlannedRunMinutes / 60m * run);
            var actualCost = (operation.ActualSetupMinutes / 60m * setup) + (operation.ActualRunMinutes / 60m * run);
            if (plannedCost <= 0m && actualCost <= 0m)
            {
                continue;
            }

            var rate = plannedMinutes > 0m ? plannedCost * 60m / plannedMinutes : 0m;
            machines.Add(new($"machine:{operation.Id}", label, operation.WorkCenterId, center?.DepartmentCode, plannedMinutes * flex, rate, operation.ActualSetupMinutes + operation.ActualRunMinutes, Round(actualCost)));
        }

        return (labor, machines);
    }

    private async Task<SettlementPlan> PlanCoreAsync(CostingOrder order, ProductionOrderCostLedger? ledger, string method, CancellationToken cancellationToken)
    {
        var output = order.CompletedQuantity;
        var flex = order.TargetQuantity > 0m ? output / order.TargetQuantity : 0m;
        var machineActual = Math.Min(ledger?.ActualMachineCost ?? 0m, order.ActualOverheadCost);
        var overheadApplied = order.ActualOverheadCost - machineActual;
        var byProduct = ledger?.ByProductScrapCredit ?? 0m;
        var (allocated, coProducts) = await CoProductsAsync(order, order.ActualCost - byProduct, cancellationToken).ConfigureAwait(false);
        var mainActual = Round(order.ActualCost - byProduct - allocated);

        var standardOverhead = order.StandardUnitOverheadCost * output;
        var machineStandard = Math.Min((ledger?.PlannedMachineCost ?? 0m) * flex, standardOverhead);
        var standardTotal = Round(order.StandardUnitCost * output);

        var (labor, machines) = await TimeLinesAsync(order, flex, cancellationToken).ConfigureAwait(false);
        Complete(labor, "labor", (order.StandardUnitLaborCost * output) - labor.Sum(l => Round(l.StandardMinutes / 60m * l.StandardRate)), order.ActualLaborCost - labor.Sum(l => Round(l.ActualCost)));
        Complete(machines, "machine", machineStandard - machines.Sum(l => Round(l.StandardMinutes / 60m * l.StandardRate)), machineActual - machines.Sum(l => Round(l.ActualCost)));

        var lines = VarianceCalculator.Decompose(
            new(
                Materials(order, flex, order.StandardUnitMaterialCost * output, order.ActualMaterialCost - byProduct - allocated),
                labor,
                machines,
                order.StandardUnitSubcontractCost * output,
                order.ActualSubcontractCost,
                standardOverhead - machineStandard,
                overheadApplied),
            mainActual - standardTotal);
        var totals = VarianceCalculator.Total(lines);
        var variance = Round(totals.TotalVariance);
        var wipBefore = Round(order.WipBalance);
        var effective = string.Equals(method, LedgerContract.ActualCost, StringComparison.Ordinal) && output > 0m ? LedgerContract.ActualCost : LedgerContract.StandardCost;

        return new()
        {
            ProductionOrderId = order.Id,
            OrderNumber = order.Number,
            ValuationMethod = effective,
            RequestedMethod = method,
            OutputQuantity = output,
            TargetQuantity = order.TargetQuantity,
            Actual = new(Round(order.ActualMaterialCost), Round(order.ActualLaborCost), Round(machineActual), Round(order.ActualSubcontractCost), Round(overheadApplied), Round(order.ActualCost), Round(byProduct), Round(allocated), mainActual),
            StandardForOutput = standardTotal,
            ReceivedValue = Round(order.ReceivedValue),
            WipBefore = wipBefore,
            ResidualAfterCoProducts = Round(wipBefore - allocated),
            ActualUnitCost = output > 0m ? LedgerContract.Rate(mainActual / output) : 0m,
            StandardUnitCost = LedgerContract.Rate(order.StandardUnitCost),
            FinishedGoodsValue = string.Equals(effective, LedgerContract.ActualCost, StringComparison.Ordinal) ? mainActual : standardTotal,
            TotalVariance = variance,
            CoProducts = coProducts,
            VarianceLines = lines,
            VarianceTotals = totals,
            IdentityHolds = standardTotal + variance == mainActual && Math.Abs(totals.ActualCost - mainActual) <= 0.05m,
        };
    }
}
