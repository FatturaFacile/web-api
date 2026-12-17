// <copyright file="MrpEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Engine;
using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The pure MRP engine: netting, lot sizing, calendars, advice and capacity.</summary>
public sealed class MrpEngineTests
{
    private static readonly DateOnly Monday = new(2026, 3, 2);

    [Theory]
    [InlineData("LotForLot", 7)]
    [InlineData("MinimumOrderQuantity", 10)]
    [InlineData("OrderMultiple", 12)]
    [InlineData("EconomicOrderQuantity", 28)]
    [InlineData("FixedDaysOfSupply", 40)]
    public void LotRules_SizeTheOrder(string rule, int expected)
    {
        var item = Item("A", "buy") with { LotRule = rule, MinimumLot = 10, Multiple = 4, EconomicQuantity = 25 };

        Assert.Equal(expected, LotSizing.OrderQuantity(item, 7, 40));
    }

    [Fact]
    public void Scrap_IsAddedAndRemoved()
    {
        Assert.Equal(11m, LotSizing.WithScrap(10, 10));
        Assert.Equal(10m, LotSizing.GoodOutput(11, 10));
    }

    [Fact]
    public void Make_ExplodesIntoDependentDemand_AndSchedules()
    {
        var child = Item("C", "buy") with { LeadTimeDays = 2 };
        var center = Guid.NewGuid();
        var parent = Item("P", "make") with
        {
            Components = [new MrpBomLine(child.Id, 2, 0)],
            Operations = [new RoutingStep(10, center, 60, 60)],
        };
        var need = Monday.AddDays(10);

        var result = MrpCalculator.Calculate(Snapshot(
            [parent, child],
            [new DemandLine(MrpVocabulary.DemandSalesOrderLine, "so", parent.Id, need, 5)],
            calendars: [Week(center, 120)]));

        var make = result.Proposals.Single(p => p.ItemId == parent.Id);
        var buy = result.Proposals.Single(p => p.ItemId == child.Id);
        Assert.Equal(1, result.MaxLowLevelCode);
        Assert.Equal(10m, buy.SuggestedQty);
        Assert.Equal(make.Id.ToString(), buy.Pegging[0].Id);
        Assert.Equal(360, result.Blocks.Sum(b => b.Minutes));
        Assert.Equal(center, make.WorkCenterId);
    }

