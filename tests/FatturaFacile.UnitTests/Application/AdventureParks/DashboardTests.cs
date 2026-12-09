// <copyright file="DashboardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Dashboard;
using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class DashboardTests
{
    private static readonly DateOnly Today = AdventureParksHarness.Today;

    [Fact]
    public async Task Dashboard_SummarisesTheDayTheTicketsAndTheAlerts()
    {
        var harness = new AdventureParksHarness();
        var slot = harness.AddSlot();
        _ = harness.AddTicket(slot, status: TicketStatuses.OnCourse, headcount: 4);
        _ = harness.AddTicket(slot, status: TicketStatuses.Booked, headcount: 2);
        _ = harness.AddTicket(slot, day: Today.AddDays(1), status: TicketStatuses.OnCourse, headcount: 9);
        _ = harness.AddAsset("BLOCKED", configure: a => a.Status = PpeStatuses.ExpiredBlocked);
        _ = harness.AddAsset("OVERDUE", configure: a => a.NextInspectionDueDate = Today.AddDays(-5));
        _ = harness.AddAsset("EXPIRING", lifespan: Today.AddDays(10));
        _ = harness.AddAsset("DUESOON", configure: a => a.NextInspectionDueDate = Today.AddDays(10));
        _ = harness.AddAsset("GONE", lifespan: Today.AddDays(-1), configure: a => a.Status = PpeStatuses.Decommissioned);
        var handler = Handler(harness);

        var before = await handler.Handle(new GetDashboardQuery(null), default);
        harness.DailyChecks.Items.Add(new DailyCourseCheck(Today, "Anna"));
        var after = await handler.Handle(new GetDashboardQuery("2026-06-15"), default);

        Assert.Equal(Today, before.Date);
        Assert.Single(before.Slots);
        Assert.Equal((4, 2), (before.OnCourseCount, before.TicketsToday));
        Assert.Equal(new DashboardAlertsDto(1, 1, 2, DailyCheckDone: false), before.Alerts);
        Assert.Null(before.DailyCheck);
        Assert.True(after.Alerts.DailyCheckDone);
        Assert.Equal("Anna", after.DailyCheck!.CheckedByName);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Dashboard_OfAnotherDayStartsEmpty()
    {
        var harness = new AdventureParksHarness();
        _ = harness.AddTicket(harness.AddSlot());

        var next = await Handler(harness).Handle(new GetDashboardQuery("2026-06-16"), default);

        Assert.Equal((0, 0), (next.OnCourseCount, next.TicketsToday));
    }

    [Fact]
    public async Task TheValidator_AcceptsAnEmptyOrWellFormedDateOnly()
    {
        var validator = new GetDashboardQueryValidator();

        Assert.True((await validator.ValidateAsync(new GetDashboardQuery(null))).IsValid);
        Assert.True((await validator.ValidateAsync(new GetDashboardQuery("2026-02-28"))).IsValid);
        Assert.Equal(["date"], await WorkshopTests.FailuresAsync(validator, new GetDashboardQuery("15/06/2026")));
        Assert.Equal(["date"], await WorkshopTests.FailuresAsync(validator, new GetDashboardQuery("2026-02-30")));
    }

    [Fact]
    public void TheAlertScanner_ListsTheNearDeadlinesBySerialAndCountsThemByType()
    {
        var harness = new AdventureParksHarness();
        var b = harness.AddAsset("B", lifespan: Today.AddDays(-2));
        var a = harness.AddAsset("A", lifespan: Today.AddDays(30), configure: x => x.NextInspectionDueDate = Today.AddDays(31));
        _ = harness.AddAsset("C", configure: x => x.NextInspectionDueDate = Today);

        var (items, counts) = PpeAlertScanner.Scan(harness.Assets.Items, Today);

        Assert.Equal(["A", "B", "C"], items.Select(i => i.SerialCode));
        Assert.Equal(new PpeAlertCountsDto(1, 1, 1, 0), counts);
        Assert.Equal(b.Id, items[1].PpeId);
        Assert.Equal(a.Id, items[0].PpeId);
        Assert.Throws<ArgumentNullException>(() => PpeAlertScanner.Scan(null!, Today));
    }

    [Fact]
    public void TheNewErrors_CarryTheirCodesAndContext()
    {
        var id = Guid.CreateVersion7();

        Assert.Equal(AdventureParksErrors.SchoolBookingNotFound, AdventureParksErrors.SchoolBooking().Code);
        var contact = AdventureParksErrors.ContactSelection();
        Assert.Equal(("customer_contact_id", AdventureParksErrors.ContactSelectionInvalid), (contact.Field, contact.Code));
        Assert.Equal(id, AdventureParksErrors.WorkshopNotAvailable(id).Parameters["workshop_id"]);
        var picnic = AdventureParksErrors.PicnicFull(60, 50, 20);
        Assert.Equal((60, 50, 20), ((int)picnic.Parameters["capacity"]!, (int)picnic.Parameters["taken"]!, (int)picnic.Parameters["requested"]!));
        Assert.Equal("PK-1", AdventureParksErrors.AlreadySigned("PK-1").Parameters["booking_code"]);
        Assert.Equal(AdventureParksErrors.TicketNotFound, AdventureParksErrors.InvalidLink().Code);
        Assert.IsType<EntityNotFoundException>(AdventureParksErrors.InvalidLink());
    }

    private static GetDashboardQueryHandler Handler(AdventureParksHarness harness) =>
        new(harness.Availability, harness.Tickets, harness.Assets, harness.Checks, harness.Clock.Object);
}
