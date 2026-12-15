// <copyright file="WmsPickPlanTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.PickingWaves.Planning;
using FatturaFacile.Application.Wms.PickingWaves.Routing;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Wms;

/// <summary>
/// The serpentine routing and the pick plan of a wave.
/// </summary>
public sealed class WmsPickPlanTests
{
    [Fact]
    public void Route_WalksAislesAsASerpentine_AndComesBackToTheDepot()
    {
        var points = SerpentineRouter.Place(
        [
            new RouteStop(0, "Z", "A2", 1, null, null, null, "b"),
            new RouteStop(1, "Z", "A10", 3, null, null, null, "c"),
            new RouteStop(2, "Z", "A2", 4, null, null, null, "a"),
        ]);

        var plan = SerpentineRouter.Route([.. points.Values]);

        Assert.Equal([0, 2, 1], plan.Steps.Select(s => s.Key));
        Assert.True(plan.TotalMeters > 0);
        Assert.Empty(SerpentineRouter.Route([]).Steps);
    }

    [Fact]
    public void Compare_ReadsDigitRunsAsNumbers()
    {
        Assert.True(NaturalTextComparer.Instance.Compare("a2", "A10") < 0);
        Assert.Equal(0, NaturalTextComparer.Instance.Compare("A02", "a2"));
        Assert.True(NaturalTextComparer.Instance.Compare("A", null) > 0);
    }

    [Theory]
    [InlineData("wave", 1, 3)]
    [InlineData("batch", 1, 2)]
    [InlineData("zone", 2, 3)]
    public void Build_ShapesTheTasksByStrategy(string strategy, int tasks, int lines)
    {
        var item = Guid.NewGuid();
        var near = Bin("Z1", "A1");
        var far = Bin("Z2", "A2");
        var bins = new Dictionary<Guid, PickBin> { [near.Id] = near, [far.Id] = far };
        var first = new PickPlanOrder(Guid.NewGuid(), [Row(item, near.Id, 2), Row(item, far.Id, 1)]);
        var second = new PickPlanOrder(Guid.NewGuid(), [Row(item, near.Id, 3)]);

        var plan = PickPlanBuilder.Build(strategy, [first, second], bins, new Dictionary<Guid, Guid>());

        Assert.Equal(tasks, plan.Tasks.Count);
        Assert.Equal(lines, plan.TotalLines);
        Assert.Equal(6m, plan.Tasks.SelectMany(t => t.Lines).Sum(l => l.Quantity));
        Assert.True(plan.BaselineMeters >= 0m);
    }

    [Fact]
    public void Build_WithoutSupplyIsEmpty_AndAnUnknownBinIsRefused()
    {
        var order = new PickPlanOrder(Guid.NewGuid(), [Row(Guid.NewGuid(), Guid.NewGuid(), 1)]);

        Assert.Empty(PickPlanBuilder.Build("wave", [], new Dictionary<Guid, PickBin>(), new Dictionary<Guid, Guid>()).Tasks);
        _ = Assert.Throws<BusinessRuleViolationException>(() => PickPlanBuilder.Build("wave", [order], new Dictionary<Guid, PickBin>(), new Dictionary<Guid, Guid>()));
    }

    private static PickBin Bin(string zone, string aisle) => new(Guid.NewGuid(), aisle + "-1", "BC", Guid.NewGuid(), zone, aisle, 1, null, null, null);

    private static PickSupplyRow Row(Guid item, Guid bin, decimal quantity) => new(Guid.NewGuid(), Guid.NewGuid(), item, bin, null, quantity);
}