    [Fact]
    public void Cycle_IsRefused()
    {
        var a = Item("A", "make");
        var b = Item("B", "make") with { Components = [new MrpBomLine(a.Id, 1, 0)] };
        var cyclic = a with { Components = [new MrpBomLine(b.Id, 1, 0)] };

        var error = Assert.Throws<BomCycleException>(() => MrpCalculator.Calculate(Snapshot([cyclic, b], [])));
        Assert.Contains("cycle", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(20, MrpVocabulary.ExpediteProposal)]
    [InlineData(1, MrpVocabulary.DeferProposal)]
    public void OpenSupply_GetsRescheduleAdvice(int arrivesIn, string expected)
    {
        var item = Item("A", "buy");

        var result = MrpCalculator.Calculate(Snapshot(
            [item],
            [new DemandLine(MrpVocabulary.DemandSalesOrderLine, "so", item.Id, Monday.AddDays(10), 5)],
            [new SupplyLine(MrpVocabulary.SupplyPurchaseOrder, "po", item.Id, Monday.AddDays(arrivesIn), 5)]));

        Assert.Contains(result.Proposals, p => string.Equals(p.Type, expected, StringComparison.Ordinal) && string.Equals(p.SupplyReference, "po", StringComparison.Ordinal));
    }

    [Fact]
    public void UnneededSupply_IsCancelled_ExceptInTransit()
    {
        var item = Item("A", "buy");

        var result = MrpCalculator.Calculate(Snapshot(
            [item],
            [],
            [
                new SupplyLine(MrpVocabulary.SupplyPurchaseOrder, "po", item.Id, Monday, 5),
                new SupplyLine(MrpVocabulary.SupplyInTransit, "to", item.Id, Monday, 5),
            ]));

        var advice = Assert.Single(result.Proposals);
        Assert.Equal(MrpVocabulary.CancelProposal, advice.Type);
    }

    [Fact]
    public void CrossBorderPurchase_SkipsShutdowns_AndAddsCustomsDays()
    {
        var item = Item("A", "buy") with { LeadTimeDays = 3, SupplierCountry = "IT", SupplierKey = "country:IT" };
        var need = Monday.AddDays(14);

        var result = MrpCalculator.Calculate(Snapshot(
            [item],
            [new DemandLine(MrpVocabulary.DemandSalesOrderLine, "so", item.Id, need, 1)],
            shutdowns: [new ShutdownRange("country:IT", need.AddDays(-4), need.AddDays(-3))]));

        var proposal = Assert.Single(result.Proposals);
        Assert.Contains(MrpVocabulary.CustomsLeadTimeApplied, proposal.Exceptions);
        Assert.Contains(MrpVocabulary.HolidayShiftApplied, proposal.Exceptions);
        Assert.True(proposal.ReleaseBy < need.AddDays(-5));
    }

    [Fact]
    public void Calendar_CountsForwardAroundClosuresAndWeekends()
    {
        var calendar = new PlanningCalendar([new ShutdownRange(SupplierKey: null, Monday, Monday.AddDays(1))], apply: true);

        Assert.Equal(Monday.AddDays(2), calendar.NextWorkingDay(Monday, supplier: null));
        Assert.Equal((Monday.AddDays(2), true), calendar.Add(Monday.AddDays(-1), 1, supplier: null));
        Assert.Equal((Monday.AddDays(-3), true), calendar.Subtract(Monday.AddDays(2), 1, supplier: null));
    }

    [Fact]
    public void FiniteCapacity_UsesOnlyFreeMinutes()
    {
        var calendar = Week(Guid.NewGuid(), 100);

        var segments = CapacityScheduler.Place(calendar, 150, Monday, backward: false, day => day == Monday ? 60 : 0);

        Assert.Equal([new MrpSegment(Monday, 40), new MrpSegment(Monday.AddDays(1), 100), new MrpSegment(Monday.AddDays(2), 10)], segments);
    }

    [Fact]
    public void CenterWithoutCapacity_TakesEverythingOnTheAnchor()
    {
        var calendar = new WorkCenterCalendar(Guid.NewGuid(), [], new Dictionary<DateOnly, int>());

        var segments = CapacityScheduler.Place(calendar, 90, Monday, backward: true, booked: null);

        Assert.Equal([new MrpSegment(Monday, 90)], segments);
    }

    private static ItemPlanningData Item(string code, string procurement) =>
        new(Guid.NewGuid(), code, procurement, 0, 0, 0, 0, 0, MrpVocabulary.LotForLot, 0, 0, 0, 0, SupplierKey: null, SupplierCountry: null, CustomsDays: null, BomId: null, [], []);

    private static WorkCenterCalendar Week(Guid center, int minutes) =>
        new(center, [minutes, minutes, minutes, minutes, minutes, 0, 0], new Dictionary<DateOnly, int>());

    private static MrpSnapshot Snapshot(
        IReadOnlyList<ItemPlanningData> items,
        IReadOnlyList<DemandLine> demands,
        IReadOnlyList<SupplyLine>? supplies = null,
        IReadOnlyList<ShutdownRange>? shutdowns = null,
        IReadOnlyList<WorkCenterCalendar>? calendars = null) => new(
            new RunParameters(Monday, 60, Finite: false, Backward: true, IncludeCustoms: true, ApplyShutdowns: true, "CH"),
            items.ToDictionary(i => i.Id),
            demands,
            supplies ?? [],
            shutdowns ?? [],
            (calendars ?? []).ToDictionary(c => c.WorkCenterId),
            new Dictionary<Guid, IReadOnlyList<Guid>>(),
            []);
}
