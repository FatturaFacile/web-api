// <copyright file="TicketBookingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Slots;
using FatturaFacile.Application.AdventureParks.Tickets;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class TicketBookingTests
{
    [Fact]
    public async Task Book_StoresTheTicketAndHoldsTheMergedHarnessesInTheStock()
    {
        var harness = new AdventureParksHarness();
        var slot = harness.AddSlot("09:30", "11:30", "BLUE");
        AddHarnesses(harness, PpeSizes.Adult, 3);
        AddHarnesses(harness, PpeSizes.Junior, 2);
        var command = Booking(slot, new TicketLineInput(PpeSizes.Junior, 1), new TicketLineInput(PpeSizes.Adult, 1), new TicketLineInput(PpeSizes.Adult, 1)) with
        {
            ContactEmail = "m@x.it",
            ContactPhone = "123",
            PaymentStatus = PaymentStatuses.Paid,
        };

        var ticket = await Booker(harness).Handle(command, default);

        var stored = Assert.Single(harness.Tickets.Added);
        Assert.Equal(1, harness.Saves);
        Assert.Equal(stored.Id, ticket.Id);
        AssertBookingCode(ticket.BookingCode);
        Assert.Equal(Ticket.PublicTokenLength, ticket.PublicToken.Length);
        Assert.Equal("/waiver/" + ticket.PublicToken, ticket.WaiverUrlPath);
        Assert.Equal((AdventureParksHarness.Today, 3, "BLUE", TicketStatuses.Booked, PaymentStatuses.Paid), (ticket.SlotDate, ticket.Headcount, ticket.WristbandColor, ticket.Status, ticket.PaymentStatus));
        Assert.Equal(new TicketSlotDto(slot.Id, "09:30", "11:30", "BLUE"), ticket.Slot);
        Assert.Equal(("Mario Rossi", "m@x.it", "123"), (ticket.ContactName, ticket.ContactEmail, ticket.ContactPhone));
        Assert.Equal([new TicketLineDto(PpeSizes.Junior, 1), new TicketLineDto(PpeSizes.Adult, 2)], harness.Lines.Added.Select(l => new TicketLineDto(l.Size, l.Quantity)));
        Assert.Equal([new TicketLineDto(PpeSizes.Junior, 1), new TicketLineDto(PpeSizes.Adult, 2)], ticket.Lines);
        Assert.False(ticket.WaiverSigned);
        Assert.False(ticket.BriefingCompleted);
        Assert.Empty(ticket.Participants);
        var stock = (await harness.Availability.LoadAsync(AdventureParksHarness.Today, default)).StockFor(slot);
        Assert.Equal(new SizeStockDto(3, 2, 1), stock[PpeSizes.Adult]);
    }

    [Fact]
    public async Task Book_DefaultsThePaymentToPending_AndDropsEmptyContactFields()
    {
        var harness = new AdventureParksHarness();
        var slot = harness.AddSlot();
        AddHarnesses(harness, PpeSizes.Adult, 1);

        var ticket = await Booker(harness).Handle(Booking(slot, new TicketLineInput(PpeSizes.Adult, 1)) with { ContactEmail = string.Empty, ContactPhone = string.Empty, PaymentStatus = string.Empty }, default);

        Assert.Equal(PaymentStatuses.Pending, ticket.PaymentStatus);
        Assert.Null(ticket.ContactEmail);
        Assert.Null(ticket.ContactPhone);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Booker(harness).Handle(null!, default));
    }

    [Fact]
    public async Task Book_AcceptsExactlyTheHarnessesLeft_AndRefusesOneMore()
    {
        var harness = new AdventureParksHarness();
        var slot = harness.AddSlot();
        AddHarnesses(harness, PpeSizes.Adult, 3);
        _ = harness.AddTicket(slot, lines: [(PpeSizes.Adult, 1)]);

        var refusal = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Booker(harness).Handle(Booking(slot, new TicketLineInput(PpeSizes.Adult, 3)), default));
        var exact = await Booker(harness).Handle(Booking(slot, new TicketLineInput(PpeSizes.Adult, 2)), default);

        Assert.Equal(AdventureParksErrors.SlotSoldOut, refusal.Code);
        Assert.Equal(PpeSizes.Adult, refusal.Parameters["size"]);
        Assert.Equal(3, refusal.Parameters["requested"]);
        Assert.Equal(2, refusal.Parameters["remaining"]);
        Assert.Equal(2, exact.Headcount);
        Assert.Single(harness.Tickets.Added);
        Assert.Equal(1, harness.Saves);
    }

    [Fact]
    public async Task Book_RefusesTheSizeThatHasNoHarnessAtAll()
    {
        var harness = new AdventureParksHarness();
        var slot = harness.AddSlot();

        var refusal = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Booker(harness).Handle(Booking(slot, new TicketLineInput(PpeSizes.Baby, 1)), default));

        Assert.Equal(0, refusal.Parameters["remaining"]);
        Assert.Empty(harness.Tickets.Added);
        Assert.Equal(0, harness.Saves);
    }

    [Fact]
    public async Task Book_RefusesAClosedSlot_AndAnUnknownOne()
    {
        var harness = new AdventureParksHarness();
        var inactive = harness.AddSlot(active: false);
        var weekend = harness.AddSlot("12:00", "13:00", weekdays: [6, 7]);

        var closed = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Booker(harness).Handle(Booking(inactive, new TicketLineInput(PpeSizes.Adult, 1)), default));
        var wrongDay = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Booker(harness).Handle(Booking(weekend, new TicketLineInput(PpeSizes.Adult, 1)), default));
        var unknown = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Booker(harness).Handle(Booking(inactive, new TicketLineInput(PpeSizes.Adult, 1)) with { SlotId = Guid.CreateVersion7() }, default));

        Assert.Equal(AdventureParksErrors.SlotClosed, closed.Code);
        Assert.Equal(inactive.Id, closed.Parameters["slot_id"]);
        Assert.Equal("2026-06-15", closed.Parameters["date"]);
        Assert.Equal(AdventureParksErrors.SlotClosed, wrongDay.Code);
        Assert.Equal((AdventureParksErrors.SlotSelectionInvalid, "slot_id"), (unknown.Code, unknown.Field));
        Assert.Empty(harness.Tickets.Added);
    }

    [Fact]
    public async Task Book_FreesTheStockOfANoShow()
    {
        var harness = new AdventureParksHarness();
        var slot = harness.AddSlot();
        AddHarnesses(harness, PpeSizes.Adult, 2);
        var first = await Booker(harness).Handle(Booking(slot, new TicketLineInput(PpeSizes.Adult, 2)), default);
        var full = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Booker(harness).Handle(Booking(slot, new TicketLineInput(PpeSizes.Adult, 1)), default));

        harness.Tickets.Items.Single(t => t.Id == first.Id).MarkNoShow();
        var again = await Booker(harness).Handle(Booking(slot, new TicketLineInput(PpeSizes.Adult, 2)), default);

        Assert.Equal(AdventureParksErrors.SlotSoldOut, full.Code);
        Assert.Equal(2, again.Headcount);
    }

    [Fact]
    public void TheCodes_FollowTheirFormats()
    {
        var code = TicketCodes.NewBookingCode(new DateOnly(2026, 6, 15));

        AssertBookingCode(code);
        var token = TicketCodes.NewPublicToken();
        Assert.Equal(40, token.Length);
        Assert.All(token, c => Assert.True(char.IsAsciiLetterOrDigit(c)));
        Assert.NotEqual(TicketCodes.NewPublicToken(), TicketCodes.NewPublicToken());
    }

    [Fact]
    public async Task Validator_AcceptsTheSmallestBookingAndTheBoundaries()
    {
        var validator = new BookTicketCommandValidator();
        var slot = Guid.CreateVersion7();
        var minimal = new BookTicketCommand { SlotId = slot, SlotDate = AdventureParksHarness.Today, ContactName = "M", Lines = [new TicketLineInput(PpeSizes.Adult, 1)] };
        var boundaries = minimal with
        {
            ContactName = new string('n', 150),
            ContactEmail = "m@example.com",
            ContactPhone = new string('1', 40),
            PaymentStatus = PaymentStatuses.Refunded,
            Lines = [.. Enumerable.Repeat(new TicketLineInput(PpeSizes.Xl, 200), 8)],
        };

        Assert.True((await validator.ValidateAsync(minimal)).IsValid);
        Assert.True((await validator.ValidateAsync(boundaries)).IsValid);
    }

    [Fact]
    public async Task Validator_ReportsEveryProblem()
    {
        var validator = new BookTicketCommandValidator();
        var invalid = new BookTicketCommand
        {
            ContactName = new string('n', 151),
            ContactEmail = "nope",
            ContactPhone = new string('1', 41),
            PaymentStatus = "Z",
            Lines = [new TicketLineInput("UNIVERSAL", 0), new TicketLineInput(null, 201), new TicketLineInput(PpeSizes.Adult, null)],
        };

        Assert.Equal(
            ["contact_email", "contact_name", "contact_phone", "lines.0.quantity", "lines.0.size", "lines.1.quantity", "lines.1.size", "lines.2.quantity", "payment_status", "slot_date", "slot_id"],
            await FailuresAsync(validator, invalid));
        Assert.Equal(["contact_name", "lines", "slot_date", "slot_id"], await FailuresAsync(validator, new BookTicketCommand()));
        Assert.Equal(["lines"], await FailuresAsync(validator, new BookTicketCommand { SlotId = Guid.CreateVersion7(), SlotDate = AdventureParksHarness.Today, ContactName = "M", Lines = [.. Enumerable.Repeat(new TicketLineInput(PpeSizes.Adult, 1), 9)] }));
    }

    [Fact]
    public async Task List_FiltersByDayAndStatusAndOrdersByDayTimeAndCode()
    {
        var harness = new AdventureParksHarness();
        var morning = harness.AddSlot("09:30", "11:30");
        var evening = harness.AddSlot("17:00", "19:00");
        var tomorrow = AdventureParksHarness.Today.AddDays(1);
        var late = harness.AddTicket(evening);
        var early = harness.AddTicket(morning);
        var next = harness.AddTicket(morning, tomorrow);
        var done = harness.AddTicket(morning, status: TicketStatuses.NoShow);
        var handler = new ListTicketsQueryHandler(harness.Reader);

        var all = await handler.Handle(new ListTicketsQuery(null, null), default);
        var day = await handler.Handle(new ListTicketsQuery("2026-06-15", string.Empty), default);
        var status = await handler.Handle(new ListTicketsQuery(string.Empty, TicketStatuses.NoShow), default);
        var none = await handler.Handle(new ListTicketsQuery("2000-01-01", null), default);

        Assert.Equal(4, all.Count);
        Assert.Equal(all.OrderBy(t => t.SlotDate).ThenBy(t => t.Slot.StartTime, StringComparer.Ordinal).ThenBy(t => t.BookingCode, StringComparer.Ordinal).Select(t => t.Id), all.Select(t => t.Id));
        Assert.Equal(next.Id, all[3].Id);
        Assert.Equal(late.Id, all[2].Id);
        Assert.Equal(3, day.Count);
        Assert.Equal([done.Id], status.Select(t => t.Id));
        Assert.Empty(none);
        Assert.Contains(early.Id, day.Select(t => t.Id));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData("2026-06-15", TicketStatuses.Booked, true)]
    [InlineData("", "", true)]
    [InlineData("15/06/2026", null, false)]
    [InlineData(null, "Z", false)]
    public async Task ListValidator_AcceptsTheKnownFilters(string? date, string? status, bool valid) =>
        Assert.Equal(valid, (await new ListTicketsQueryValidator().ValidateAsync(new ListTicketsQuery(date, status))).IsValid);

    [Fact]
    public async Task Show_ReturnsTheTicketWithItsParticipantsEquipmentAndWaiver()
    {
        var harness = new AdventureParksHarness();
        var slot = harness.AddSlot();
        var ticket = harness.AddTicket(slot, status: TicketStatuses.WaiverSigned, lines: [(PpeSizes.Junior, 1), (PpeSizes.Adult, 1)]);
        var minor = harness.AddParticipant(ticket, "Zoe", PpeSizes.Junior);
        var signer = harness.AddParticipant(ticket, "Mario", PpeSizes.Adult, signer: true);
        minor.IsMinor = true;
        minor.HeightCm = 120.5m;
        minor.WeightKg = 30m;
        minor.BirthDate = new DateOnly(2018, 1, 2);
        var harnessItem = harness.AddAsset("AD-1", configure: a => a.Size = PpeSizes.Adult);
        var helmet = harness.AddAsset("HEL-1", PpeCategories.Helmet);
        _ = harness.AddAssignment(ticket, signer, helmet, returned: true);
        _ = harness.AddAssignment(ticket, signer, harnessItem, minutes: 5);
        var waiver = harness.AddWaiver(ticket);
        waiver.CompleteBriefing(Guid.CreateVersion7(), new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc));

        var dto = await new GetTicketQueryHandler(harness.Reader).Handle(new GetTicketQuery(ticket.Id), default);

        Assert.True(dto.WaiverSigned);
        Assert.True(dto.BriefingCompleted);
        Assert.Equal(["Mario", "Zoe"], dto.Participants.Select(p => p.FullName));
        Assert.Equal([PpeSizes.Junior, PpeSizes.Adult], dto.Lines.Select(l => l.Size));
        var first = dto.Participants[0];
        Assert.Equal(["HEL-1", "AD-1"], first.Assignments.Select(a => a.SerialCode));
        Assert.Equal([PpeCategories.Helmet, PpeCategories.Harness], first.Assignments.Select(a => a.Category));
        Assert.NotNull(first.Assignments[0].ReturnedAt);
        Assert.Null(first.Assignments[1].ReturnedAt);
        var zoe = dto.Participants[1];
        Assert.Equal((true, 120.5m, 30m, new DateOnly(2018, 1, 2), PpeSizes.Junior), (zoe.IsMinor, zoe.HeightCm, zoe.WeightKg, zoe.BirthDate, zoe.Size));
        Assert.Empty(zoe.Assignments);
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetTicketQueryHandler(harness.Reader).Handle(null!, default));
    }

    [Fact]
    public async Task Show_ShowsTheWaiverOfTheTicketEvenWithoutABriefing()
    {
        var harness = new AdventureParksHarness();
        var ticket = harness.AddTicket(harness.AddSlot());
        _ = harness.AddWaiver(ticket);

        var dto = await harness.Reader.FreshAsync(ticket.Id, default);

        Assert.True(dto.WaiverSigned);
        Assert.False(dto.BriefingCompleted);
    }

    [Fact]
    public async Task Show_ReportsAnUnknownTicket()
    {
        var harness = new AdventureParksHarness();

        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => harness.Reader.FreshAsync(Guid.CreateVersion7(), default));

        Assert.Equal(AdventureParksErrors.TicketNotFound, missing.Code);
    }

    [Fact]
    public async Task ByCode_FindsTheTicketByItsCodeInAnyCaseOrByItsToken()
    {
        var harness = new AdventureParksHarness();
        var ticket = harness.AddTicket(harness.AddSlot());
        var handler = new GetTicketByCodeQueryHandler(harness.Reader);

        var lower = await handler.Handle(new GetTicketByCodeQuery("  " + ticket.BookingCode.ToLowerInvariant() + " "), default);
        var token = await handler.Handle(new GetTicketByCodeQuery(ticket.PublicToken), default);

        Assert.Equal(ticket.Id, lower.Id);
        Assert.Equal(ticket.Id, token.Id);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => harness.Reader.ByCodeOrTokenAsync(null!, default));
    }

    [Fact]
    public async Task ByCode_ReportsAnUnknownCodeWithItsContext()
    {
        var harness = new AdventureParksHarness();

        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetTicketByCodeQueryHandler(harness.Reader).Handle(new GetTicketByCodeQuery("NOPE"), default));

        Assert.Equal(AdventureParksErrors.TicketNotFound, missing.Code);
        Assert.Equal("NOPE", missing.Parameters["code"]);
        Assert.Empty(AdventureParksErrors.Ticket().Parameters);
    }

    private static BookTicketCommandHandler Booker(AdventureParksHarness harness) =>
        new(harness.Slots, harness.Availability, harness.Tickets, harness.Lines, harness.Reader, harness.UnitOfWork.Object);

    private static BookTicketCommand Booking(SlotTemplate slot, params TicketLineInput[] lines) => new()
    {
        SlotId = slot.Id,
        SlotDate = AdventureParksHarness.Today,
        ContactName = "Mario Rossi",
        Lines = lines,
    };

    private static void AddHarnesses(AdventureParksHarness harness, string size, int count)
    {
        for (var i = 0; i < count; i++)
        {
            _ = harness.AddAsset($"{size}-{i.ToString(System.Globalization.CultureInfo.InvariantCulture)}", configure: a => a.Size = size);
        }
    }

    private static void AssertBookingCode(string code)
    {
        Assert.StartsWith("PK-260615-", code, StringComparison.Ordinal);
        Assert.Equal(15, code.Length);
        Assert.All(code[10..], c => Assert.True(char.IsAsciiLetterOrDigit(c) && !char.IsAsciiLetterLower(c)));
    }

    private static async Task<string[]> FailuresAsync<T>(FluentValidation.IValidator<T> validator, T command) =>
        [.. (await validator.ValidateAsync(command)).Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
