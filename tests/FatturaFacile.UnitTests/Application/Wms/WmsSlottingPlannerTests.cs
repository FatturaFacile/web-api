// <copyright file="WmsSlottingPlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.SlottingRecommendations;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Application.Wms;

public sealed class WmsSlottingPlannerTests
{
    private static readonly Guid Warehouse = Guid.CreateVersion7();
    private static readonly Guid Zone = Guid.CreateVersion7();

    [Fact]
    public void TheClassification_RanksTheItemsBySharedPicks()
    {
        var busy = Id(0x0a);
        var steady = Id(0x0b);
        var tied = Id(0x0c);
        var idle = Id(0x0d);
        var picks = new Dictionary<Guid, int> { [busy] = 80, [steady] = 15, [tied] = 5 };

        var classes = SlottingPlanner.Classify(picks, [idle, tied, busy, steady]);

        Assert.Equal([(busy, "A"), (steady, "B"), (tied, "C"), (idle, "C")], classes);
        Assert.Equal([(idle, "C")], SlottingPlanner.Classify(new Dictionary<Guid, int>(), [idle]));
        Assert.Empty(SlottingPlanner.Classify(picks, []));
        Assert.Throws<ArgumentNullException>(() => SlottingPlanner.Classify(null!, []));
        Assert.Throws<ArgumentNullException>(() => SlottingPlanner.Classify(picks, null!));
    }

    [Fact]
    public void TheClassification_BreaksTiesByIdentifier()
    {
        var first = Id(0x01);
        var second = Id(0x02);
        var picks = new Dictionary<Guid, int> { [first] = 5, [second] = 5 };

        var classes = SlottingPlanner.Classify(picks, [second, first]);

        Assert.Equal([(first, "A"), (second, "A")], classes);
    }

    [Fact]
    public void TheVelocity_IsCutToFourDecimals()
    {
        Assert.Equal(0.2666m, SlottingPlanner.Velocity(8, 30));
        Assert.Equal(0m, SlottingPlanner.Velocity(0, 30));
        Assert.Equal(2m, SlottingPlanner.Velocity(60, 30));
    }

    [Fact]
    public void ThePlan_MovesAnItemOutOfTheWrongTypeOfBin()
    {
        var fast = Guid.CreateVersion7();
        var slow = Guid.CreateVersion7();
        var storage = Bin("S1", "storage", 3);
        var near = Bin("P1", "picking", 1);
        var far = Bin("P2", "picking", 2);
        var locked = Bin("P0", "picking", 0, isLocked: true);
        var holding = Bin("P3", "picking", 4);
        var bulkNear = Bin("K1", "bulk", 5);
        var bulkFar = Bin("K2", "bulk", 9);
        var bulkNone = Bin("K3", "bulk", null);

        var plan = SlottingPlanner.Plan(
            [storage, near, far, locked, holding, bulkNear, bulkFar, bulkNone],
            [new SlottingStockRow(fast, storage.BinId, 6m), new SlottingStockRow(fast, storage.BinId, 4m), new SlottingStockRow(slow, holding.BinId, 7m)],
            new Dictionary<Guid, int> { [fast] = 8 },
            [],
            30);

        Assert.Equal((2, 2, 0), (plan.AnalysedItems, plan.Moves.Count, plan.WithoutFreeBin));
        var fastMove = plan.Moves.Single(m => m.StockItemId == fast);
        Assert.Equal(("A", 0.2666m, storage.BinId, "storage", near.BinId, "picking", null), (fastMove.AbcClass, fastMove.Velocity, fastMove.FromBinId, fastMove.FromBinType, fastMove.ToBinId, fastMove.TargetBinType, fastMove.RuleId));
        var slowMove = plan.Moves.Single(m => m.StockItemId == slow);
        Assert.Equal(("C", holding.BinId, bulkNone.BinId), (slowMove.AbcClass, slowMove.FromBinId, slowMove.ToBinId));
    }

    [Fact]
    public void ThePlan_SkipsItemsAlreadyInTheRightBin_AndCountsTheOnesWithoutAFreeBin()
    {
        var picked = Guid.CreateVersion7();
        var parked = Guid.CreateVersion7();
        var picking = Bin("P1", "picking", 1);
        var storage = Bin("S1", "storage", 2);

        var plan = SlottingPlanner.Plan(
            [picking, storage],
            [new SlottingStockRow(picked, picking.BinId, 1m), new SlottingStockRow(parked, storage.BinId, 1m)],
            new Dictionary<Guid, int> { [picked] = 9, [parked] = 1 },
            [],
            30);

        Assert.Empty(plan.Moves);
        Assert.Equal((2, 0), (plan.AnalysedItems, plan.WithoutFreeBin));
        var noBulk = SlottingPlanner.Plan([picking], [new SlottingStockRow(picked, picking.BinId, 1m)], new Dictionary<Guid, int>(), [], 30);
        Assert.Equal((0, 1), (noBulk.Moves.Count, noBulk.WithoutFreeBin));
    }

