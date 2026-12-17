// <copyright file="TicketDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.UnitTests.Domain.AdventureParks;

public sealed class TicketDomainTests
{
    private static readonly DateOnly Monday = new(2026, 6, 15);

    [Fact]
    public void SlotWindow_MeasuresDurationAndRejectsAnEmptyOrInvertedRange()
    {
        var window = SlotWindow.FromTimes("09:30", "11:30");

        Assert.Equal((570, 690, 120), (window.StartMinutes, window.EndMinutes, window.DurationMinutes));
        Assert.Throws<ArgumentException>(() => SlotWindow.FromTimes("10:00", "10:00"));
        Assert.Throws<ArgumentException>(() => new SlotWindow(60, 30));
        Assert.Equal(90, SlotWindow.ToMinutes("01:30:00"));
        Assert.Throws<ArgumentNullException>(() => SlotWindow.ToMinutes(null!));
        Assert.Throws<ArgumentNullException>(() => window.OverlapsWithBuffer(null!, 0));
    }

    [Theory]
    [InlineData("00:00", true)]
    [InlineData("23:59", true)]
    [InlineData("24:00", false)]
    [InlineData("12:60", false)]
    [InlineData("9:30", false)]
    [InlineData("0930", false)]
    [InlineData("ab:cd", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void SlotWindow_ValidatesTheTimeFormat(string? time, bool valid) => Assert.Equal(valid, SlotWindow.IsValidTime(time));

    [Theory]
    [InlineData(700, 720, 15, true)]
    [InlineData(705, 720, 15, false)]
    [InlineData(500, 556, 15, true)]
    [InlineData(500, 555, 15, false)]
    [InlineData(689, 700, 0, true)]
    [InlineData(690, 700, 0, false)]
    [InlineData(0, 15, 15, false)]
    public void SlotWindow_OverlapsWithBuffer_WidensTheRangeOfTheSlotByTheBuffer(int otherStart, int otherEnd, int buffer, bool overlaps) =>
        Assert.Equal(overlaps, new SlotWindow(570, 690).OverlapsWithBuffer(new SlotWindow(otherStart, otherEnd), buffer));

    [Fact]
    public void SlotTemplate_IsOpenOnItsWeekdaysWhileActive()
    {
        var everyDay = new SlotTemplate("09:00", "10:00", "RED");
        var emptyList = new SlotTemplate("09:00", "10:00", "RED") { Weekdays = [] };
        var weekend = new SlotTemplate("09:00", "10:00", "RED") { Weekdays = [6, 7] };
        var inactive = new SlotTemplate("09:00", "10:00", "RED") { IsActive = false };

        Assert.True(everyDay.IsOpenOn(Monday));
        Assert.True(emptyList.IsOpenOn(Monday));
        Assert.False(weekend.IsOpenOn(Monday));
        Assert.True(weekend.IsOpenOn(new DateOnly(2026, 6, 20)));
        Assert.True(weekend.IsOpenOn(new DateOnly(2026, 6, 21)));
        Assert.False(inactive.IsOpenOn(Monday));
        Assert.Equal(60, everyDay.Window().DurationMinutes);
        Assert.Null(everyDay.TenantId);
        everyDay.AssignTenant(Guid.Empty);
        Assert.Equal(Guid.Empty, everyDay.TenantId);
    }

    [Fact]
    public void SlotTemplate_RejectsBlankTimesAndColour()
    {
        Assert.Throws<ArgumentException>(() => new SlotTemplate(" ", "10:00", "RED"));
        Assert.Throws<ArgumentException>(() => new SlotTemplate("09:00", " ", "RED"));
        Assert.Throws<ArgumentException>(() => new SlotTemplate("09:00", "10:00", " "));
    }

    [Fact]
    public void ATicketCopiesTheSlotAndStartsBooked()
    {
        var slot = new SlotTemplate("09:30", "11:30", "BLUE");
        var ticket = new Ticket(slot, Monday, "PK-1", "tok", "Mario", 3);

        Assert.Equal((slot.Id, "09:30", "11:30", "BLUE"), (ticket.SlotTemplateId, ticket.StartTime, ticket.EndTime, ticket.WristbandColor));
        Assert.Equal((TicketStatuses.Booked, PaymentStatuses.Pending, 3), (ticket.Status, ticket.PaymentStatus, ticket.Headcount));
        Assert.Equal(120, ticket.Window().DurationMinutes);
        Assert.True(ticket.HoldsStock());
        ticket.AssignTenant(Guid.Empty);
        Assert.Equal(Guid.Empty, ticket.TenantId);
        Assert.Throws<ArgumentNullException>(() => new Ticket(null!, Monday, "PK-1", "tok", "Mario", 1));
        Assert.Throws<ArgumentException>(() => new Ticket(slot, Monday, " ", "tok", "Mario", 1));
        Assert.Throws<ArgumentException>(() => new Ticket(slot, Monday, "PK-1", " ", "Mario", 1));
        Assert.Throws<ArgumentException>(() => new Ticket(slot, Monday, "PK-1", "tok", " ", 1));
    }

    [Fact]
    public void TheLifeCycleWalksBookedToReturned()
    {
        var ticket = NewTicket();

        ticket.TransitionTo(TicketStatuses.WaiverSigned);
        ticket.Equip();
        ticket.StartCourse();
        ticket.MarkReturned();

        Assert.Equal(TicketStatuses.Returned, ticket.Status);
        Assert.False(ticket.HoldsStock());
    }

    [Theory]
    [InlineData(TicketStatuses.Booked, TicketStatuses.WaiverSigned, true)]
    [InlineData(TicketStatuses.Booked, TicketStatuses.NoShow, true)]
    [InlineData(TicketStatuses.Booked, TicketStatuses.Equipped, false)]
    [InlineData(TicketStatuses.WaiverSigned, TicketStatuses.Equipped, true)]
    [InlineData(TicketStatuses.WaiverSigned, TicketStatuses.NoShow, true)]
    [InlineData(TicketStatuses.WaiverSigned, TicketStatuses.OnCourse, false)]
    [InlineData(TicketStatuses.Equipped, TicketStatuses.OnCourse, true)]
    [InlineData(TicketStatuses.Equipped, TicketStatuses.Returned, true)]
    [InlineData(TicketStatuses.Equipped, TicketStatuses.NoShow, false)]
    [InlineData(TicketStatuses.OnCourse, TicketStatuses.Returned, true)]
    [InlineData(TicketStatuses.OnCourse, TicketStatuses.NoShow, false)]
    [InlineData(TicketStatuses.Returned, TicketStatuses.Booked, false)]
    [InlineData(TicketStatuses.NoShow, TicketStatuses.WaiverSigned, false)]
    public void TheLifeCycleAllowsOnlyTheDocumentedChanges(string from, string to, bool allowed) =>
        Assert.Equal(allowed, TicketStatuses.CanTransition(from, to));

    [Fact]
    public void AnInvalidChangeIsRefusedWithItsContext()
    {
        var ticket = NewTicket();

        var refusal = Assert.Throws<AdventureParksRuleException>(ticket.StartCourse);

        Assert.Equal("adventure_parks_invalid_transition", refusal.Code);
        Assert.Equal(TicketStatuses.Booked, refusal.Parameters["from"]);
        Assert.Equal(TicketStatuses.OnCourse, refusal.Parameters["to"]);
        Assert.False(ticket.CanTransitionTo(TicketStatuses.OnCourse));
        Assert.Equal(TicketStatuses.Booked, ticket.Status);
    }

    [Fact]
    public void ANoShowIsFinalAndFreesItsStock()
    {
        var ticket = NewTicket();

        ticket.MarkNoShow();

        Assert.False(ticket.HoldsStock());
        Assert.Throws<AdventureParksRuleException>(() => ticket.TransitionTo(TicketStatuses.WaiverSigned));
    }

    [Theory]
    [InlineData(TicketStatuses.Booked, 2, false)]
    [InlineData(TicketStatuses.WaiverSigned, 1, false)]
    [InlineData(TicketStatuses.WaiverSigned, 2, true)]
    [InlineData(TicketStatuses.WaiverSigned, 3, true)]
    [InlineData(TicketStatuses.Equipped, 2, true)]
    [InlineData(TicketStatuses.OnCourse, 2, true)]
    [InlineData(TicketStatuses.Returned, 2, false)]
    [InlineData(TicketStatuses.NoShow, 2, false)]
    public void TheDeskNeedsASignedWaiverThatCoversEveryone(string status, int participants, bool covered)
    {
        var ticket = NewTicket();
        string[] path = status switch
        {
            TicketStatuses.WaiverSigned => [TicketStatuses.WaiverSigned],
            TicketStatuses.Equipped => [TicketStatuses.WaiverSigned, TicketStatuses.Equipped],
            TicketStatuses.OnCourse => [TicketStatuses.WaiverSigned, TicketStatuses.Equipped, TicketStatuses.OnCourse],
            TicketStatuses.Returned => [TicketStatuses.WaiverSigned, TicketStatuses.Equipped, TicketStatuses.Returned],
            TicketStatuses.NoShow => [TicketStatuses.NoShow],
            _ => [],
        };
        foreach (var step in path)
        {
            ticket.TransitionTo(step);
        }

        if (covered)
        {
            ticket.AssertWaiverCovers(participants);
        }
        else
        {
            var refusal = Assert.Throws<AdventureParksRuleException>(() => ticket.AssertWaiverCovers(participants));
            Assert.Equal("waiver_missing", refusal.Code);
            Assert.Equal("PK-260615-ABCDE", refusal.Parameters["booking_code"]);
        }
    }

    [Fact]
    public void TheStatusListsAreComplete()
    {
        Assert.Equal(6, TicketStatuses.All.Count);
        Assert.Equal([TicketStatuses.Returned, TicketStatuses.NoShow], TicketStatuses.Released);
        Assert.Equal(3, PaymentStatuses.All.Count);
        Assert.Equal(4, SchoolBookingStatuses.All.Count);
        Assert.Equal(["BABY", "JUNIOR", "ADULT", "XL"], AdventureParksDefaults.BookableSizes);
        Assert.Equal(4, AdventureParksDefaults.SizeTable.Count);
        Assert.Equal(8, AdventureParksDefaults.WristbandPalette.Count);
        Assert.Equal(8, AdventureParksDefaults.AnnualCheckItems.Count);
        Assert.Equal(4, AdventureParksDefaults.WaiverLocales.Count);
    }

    [Fact]
    public void ALineParticipantAndConfigCarryTheirDefaults()
    {
        var ticketId = Guid.CreateVersion7();
        var line = new TicketLine(ticketId, PpeSizes.Adult, 2);
        var participant = new TicketParticipant(ticketId, "Anna") { IsMinor = true };
        var config = new ParkConfig();

        Assert.Equal((ticketId, PpeSizes.Adult, 2), (line.TicketId, line.Size, line.Quantity));
        Assert.Equal(("Anna", true, false), (participant.FullName, participant.IsMinor, participant.IsSigner));
        Assert.Equal((15, 15, 1, 60, "v1"), (config.BufferMinutes, config.TeacherFreeRatio, config.TeacherFreePerDisabled, config.PicnicCapacity, config.WaiverVersionId));
        Assert.Null(config.WristbandPalette);
        Assert.Throws<ArgumentException>(() => new TicketLine(ticketId, " ", 1));
        Assert.Throws<ArgumentException>(() => new TicketParticipant(ticketId, " "));
        line.AssignTenant(Guid.Empty);
        participant.AssignTenant(Guid.Empty);
        config.AssignTenant(Guid.Empty);
        Assert.Equal(Guid.Empty, line.TenantId);
        Assert.Equal(Guid.Empty, participant.TenantId);
        Assert.Equal(Guid.Empty, config.TenantId);
    }

    [Fact]
    public void AnAssignmentIsOpenUntilItIsClosedWithRoundedHours()
    {
        var assignment = new TicketPpeAssignment(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc));

        Assert.True(assignment.IsOpen);
        assignment.Close(new DateTime(2026, 6, 15, 11, 0, 0, DateTimeKind.Utc), 1.255m);

        Assert.False(assignment.IsOpen);
        Assert.Equal(1.26m, assignment.UsageHours);
        Assert.Equal(new DateTime(2026, 6, 15, 11, 0, 0, DateTimeKind.Utc), assignment.ReturnedAt);
        assignment.AssignTenant(Guid.Empty);
        Assert.Equal(Guid.Empty, assignment.TenantId);
    }

    [Fact]
    public void AWaiverRecordsTheBriefing()
    {
        var waiver = new SafetyWaiver(Guid.CreateVersion7(), "Mario", "sig", "v1", new DateTime(2026, 6, 15, 8, 0, 0, DateTimeKind.Utc));
        var instructor = Guid.CreateVersion7();

        Assert.Null(waiver.BriefingCompletedAt);
        Assert.Equal("it", waiver.Locale);
        waiver.CompleteBriefing(instructor, new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc));

        Assert.Equal(instructor, waiver.BriefingInstructorId);
        Assert.Equal(new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc), waiver.BriefingCompletedAt);
        waiver.AssignTenant(Guid.Empty);
        Assert.Equal(Guid.Empty, waiver.TenantId);
        Assert.Throws<ArgumentException>(() => new SafetyWaiver(Guid.CreateVersion7(), " ", "sig", "v1", DateTime.UtcNow));
        Assert.Throws<ArgumentException>(() => new SafetyWaiver(Guid.CreateVersion7(), "M", " ", "v1", DateTime.UtcNow));
        Assert.Throws<ArgumentException>(() => new SafetyWaiver(Guid.CreateVersion7(), "M", "sig", " ", DateTime.UtcNow));
    }

    [Fact]
    public void AnItemCountsInTheStockOnlyWhileItIsInThePark()
    {
        var available = PpeAssetTests.Asset();
        var inUse = PpeAssetTests.Asset(status: PpeStatuses.InUse);
        var maintenance = PpeAssetTests.Asset(status: PpeStatuses.MaintenanceRequired);
        var expired = PpeAssetTests.Asset(lifespan: new DateOnly(2026, 6, 14));
        var overdue = PpeAssetTests.Asset(inspectionDue: new DateOnly(2026, 6, 14));

        Assert.True(available.CountsAsStockOn(Monday));
        Assert.True(inUse.CountsAsStockOn(Monday));
        Assert.False(maintenance.CountsAsStockOn(Monday));
        Assert.False(expired.CountsAsStockOn(Monday));
        Assert.False(overdue.CountsAsStockOn(Monday));
    }

    [Fact]
    public void AssigningAnItemRentsItAndStampsTheFirstUse()
    {
        var asset = PpeAssetTests.Asset();

        asset.Assign(Monday);
        asset.Release(1m, Monday);
        asset.Assign(Monday.AddDays(1));

        Assert.Equal(PpeStatuses.InUse, asset.Status);
        Assert.Equal(Monday, asset.FirstUseDate);
    }

    [Fact]
    public void AssigningABlockedItemIsRefusedWithItsContext()
    {
        var asset = PpeAssetTests.Asset(lifespan: new DateOnly(2026, 6, 14));

        var refusal = Assert.Throws<AdventureParksRuleException>(() => asset.Assign(Monday));

        Assert.Equal("ppe_blocked", refusal.Code);
        Assert.Equal(PpeBlockReasons.LifespanExpired, refusal.Parameters["reason"]);
        Assert.Equal("AD-1", refusal.Parameters["serial_code"]);
        Assert.Equal(PpeCategories.Harness, refusal.Parameters["category"]);
        Assert.Equal(PpeStatuses.Available, refusal.Parameters["status"]);
        Assert.Equal(PpeStatuses.Available, asset.Status);
        Assert.Null(asset.FirstUseDate);
    }

    [Fact]
    public void ReleasingAnItemAddsACycleAndTheHoursAndFreesIt()
    {
        var asset = PpeAssetTests.Asset();
        asset.Assign(Monday);

        asset.Release(1.255m, Monday);
        asset.Assign(Monday);
        asset.Release(-3m, Monday);

        Assert.Equal(PpeStatuses.Available, asset.Status);
        Assert.Equal(2, asset.RentalCycleCount);
        Assert.Equal(1.26m, asset.CumulativeUsageHours);
    }

    [Fact]
    public void ReleasingAnItemWhoseLifeRanOutBlocksIt_AndLeavesAnotherStatusAlone()
    {
        var expiring = PpeAssetTests.Asset(lifespan: Monday);
        expiring.Assign(Monday);
        var broken = PpeAssetTests.Asset(status: PpeStatuses.MaintenanceRequired);

        expiring.Release(1m, Monday.AddDays(1));
        broken.Release(1m, Monday);

        Assert.Equal(PpeStatuses.ExpiredBlocked, expiring.Status);
        Assert.Equal(PpeStatuses.MaintenanceRequired, broken.Status);
        Assert.Equal(1, broken.RentalCycleCount);
    }

    [Fact]
    public void MarkWaiverSigned_RequiresEveryoneOfTheTicketAndMovesItOn()
    {
        var ticket = NewTicket(headcount: 3);

        var refusal = Assert.Throws<AdventureParksRuleException>(() => ticket.MarkWaiverSigned(2));
        Assert.Equal("headcount_mismatch", refusal.Code);
        Assert.Equal((3, 2), ((int)refusal.Parameters["expected"]!, (int)refusal.Parameters["given"]!));
        Assert.Equal(TicketStatuses.Booked, ticket.Status);

        ticket.MarkWaiverSigned(3);

        Assert.Equal(TicketStatuses.WaiverSigned, ticket.Status);
        Assert.Throws<AdventureParksRuleException>(() => ticket.MarkWaiverSigned(3));
    }

    private static Ticket NewTicket(string start = "09:30", string end = "11:30", int headcount = 2) =>
        new(new SlotTemplate(start, end, "RED"), Monday, "PK-260615-ABCDE", "token", "Mario", headcount);
}
