// <copyright file="ManufacturingCostingSettlementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.ManufacturingCosting.Reports;
using FatturaFacile.Domain.ManufacturingCosting;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The variance decomposition and the statutory WIP valuation.</summary>
public sealed class ManufacturingCostingSettlementTests
{
    [Fact]
    public void Decompose_SplitsEveryCause_AndBalances()
    {
        var inputs = new VarianceInputs(
            [new("line:1", null, 10m, 3m, 12m, 40m, 1m, 2m)],
            [new("operation:1", "Cut", null, "D1", 60m, 30m, 90m, 50m)],
            [new("machine:1", "Cut", null, "D1", 60m, 20m, 30m, 12m)],
            100m,
            110m,
            50m,
            45m);

        var lines = VarianceCalculator.Decompose(inputs, 38m);
        var totals = VarianceCalculator.Total(lines);

        Assert.Equal(5, lines.Count);
        Assert.Equal(3m, totals.ScrapYieldVariance);
        Assert.Equal(4m, totals.MaterialPriceVariance);
        Assert.Equal(15m, totals.LaborEfficiencyVariance);
        Assert.Equal(5m, totals.LaborRateVariance);
        Assert.Equal(-10m, totals.MachineEfficiencyVariance);
        Assert.Equal(2m, totals.MachineRateVariance);
        Assert.Equal(10m, totals.SubcontractingVariance);
        Assert.Equal(-5m, totals.OverheadAbsorptionVariance);
        Assert.Equal(38m, totals.TotalVariance);
    }

    [Fact]
    public void Decompose_PutsTheResidueOnTheOverhead_WithoutMaterialLines()
    {
        var lines = VarianceCalculator.Decompose(new([], [], [], 0m, 0m, 0m, 0m), 0.01m);

        Assert.Equal(0.01m, lines[^1].OverheadAbsorptionVariance);
    }

    [Theory]
    [InlineData(550, 1100, 0.5)]
    [InlineData(0, 0, 0)]
    [InlineData(5000, 1100, 1)]
    public void Value_TakesTheShareStillInProgress(int wip, int cost, double share)
    {
        var ledger = new ProductionOrderCostLedger { ActualMaterialCost = cost, CurrentWipBalance = wip };

        var amounts = WipValuer.Value(ledger);

        Assert.Equal(cost * Math.Round((decimal)share, 8, MidpointRounding.ToEven), amounts.Valuation);
        Assert.Equal(cost * Math.Round((decimal)share, 8, MidpointRounding.ToEven) * 0.08m, amounts.ExcludedNonProductionCost);
    }

    [Fact]
    public async Task DefaultSource_HasNoOrders()
    {
        var source = new NoProductionOrderSource();

        Assert.Null(await source.FindOrderAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Empty(await source.ListOrdersAsync([], CancellationToken.None));
        Assert.Empty(await source.ListWorkCentersAsync([], CancellationToken.None));
        await Assert.ThrowsAsync<NotSupportedException>(() => source.PostWipAsync(new(Guid.NewGuid(), "labor_time", 1m, 0m, null, new(2027, 1, 1), "x"), CancellationToken.None));
        await Assert.ThrowsAsync<NotSupportedException>(() => source.SettleAsync(new(Guid.NewGuid(), new(2027, 1, 1), "standard_cost", 0m, 0m, []), CancellationToken.None));
    }
}
