// <copyright file="ActivityAndInventoryMathTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Abc;
using FatturaFacile.Application.IndustrialCosting.Allocation;
using FatturaFacile.Application.IndustrialCosting.Reports;
using FatturaFacile.Application.IndustrialCosting.Wip;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.IndustrialCosting;

namespace FatturaFacile.UnitTests.Application.IndustrialCosting;

/// <summary>The arithmetic of the activity based costing, the inventory valuation and the cost flow graph.</summary>
public sealed class ActivityAndInventoryMathTests
{
    [Theory]
    [InlineData(1000, 100, 10)]
    [InlineData(1000, 0, 0)]
    public void PoolRate_IsTheCostPerDriverUnit(int cost, int volume, int rate) => Assert.Equal(rate, ActivityCostMath.PoolRate(cost, volume));

    [Fact]
    public void Cost_SumsTheConsumptionOfKnownPoolsAndSplitsTheMargins()
    {
        var item = Item(100m, [Used("A", 5m), Used("A", 5m), Used("B", 3m), Used("C", 0m)]);

        var cost = ActivityCostMath.Cost(AccountingStandards.SwissBabFer, item, Pools(1000m, 100m), 100m);

        var activity = Assert.Single(cost.Activities);
        Assert.Equal(10m, activity.DriverVolume);
        Assert.Equal(100m, cost.Overhead);
        Assert.Equal(36m, cost.Structure.ExcludedAdminCommercial);
        Assert.Equal(486m, cost.Structure.FullCost);
        Assert.Equal((700m, 650m, 550m), (cost.Margin1, cost.Margin2, cost.Margin3));
        Assert.Equal(55m, cost.MarginPct);
        Assert.Equal(-35m, cost.TraditionalMarginPct);
        Assert.False(cost.ErodesMargin);
    }

    [Fact]
    public void Cost_FlagsALowMarginThatTheVolumeBasedCostingHides()
    {
        var cost = ActivityCostMath.Cost(AccountingStandards.ItalianOic13, Item(55m, [Used("A", 20m)]), Pools(100m, 10m), 10m);

        Assert.Equal(0m, cost.MarginPct);
        Assert.True(cost.ErodesMargin);
    }

    [Fact]
    public void Cost_WithoutRevenueHasNoPercentages()
    {
        var cost = ActivityCostMath.Cost(AccountingStandards.SwissBabFer, Item(0m, []), Pools(100m, 10m), 10m);

        Assert.Equal(0m, cost.MarginPct);
        Assert.False(cost.ErodesMargin);
    }

    [Theory]
    [InlineData(AccountingStandards.ItalianOic13, 135, 13.5, 25, 35)]
    [InlineData(AccountingStandards.SwissBabFer, 160, 16, 0, 60)]
    public void Valuation_FollowsTheStandard(string standard, int total, double unit, int idle, decimal overhead)
    {
        var line = new WipLineInput
        {
            ItemType = Some<string?>(WipItemTypes.WorkInProcess),
            Quantity = Some<decimal?>(10m),
            CompletionPercentage = Some<decimal?>(50m),
            DirectCostUnit = Some<decimal?>(20m),
            FixedOverheadUnit = Some<decimal?>(10m),
            VariableOverheadUnit = Some<decimal?>(2m),
            CapacityUtilization = Some<decimal?>(0.5m),
            AdminCommercialUnit = Some<decimal?>(3m),
        };

        var row = WipValuationMath.Value(standard, line);

        Assert.Equal(total, row.TotalValuation);
        Assert.Equal(Math.Round((decimal)unit, 8, MidpointRounding.ToEven), row.UnitValuation);
        Assert.Equal(idle, row.ExcludedSubActivityCost);
        Assert.Equal(overhead, row.IndirectIndustrialOverheadComponent);
        Assert.Equal(100m, row.DirectCostComponent);
        Assert.Equal(15m, row.ExcludedAdminCommercialCost);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(10, 12)]
    public void Absorb_TakesEverythingWithoutIdleCapacity(int normal, int actual) =>
        Assert.Equal(new Absorption(100m, 0m), InventoryMethodology.Absorb(AccountingStandards.ItalianOic13, 100m, normal, actual));

    [Fact]
    public void Graph_DropsCyclesUnusedNodesAndEmptyLinks()
    {
        var graph = new CostFlowGraph();
        graph.Node("a", "center", "A");
        graph.Node("b", "center", "B");
        graph.Node("b", "center", "Again");
        graph.Node("unused", "pool", "U");
        graph.Link("a", "b", 1m);
        graph.Link("a", "b", 2m);
        graph.Link("b", "a", 5m);
        graph.Link("a", "unused", 0m);

        var flow = graph.Build(Guid.Empty);

        Assert.True(graph.Has("unused"));
        Assert.Equal(["a", "b"], flow.Nodes.Select(n => n.Id));
        Assert.Equal(new CostFlowLinkDto("a", "b", 3m), Assert.Single(flow.Links));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static AbcConsumptionInput Used(string pool, decimal volume) => new() { PoolCode = Some<string?>(pool), DriverVolume = Some<decimal?>(volume) };

    private static AbcItemInput Item(decimal price, IReadOnlyList<AbcConsumptionInput> consumption) => new()
    {
        Quantity = Some<decimal?>(10m),
        SellingPrice = Some<decimal?>(price),
        DirectMaterial = Some<decimal?>(200m),
        DirectLabor = Some<decimal?>(100m),
        DirectMachine = Some<decimal?>(50m),
        Consumption = consumption,
    };

    private static Dictionary<string, AbcActivityPool> Pools(decimal cost, decimal volume) =>
        new(StringComparer.Ordinal) { ["A"] = new AbcActivityPool { Code = "A", Name = "Setup", TotalActivityCost = cost, TotalDriverVolume = volume } };
}