    [Fact]
    public void ThePlan_LetsTheFirstMatchingRuleChooseTheTarget()
    {
        var item = Guid.CreateVersion7();
        var elsewhere = Guid.CreateVersion7();
        var holding = Bin("S1", "storage", 1);
        var wrongZone = Bin("K1", "bulk", 1, zone: elsewhere);
        var rightZone = Bin("K2", "bulk", 2);
        var unrelated = new SlottingRule(Warehouse, "Class C", new SlottingRuleSelection("C", null, null), new SlottingRuleTarget("staging", null, 1), true, null);
        var tooFast = new SlottingRule(Warehouse, "Too fast", new SlottingRuleSelection(null, 5m, null), new SlottingRuleTarget("staging", null, 2), true, null);
        var tooSlow = new SlottingRule(Warehouse, "Too slow", new SlottingRuleSelection(null, null, 0.1m), new SlottingRuleTarget("staging", null, 3), true, null);
        var matching = new SlottingRule(Warehouse, "Class A in a zone", new SlottingRuleSelection("A", 0.2m, 1m), new SlottingRuleTarget("bulk", Zone, 4), true, null);

        var plan = SlottingPlanner.Plan(
            [holding, wrongZone, rightZone],
            [new SlottingStockRow(item, holding.BinId, 5m)],
            new Dictionary<Guid, int> { [item] = 8 },
            [unrelated, tooFast, tooSlow, matching],
            30);

        var move = Assert.Single(plan.Moves);
        Assert.Equal((rightZone.BinId, "bulk", (Guid?)matching.Id), (move.ToBinId, move.TargetBinType, move.RuleId));
        var zoneOnly = SlottingPlanner.Plan(
            [Bin("K9", "bulk", 1, zone: Zone), wrongZone],
            [new SlottingStockRow(item, wrongZone.BinId, 5m)],
            new Dictionary<Guid, int> { [item] = 8 },
            [matching],
            30);
        var moved = Assert.Single(zoneOnly.Moves);
        Assert.Equal("bulk", moved.TargetBinType);
        Assert.Throws<ArgumentNullException>(() => SlottingPlanner.Plan(null!, [], new Dictionary<Guid, int>(), [], 30));
        Assert.Throws<ArgumentNullException>(() => SlottingPlanner.Plan([], null!, new Dictionary<Guid, int>(), [], 30));
        Assert.Throws<ArgumentNullException>(() => SlottingPlanner.Plan([], [], null!, [], 30));
        Assert.Throws<ArgumentNullException>(() => SlottingPlanner.Plan([], [], new Dictionary<Guid, int>(), null!, 30));
    }

    [Fact]
    public void ThePlan_GivesEachFreeBinToOneItemAtMost()
    {
        var first = Guid.CreateVersion7();
        var second = Guid.CreateVersion7();
        var storage = Bin("S1", "storage", 9);
        var onlyPicking = Bin("P1", "picking", 1);

        var plan = SlottingPlanner.Plan(
            [storage, onlyPicking],
            [new SlottingStockRow(first, storage.BinId, 1m), new SlottingStockRow(second, storage.BinId, 1m)],
            new Dictionary<Guid, int> { [first] = 50, [second] = 49 },
            [],
            30);

        var move = Assert.Single(plan.Moves);
        Assert.Equal((first, onlyPicking.BinId), (move.StockItemId, move.ToBinId));
        Assert.Equal(1, plan.WithoutFreeBin);
    }

    [Fact]
    public void TheErrors_CarryTheirCodesAndParameters()
    {
        Assert.Equal(WmsErrors.WaveNotFoundCode, WmsErrors.WaveNotFound().Code);
        Assert.Equal(WmsErrors.WaveRuleInactiveCode, WmsErrors.WaveRuleInactive().Code);
        Assert.Equal(WmsErrors.WaveNotEnoughTasksCode, WmsErrors.WaveNotEnoughTasks(1, 2).Code);
        Assert.Equal(WmsErrors.WaveTasksOpenCode, WmsErrors.WaveTasksOpen(3).Code);
        Assert.Equal(WmsErrors.WaveWorkStartedCode, WmsErrors.WaveWorkStarted().Code);
        Assert.Equal(WmsErrors.WaveInvalidTransitionCode, WmsErrors.WaveInvalidTransition("completed").Code);
        Assert.Equal(WmsErrors.SlottingRecommendationNotFoundCode, WmsErrors.SlottingRecommendationNotFound().Code);
        Assert.Equal(WmsErrors.SlottingNotPendingCode, WmsErrors.SlottingNotPending("accepted").Code);
        Assert.Equal(WmsErrors.SlottingStockMovedCode, WmsErrors.SlottingStockMoved().Code);
        Assert.Equal(WmsErrors.TaskBinLockedCode, WmsErrors.TaskBinLocked("P1").Code);
        Assert.Equal(WmsErrors.TaskBinOtherWarehouseCode, WmsErrors.TaskBinOtherWarehouse("source_bin_id").Code);
        Assert.Equal(WmsErrors.LoadUnitNotFoundCode, WmsErrors.LoadUnitNotFound().Code);
        Assert.Equal(WmsErrors.LoadUnitNotEmptyCode, WmsErrors.LoadUnitNotEmpty().Code);
        Assert.Equal(WmsErrors.LoadUnitBinOtherWarehouseCode, WmsErrors.LoadUnitBinOtherWarehouse("P1").Code);
        Assert.Contains("1", WmsErrors.WaveNotEnoughTasks(1, 2).Message, StringComparison.Ordinal);
        Assert.Contains("3", WmsErrors.WaveTasksOpen(3).Message, StringComparison.Ordinal);
    }

    private static Guid Id(byte last) => new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, last);

    private static WmsBinPlacement Bin(string code, string type, int? sequence, bool isLocked = false, Guid? zone = null) =>
        new(Guid.CreateVersion7(), code, "BC-" + code, type, isLocked, sequence, zone ?? Zone, Warehouse);
}
