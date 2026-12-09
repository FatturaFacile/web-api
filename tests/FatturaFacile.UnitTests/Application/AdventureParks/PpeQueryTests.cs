// <copyright file="PpeQueryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class PpeQueryTests
{
    public static ListPpeQueryHandler Handler(AdventureParksHarness harness) => new(harness.Assets, harness.Executor, harness.Clock.Object);

    [Fact]
    public async Task List_FiltersByCategorySizeAndStatus_InSerialOrder()
    {
        var harness = new AdventureParksHarness();
        _ = harness.AddAsset("B-2", PpeCategories.Harness, configure: a => a.Size = PpeSizes.Adult);
        _ = harness.AddAsset("A-1", PpeCategories.Harness, configure: a => a.Size = PpeSizes.Junior);
        _ = harness.AddAsset("C-3", PpeCategories.Helmet, configure: a => a.Status = PpeStatuses.MaintenanceRequired);
        var handler = Handler(harness);

        var all = await handler.Handle(new ListPpeQuery(null, null, null, null), default);
        var harnesses = await handler.Handle(new ListPpeQuery(PpeCategories.Harness, null, null, null), default);
        var adults = await handler.Handle(new ListPpeQuery(null, PpeSizes.Adult, null, null), default);
        var maintenance = await handler.Handle(new ListPpeQuery(null, null, PpeStatuses.MaintenanceRequired, null), default);
        var blank = await handler.Handle(new ListPpeQuery(string.Empty, string.Empty, string.Empty, "  "), default);

        Assert.Equal(["A-1", "B-2", "C-3"], all.Select(a => a.SerialCode));
        Assert.Equal(["A-1", "B-2"], harnesses.Select(a => a.SerialCode));
        Assert.Equal(["B-2"], adults.Select(a => a.SerialCode));
        Assert.Equal(["C-3"], maintenance.Select(a => a.SerialCode));
        Assert.Equal(3, blank.Count);
        Assert.Equal(1, harness.Executor.ListCalls - 4);
    }

    [Fact]
    public async Task List_SearchesTheSerialBrandModelAndBatchIgnoringCase()
    {
        var harness = new AdventureParksHarness();
        _ = harness.AddAsset("AD-1", configure: a => a.Brand = "Petzl");
        _ = harness.AddAsset("AD-2", configure: a => a.Model = "Pro Light");
        _ = harness.AddAsset("XY-3", configure: a => a.BatchNumber = "LOT-9");
        _ = harness.AddAsset("XY-4");
        var handler = Handler(harness);

        Assert.Equal(["AD-1"], (await handler.Handle(new ListPpeQuery(null, null, null, "PETZL"), default)).Select(a => a.SerialCode));
        Assert.Equal(["AD-2"], (await handler.Handle(new ListPpeQuery(null, null, null, "pro l"), default)).Select(a => a.SerialCode));
        Assert.Equal(["XY-3"], (await handler.Handle(new ListPpeQuery(null, null, null, " lot-9 "), default)).Select(a => a.SerialCode));
        Assert.Equal(["AD-1", "AD-2"], (await handler.Handle(new ListPpeQuery(null, null, null, "ad-"), default)).Select(a => a.SerialCode));
        Assert.Empty(await handler.Handle(new ListPpeQuery(null, null, null, "nothing"), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Get_ShowsTheItemAsItIsToday_AndRefusesAnUnknownOne()
    {
        var harness = new AdventureParksHarness();
        var asset = harness.AddAsset("AD-1", lifespan: new DateOnly(2026, 6, 10), configure: a => a.PurchaseDate = new DateOnly(2026, 1, 1));
        var handler = new GetPpeQueryHandler(harness.Lookup, harness.Clock.Object);

        var dto = await handler.Handle(new GetPpeQuery(asset.Id), default);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPpeQuery(Guid.CreateVersion7()), default));

        Assert.Equal("AD-1", dto.SerialCode);
        Assert.Equal(PpeBlockReasons.LifespanExpired, dto.BlockedReason);
        Assert.False(dto.IsAssignable);
        Assert.Equal(-5, dto.LifespanRemainingDays);
        Assert.Equal(100m, dto.LifespanPercentUsed);
        Assert.Equal(AdventureParksErrors.PpeNotFound, missing.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Alerts_ListTheDeadlinesInsideTheWarningWindowBySerialCode()
    {
        var harness = new AdventureParksHarness();
        var today = AdventureParksHarness.Today;
        _ = harness.AddAsset("A1", lifespan: today.AddDays(10));
        _ = harness.AddAsset("A2", lifespan: today.AddDays(-1));
        _ = harness.AddAsset("A3", configure: a => a.NextInspectionDueDate = today.AddDays(5));
        _ = harness.AddAsset("A4", configure: a => a.NextInspectionDueDate = today.AddDays(-3));
        _ = harness.AddAsset("A5", lifespan: today.AddDays(-30), configure: a => a.Status = PpeStatuses.Decommissioned);
        _ = harness.AddAsset("A6", lifespan: today.AddDays(31));
        _ = harness.AddAsset("A7", lifespan: today.AddDays(30), configure: a => a.NextInspectionDueDate = today);
        var handler = new GetPpeAlertsQueryHandler(harness.Assets, harness.Checks, harness.Clock.Object);

        var alerts = await handler.Handle(new GetPpeAlertsQuery(), default);

        Assert.Equal(["A1", "A2", "A3", "A4", "A7", "A7"], alerts.Items.Select(i => i.SerialCode));
        Assert.Equal(
            [PpeAlertTypes.LifespanExpiring, PpeAlertTypes.LifespanExpired, PpeAlertTypes.InspectionDueSoon, PpeAlertTypes.InspectionOverdue, PpeAlertTypes.LifespanExpiring, PpeAlertTypes.InspectionDueSoon],
            alerts.Items.Select(i => i.Type));
        Assert.Equal([10, -1, 5, -3, 30, 0], alerts.Items.Select(i => i.Days));
        Assert.Equal(today.AddDays(10), alerts.Items[0].DueDate);
        Assert.Equal(PpeCategories.Harness, alerts.Items[0].Category);
        Assert.Equal(new PpeAlertCountsDto(LifespanExpiring: 2, LifespanExpired: 1, InspectionDueSoon: 2, InspectionOverdue: 1), alerts.Counts);
        Assert.False(alerts.DailyCheckDoneToday);
    }

    [Fact]
    public async Task Alerts_SayWhetherTodaysOpeningCheckIsDone()
    {
        var harness = new AdventureParksHarness();
        var handler = new GetPpeAlertsQueryHandler(harness.Assets, harness.Checks, harness.Clock.Object);
        harness.DailyChecks.Items.Add(new DailyCourseCheck(AdventureParksHarness.Today.AddDays(-1), "Luca"));

        var yesterday = await handler.Handle(new GetPpeAlertsQuery(), default);
        harness.DailyChecks.Items.Add(new DailyCourseCheck(AdventureParksHarness.Today, "Luca"));
        var today = await handler.Handle(new GetPpeAlertsQuery(), default);

        Assert.False(yesterday.DailyCheckDoneToday);
        Assert.True(today.DailyCheckDoneToday);
        Assert.Empty(today.Items);
    }

    [Fact]
    public async Task Inspections_AreListedNewestFirst_ForAnExistingItemOnly()
    {
        var harness = new AdventureParksHarness();
        var asset = harness.AddAsset("AD-1");
        foreach (var month in new[] { 1, 3, 2 })
        {
            harness.Inspections.Items.Add(new PpeInspectionLog(asset.Id, InspectionTypes.DailyVisual, InspectionOutcomes.Pass, new DateOnly(2026, month, 10)));
        }

        harness.Inspections.Items.Add(new PpeInspectionLog(Guid.CreateVersion7(), InspectionTypes.DailyVisual, InspectionOutcomes.Pass, new DateOnly(2026, 5, 1)));
        var handler = new ListPpeInspectionsQueryHandler(harness.Lookup, harness.Inspections);

        var list = await handler.Handle(new ListPpeInspectionsQuery(asset.Id), default);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ListPpeInspectionsQuery(Guid.CreateVersion7()), default));

        Assert.Equal([new DateOnly(2026, 3, 10), new DateOnly(2026, 2, 10), new DateOnly(2026, 1, 10)], list.Select(i => i.InspectedOn));
        Assert.Equal(AdventureParksErrors.PpeNotFound, missing.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }
}
