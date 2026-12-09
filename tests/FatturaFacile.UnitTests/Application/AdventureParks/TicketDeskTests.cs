// <copyright file="TicketDeskTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Application.AdventureParks.Tickets;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class TicketDeskTests
{
    [Fact]
    public async Task Assign_HandsTheItemOutAndRentsIt()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, _) = SignedTicket(harness);
        var asset = harness.AddAsset("AD-1", configure: a => a.Size = PpeSizes.Adult);

        var dto = await Assigner(harness).Handle(Assignment(ticket, first, "AD-1"), default);

        var stored = Assert.Single(harness.Assignments.Added);
        Assert.Equal((ticket.Id, first.Id, asset.Id), (stored.TicketId, stored.ParticipantId, stored.PpeAssetId));
        Assert.Equal(harness.Clock.Object.UtcNow, stored.AssignedAt);
        Assert.Equal(PpeStatuses.InUse, asset.Status);
        Assert.Equal(AdventureParksHarness.Today, asset.FirstUseDate);
        Assert.Same(asset, Assert.Single(harness.Assets.Updated));
        Assert.Equal(TicketStatuses.WaiverSigned, dto.Status);
        Assert.Equal("AD-1", Assert.Single(dto.Participants.Single(p => p.Id == first.Id).Assignments).SerialCode);
        Assert.Equal(1, harness.Saves);
    }

    [Fact]
    public async Task Assign_EquipsTheTicketWhenEveryoneHoldsAHarness()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, second) = SignedTicket(harness);
        _ = harness.AddAsset("AD-1", configure: a => a.Size = PpeSizes.Adult);
        _ = harness.AddAsset("AD-2", configure: a => a.Size = PpeSizes.Adult);
        _ = harness.AddAsset("HEL-1", PpeCategories.Helmet);
        _ = harness.AddAsset("HEL-2", PpeCategories.Helmet);

        var afterFirst = await Assigner(harness).Handle(Assignment(ticket, first, "AD-1"), default);
        var afterHelmets = await Assigner(harness).Handle(Assignment(ticket, second, "HEL-2"), default);
        var afterSecond = await Assigner(harness).Handle(Assignment(ticket, second, "AD-2"), default);

        Assert.Equal(TicketStatuses.WaiverSigned, afterFirst.Status);
        Assert.Equal(TicketStatuses.WaiverSigned, afterHelmets.Status);
        Assert.Equal(TicketStatuses.Equipped, afterSecond.Status);
        Assert.Equal(3, harness.Assignments.Added.Count);
    }

    [Fact]
    public async Task Assign_DoesNotChangeATicketThatIsAlreadyEquipped_AndAHelmetNeverEquipsIt()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, second) = SignedTicket(harness, TicketStatuses.Equipped);
        _ = harness.AddAsset("HEL-1", PpeCategories.Helmet);

        var dto = await Assigner(harness).Handle(Assignment(ticket, second, "HEL-1"), default);

        Assert.Equal(TicketStatuses.Equipped, dto.Status);
        Assert.NotNull(first);
    }

    [Fact]
    public async Task Assign_AHelmetAsTheLastItemDoesNotEquipAWaiverSignedTicket()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, second) = SignedTicket(harness);
        var harnessItem = harness.AddAsset("AD-1", configure: a => a.Size = PpeSizes.Adult);
        _ = harness.AddAsset("HEL-1", PpeCategories.Helmet);
        _ = harness.AddAssignment(ticket, first, harnessItem);
        harnessItem.Assign(AdventureParksHarness.Today);

        var dto = await Assigner(harness).Handle(Assignment(ticket, second, "HEL-1"), default);

        Assert.Equal(TicketStatuses.WaiverSigned, dto.Status);
    }

    [Fact]
    public async Task Assign_RequiresASignedWaiverThatCoversEveryParticipant()
    {
        var harness = new AdventureParksHarness();
        var (booked, bookedFirst, _) = SignedTicket(harness, TicketStatuses.Booked);
        var partial = harness.AddTicket(harness.AddSlot("12:00", "13:00"), status: TicketStatuses.WaiverSigned, headcount: 3);
        var partialFirst = harness.AddParticipant(partial, "Solo", PpeSizes.Adult);
        _ = harness.AddAsset("AD-1", configure: a => a.Size = PpeSizes.Adult);

        var unsigned = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Assigner(harness).Handle(Assignment(booked, bookedFirst, "AD-1"), default));
        var incomplete = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Assigner(harness).Handle(Assignment(partial, partialFirst, "AD-1"), default));

        Assert.Equal(AdventureParksErrors.WaiverMissing, unsigned.Code);
        Assert.Equal(AdventureParksErrors.WaiverMissing, incomplete.Code);
        Assert.Empty(harness.Assignments.Added);
        Assert.Equal(0, harness.Saves);
    }

    [Fact]
    public async Task Assign_ReportsAnUnknownTicketParticipantOrBarcode()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, _) = SignedTicket(harness);
        _ = harness.AddAsset("AD-1", configure: a => a.Size = PpeSizes.Adult);
        var stranger = harness.AddParticipant(harness.AddTicket(harness.AddSlot("12:00", "13:00")), "Stranger");

        var noTicket = await Assert.ThrowsAsync<EntityNotFoundException>(() => Assigner(harness).Handle(Assignment(ticket, first, "AD-1") with { TicketId = Guid.CreateVersion7() }, default));
        var noParticipant = await Assert.ThrowsAsync<EntityNotFoundException>(() => Assigner(harness).Handle(Assignment(ticket, stranger, "AD-1"), default));
        var noBarcode = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Assigner(harness).Handle(Assignment(ticket, first, "ZZZ"), default));

        Assert.Equal(AdventureParksErrors.TicketNotFound, noTicket.Code);
        Assert.Equal(AdventureParksErrors.ParticipantNotFound, noParticipant.Code);
        Assert.Equal(stranger.Id, noParticipant.Parameters["participant_id"]);
        Assert.Equal(AdventureParksErrors.BarcodeUnknown, noBarcode.Code);
        Assert.Equal("ZZZ", noBarcode.Parameters["barcode"]);
        Assert.Empty(harness.Assignments.Added);
    }

    [Fact]
    public async Task Assign_BlocksForGoodAnItemThatRanOutOfLifeAndKeepsTheStatusChange()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, _) = SignedTicket(harness);
        var expired = harness.AddAsset("OLD-1", lifespan: new DateOnly(2026, 6, 14), configure: a => a.Size = PpeSizes.Adult);

        var refusal = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Assigner(harness).Handle(Assignment(ticket, first, "OLD-1"), default));

        Assert.Equal("ppe_blocked", refusal.Code);
        Assert.Equal(PpeBlockReasons.LifespanExpired, refusal.Parameters["reason"]);
        Assert.Equal(PpeStatuses.ExpiredBlocked, expired.Status);
        Assert.Same(expired, Assert.Single(harness.Assets.Updated));
        Assert.Equal(1, harness.Saves);
        Assert.Empty(harness.Assignments.Added);
    }

    [Fact]
    public async Task Assign_RefusesAnItemThatIsNotAvailable()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, _) = SignedTicket(harness);
        var rented = harness.AddAsset("AD-1", configure: AdventureParksHarness.Sized(PpeSizes.Adult, status: PpeStatuses.InUse));

        var refusal = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Assigner(harness).Handle(Assignment(ticket, first, "AD-1"), default));

        Assert.Equal(PpeBlockReasons.Status, refusal.Parameters["reason"]);
        Assert.Equal(PpeStatuses.InUse, rented.Status);
        Assert.Equal(PpeStatuses.InUse, refusal.Parameters["status"]);
    }

    [Theory]
    [InlineData(PpeSizes.Junior, PpeSizes.Adult, false)]
    [InlineData(PpeSizes.Adult, PpeSizes.Adult, true)]
    [InlineData(PpeSizes.Universal, PpeSizes.Adult, true)]
    [InlineData(PpeSizes.Adult, null, false)]
    [InlineData(PpeSizes.Universal, null, true)]
    public async Task Assign_MatchesTheSizeOfTheItemToTheParticipant(string itemSize, string? participantSize, bool accepted)
    {
        var harness = new AdventureParksHarness();
        var ticket = harness.AddTicket(harness.AddSlot(), status: TicketStatuses.WaiverSigned, headcount: 1);
        var visitor = harness.AddParticipant(ticket, "Mario", participantSize);
        _ = harness.AddWaiver(ticket);
        _ = harness.AddAsset("X-1", configure: a => a.Size = itemSize);

        if (accepted)
        {
            _ = await Assigner(harness).Handle(Assignment(ticket, visitor, "X-1"), default);
            Assert.Single(harness.Assignments.Added);
        }
        else
        {
            var refusal = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Assigner(harness).Handle(Assignment(ticket, visitor, "X-1"), default));
            Assert.Equal(AdventureParksErrors.PpeSizeMismatch, refusal.Code);
            Assert.Equal(itemSize, refusal.Parameters["ppe_size"]);
            Assert.Equal(participantSize, refusal.Parameters["participant_size"]);
            Assert.Equal("X-1", refusal.Parameters["serial_code"]);
        }
    }

    [Fact]
    public async Task Assign_RefusesASecondItemOfTheSameCategoryButAllowsAnotherCategory()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, second) = SignedTicket(harness);
        var held = harness.AddAsset("AD-1", configure: AdventureParksHarness.Sized(PpeSizes.Adult, status: PpeStatuses.InUse));
        _ = harness.AddAsset("AD-2", configure: a => a.Size = PpeSizes.Adult);
        _ = harness.AddAsset("HEL-1", PpeCategories.Helmet);
        _ = harness.AddAssignment(ticket, first, held);
        _ = harness.AddAssignment(ticket, second, held, returned: true);

        var refusal = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Assigner(harness).Handle(Assignment(ticket, first, "AD-2"), default));
        _ = await Assigner(harness).Handle(Assignment(ticket, first, "HEL-1"), default);
        _ = await Assigner(harness).Handle(Assignment(ticket, second, "AD-2"), default);

        Assert.Equal(AdventureParksErrors.PpeAlreadyAssigned, refusal.Code);
        Assert.Equal(PpeCategories.Harness, refusal.Parameters["category"]);
        Assert.Equal(2, harness.Assignments.Added.Count);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Assigner(harness).Handle(null!, default));
    }

    [Fact]
    public async Task AssignValidator_RequiresTheParticipantAndTheBarcode()
    {
        var validator = new AssignPpeCommandValidator();

        Assert.True((await validator.ValidateAsync(new AssignPpeCommand { ParticipantId = Guid.CreateVersion7(), Barcode = new string('b', 60) })).IsValid);
        Assert.Equal(["barcode", "participant_id"], await FailuresAsync(validator, new AssignPpeCommand()));
        Assert.Equal(["barcode"], await FailuresAsync(validator, new AssignPpeCommand { ParticipantId = Guid.CreateVersion7(), Barcode = new string('b', 61) }));
    }

    [Fact]
    public async Task Return_TakesEveryItemBackAndClosesTheTicket()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, second) = SignedTicket(harness, TicketStatuses.Equipped);
        var one = harness.AddAsset("AD-1", configure: AdventureParksHarness.Sized(PpeSizes.Adult, status: PpeStatuses.InUse));
        var two = harness.AddAsset("AD-2", configure: AdventureParksHarness.Sized(PpeSizes.Adult, status: PpeStatuses.InUse));
        var firstAssignment = harness.AddAssignment(ticket, first, one);
        var secondAssignment = harness.AddAssignment(ticket, second, two);

        var dto = await Returner(harness).Handle(new ReturnPpeCommand { TicketId = ticket.Id }, default);

        Assert.Equal(TicketStatuses.Returned, dto.Status);
        Assert.All(new[] { one, two }, a => Assert.Equal((PpeStatuses.Available, 1, 2m), (a.Status, a.RentalCycleCount, a.CumulativeUsageHours)));
        Assert.All(new[] { firstAssignment, secondAssignment }, a => Assert.Equal((false, 2m, harness.Clock.Object.UtcNow), (a.IsOpen, a.UsageHours, a.ReturnedAt)));
        Assert.Equal(2, harness.Assets.Updated.Count);
        Assert.Equal(2, harness.Assignments.Updated.Count);
        Assert.Equal(1, harness.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Returner(harness).Handle(null!, default));
    }

    [Fact]
    public async Task Return_UsesTheHoursThatWereSent_AndKeepsTheTicketOpenWhileSomethingIsOut()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, second) = SignedTicket(harness, TicketStatuses.OnCourse);
        var one = harness.AddAsset("AD-1", configure: AdventureParksHarness.Sized(PpeSizes.Adult, status: PpeStatuses.InUse));
        var two = harness.AddAsset("AD-2", configure: AdventureParksHarness.Sized(PpeSizes.Adult, status: PpeStatuses.InUse));
        _ = harness.AddAssignment(ticket, first, one);
        var open = harness.AddAssignment(ticket, second, two);

        var partial = await Returner(harness).Handle(new ReturnPpeCommand { TicketId = ticket.Id, Barcodes = ["AD-1"], UsageHours = 1.5m }, default);

        Assert.Equal(TicketStatuses.OnCourse, partial.Status);
        Assert.Equal((PpeStatuses.Available, 1.5m), (one.Status, one.CumulativeUsageHours));
        Assert.Equal(PpeStatuses.InUse, two.Status);
        Assert.True(open.IsOpen);
        Assert.Single(harness.Assets.Updated);

        var rest = await Returner(harness).Handle(new ReturnPpeCommand { TicketId = ticket.Id, Barcodes = [] }, default);

        Assert.Equal(TicketStatuses.Returned, rest.Status);
        Assert.Equal(2m, two.CumulativeUsageHours);
    }

    [Fact]
    public async Task Return_RefusesABarcodeThatIsNotOutOnTheTicket()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, _) = SignedTicket(harness, TicketStatuses.Equipped);
        var one = harness.AddAsset("AD-1", configure: AdventureParksHarness.Sized(PpeSizes.Adult, status: PpeStatuses.InUse));
        _ = harness.AddAsset("AD-2", configure: a => a.Size = PpeSizes.Adult);
        _ = harness.AddAssignment(ticket, first, one);

        var refusal = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Returner(harness).Handle(new ReturnPpeCommand { TicketId = ticket.Id, Barcodes = ["AD-1", "AD-2"] }, default));

        Assert.Equal(AdventureParksErrors.BarcodeUnknown, refusal.Code);
        Assert.Equal("AD-2", refusal.Parameters["barcode"]);
        Assert.Equal(PpeStatuses.InUse, one.Status);
        Assert.Equal(0, harness.Saves);
    }

    [Fact]
    public async Task Return_DoesNothingToATicketThatNeverHeldEquipment()
    {
        var harness = new AdventureParksHarness();
        var (ticket, _, _) = SignedTicket(harness, TicketStatuses.Equipped);
        var unknown = Guid.CreateVersion7();

        var dto = await Returner(harness).Handle(new ReturnPpeCommand { TicketId = ticket.Id }, default);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => Returner(harness).Handle(new ReturnPpeCommand { TicketId = unknown }, default));

        Assert.Equal(TicketStatuses.Equipped, dto.Status);
        Assert.Equal(AdventureParksErrors.TicketNotFound, missing.Code);
        Assert.Empty(harness.Assets.Updated);
    }

    [Fact]
    public async Task Return_LeavesATicketThatCannotBeReturnedAndBlocksAnItemPastItsLife()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, _) = SignedTicket(harness, TicketStatuses.WaiverSigned);
        var old = harness.AddAsset("AD-1", lifespan: new DateOnly(2026, 6, 14), configure: AdventureParksHarness.Sized(PpeSizes.Adult, status: PpeStatuses.InUse));
        _ = harness.AddAssignment(ticket, first, old);

        var dto = await Returner(harness).Handle(new ReturnPpeCommand { TicketId = ticket.Id }, default);

        Assert.Equal(TicketStatuses.WaiverSigned, dto.Status);
        Assert.Equal(PpeStatuses.ExpiredBlocked, old.Status);
    }

    [Fact]
    public async Task ReturnValidator_BoundsTheBarcodesAndTheHours()
    {
        var validator = new ReturnPpeCommandValidator();

        Assert.True((await validator.ValidateAsync(new ReturnPpeCommand())).IsValid);
        Assert.True((await validator.ValidateAsync(new ReturnPpeCommand { Barcodes = [.. Enumerable.Repeat("A", 200)], UsageHours = 24m })).IsValid);
        Assert.True((await validator.ValidateAsync(new ReturnPpeCommand { UsageHours = 0m })).IsValid);
        Assert.Equal(["barcodes", "usage_hours"], await FailuresAsync(validator, new ReturnPpeCommand { Barcodes = [.. Enumerable.Repeat("A", 201)], UsageHours = 24.5m }));
        Assert.Equal(["usage_hours"], await FailuresAsync(validator, new ReturnPpeCommand { UsageHours = -0.1m }));
        Assert.Equal(["barcodes.1"], await FailuresAsync(validator, new ReturnPpeCommand { Barcodes = ["ok", new string('b', 61)] }));
    }

    [Fact]
    public async Task Briefing_IsRecordedOnTheWaiver()
    {
        var harness = new AdventureParksHarness();
        var (ticket, _, _) = SignedTicket(harness);
        var instructor = Guid.CreateVersion7();
        var handler = new RecordBriefingCommandHandler(harness.Reader, harness.Waivers, harness.Clock.Object, harness.UnitOfWork.Object);

        var dto = await handler.Handle(new RecordBriefingCommand { TicketId = ticket.Id, InstructorId = instructor }, default);

        var waiver = Assert.Single(harness.Waivers.Items);
        Assert.True(dto.BriefingCompleted);
        Assert.Equal((instructor, harness.Clock.Object.UtcNow), (waiver.BriefingInstructorId, waiver.BriefingCompletedAt));
        Assert.Same(waiver, Assert.Single(harness.Waivers.Updated));
        Assert.Equal(1, harness.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Briefing_FollowsTheWaiver_AndNeedsAKnownTicket()
    {
        var harness = new AdventureParksHarness();
        var ticket = harness.AddTicket(harness.AddSlot());
        var handler = new RecordBriefingCommandHandler(harness.Reader, harness.Waivers, harness.Clock.Object, harness.UnitOfWork.Object);

        var noWaiver = await Assert.ThrowsAsync<AdventureParksRuleException>(() => handler.Handle(new RecordBriefingCommand { TicketId = ticket.Id, InstructorId = Guid.CreateVersion7() }, default));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RecordBriefingCommand { TicketId = Guid.CreateVersion7(), InstructorId = Guid.CreateVersion7() }, default));

        Assert.Equal(AdventureParksErrors.WaiverMissing, noWaiver.Code);
        Assert.Equal(ticket.BookingCode, noWaiver.Parameters["booking_code"]);
        Assert.Equal(AdventureParksErrors.TicketNotFound, missing.Code);
        Assert.Equal(0, harness.Saves);
    }

    [Fact]
    public async Task BriefingValidator_RequiresTheInstructor()
    {
        var validator = new RecordBriefingCommandValidator();

        Assert.True((await validator.ValidateAsync(new RecordBriefingCommand { InstructorId = Guid.CreateVersion7() })).IsValid);
        Assert.Equal(["instructor_id"], await FailuresAsync(validator, new RecordBriefingCommand()));
    }

    [Fact]
    public async Task StartCourse_SendsAnEquippedGroupOnTheCourse()
    {
        var harness = new AdventureParksHarness();
        var (equipped, _, _) = SignedTicket(harness, TicketStatuses.Equipped);
        var (booked, _, _) = SignedTicket(harness, TicketStatuses.Booked);
        var handler = new StartCourseCommandHandler(harness.Reader, harness.UnitOfWork.Object);

        var started = await handler.Handle(new StartCourseCommand(equipped.Id), default);
        var refusal = await Assert.ThrowsAsync<AdventureParksRuleException>(() => handler.Handle(new StartCourseCommand(booked.Id), default));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new StartCourseCommand(Guid.CreateVersion7()), default));

        Assert.Equal(TicketStatuses.OnCourse, started.Status);
        Assert.Equal("adventure_parks_invalid_transition", refusal.Code);
        Assert.Equal(TicketStatuses.Booked, booked.Status);
        Assert.Equal(AdventureParksErrors.TicketNotFound, missing.Code);
        Assert.Equal(1, harness.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task NoShow_FreesATicketThatHasNotStarted()
    {
        var harness = new AdventureParksHarness();
        var (booked, _, _) = SignedTicket(harness, TicketStatuses.Booked);
        var (onCourse, _, _) = SignedTicket(harness, TicketStatuses.OnCourse);
        var handler = new MarkNoShowCommandHandler(harness.Reader, harness.UnitOfWork.Object);

        var done = await handler.Handle(new MarkNoShowCommand(booked.Id), default);
        var refusal = await Assert.ThrowsAsync<AdventureParksRuleException>(() => handler.Handle(new MarkNoShowCommand(onCourse.Id), default));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new MarkNoShowCommand(Guid.CreateVersion7()), default));

        Assert.Equal(TicketStatuses.NoShow, done.Status);
        Assert.Equal(TicketStatuses.OnCourse, onCourse.Status);
        Assert.Equal("adventure_parks_invalid_transition", refusal.Code);
        Assert.Equal(AdventureParksErrors.TicketNotFound, missing.Code);
        Assert.Equal(1, harness.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task TheUsageChecker_SeesAnItemAsOutWhileAnAssignmentIsOpen()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, second) = SignedTicket(harness, TicketStatuses.Equipped);
        var out_ = harness.AddAsset("AD-1");
        var back = harness.AddAsset("AD-2");
        var never = harness.AddAsset("AD-3");
        _ = harness.AddAssignment(ticket, first, out_);
        _ = harness.AddAssignment(ticket, second, back, returned: true);
        var checker = new PpeAssignmentUsageChecker(harness.Assignments);

        Assert.True(await checker.IsOutAsync(out_.Id, default));
        Assert.False(await checker.IsOutAsync(back.Id, default));
        Assert.False(await checker.IsOutAsync(never.Id, default));
    }

    [Fact]
    public async Task DeletingAnItemOutOnATicketIsRefused_WithTheRealChecker()
    {
        var harness = new AdventureParksHarness();
        var (ticket, first, _) = SignedTicket(harness, TicketStatuses.Equipped);
        var out_ = harness.AddAsset("AD-1");
        _ = harness.AddAssignment(ticket, first, out_);
        var handler = new DeletePpeCommandHandler(harness.Lookup, harness.Assets, new PpeAssignmentUsageChecker(harness.Assignments), harness.UnitOfWork.Object);

        var refusal = await Assert.ThrowsAsync<AdventureParksRuleException>(() => handler.Handle(new DeletePpeCommand(out_.Id), default));

        Assert.Equal(AdventureParksErrors.PpeInUse, refusal.Code);
        Assert.Contains(out_, harness.Assets.Items);
    }

    private static AssignPpeCommandHandler Assigner(AdventureParksHarness harness) =>
        new(harness.Reader, harness.Participants, harness.Assets, harness.Assignments, harness.Clock.Object, harness.UnitOfWork.Object);

    private static ReturnPpeCommandHandler Returner(AdventureParksHarness harness) =>
        new(harness.Reader, harness.Assets, harness.Assignments, harness.Clock.Object, harness.UnitOfWork.Object);

    private static AssignPpeCommand Assignment(Ticket ticket, TicketParticipant participant, string barcode) =>
        new() { TicketId = ticket.Id, ParticipantId = participant.Id, Barcode = barcode };

    private static async Task<string[]> FailuresAsync<T>(FluentValidation.IValidator<T> validator, T command) =>
        [.. (await validator.ValidateAsync(command)).Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static (Ticket Ticket, TicketParticipant First, TicketParticipant Second) SignedTicket(AdventureParksHarness harness, string status = TicketStatuses.WaiverSigned)
    {
        var ticket = harness.AddTicket(harness.AddSlot("09:30", "11:30"), status: status, headcount: 2);
        var first = harness.AddParticipant(ticket, "Mario", PpeSizes.Adult, signer: true);
        var second = harness.AddParticipant(ticket, "Zoe", PpeSizes.Adult);
        _ = harness.AddWaiver(ticket);
        return (ticket, first, second);
    }
}
