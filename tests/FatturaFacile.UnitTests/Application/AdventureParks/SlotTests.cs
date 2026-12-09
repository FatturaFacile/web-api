// <copyright file="SlotTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Slots;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class SlotTests
{
    [Fact]
    public async Task List_ReturnsTheSlotsByStartTimeWithTheirDuration()
    {
        var harness = new AdventureParksHarness();
        _ = harness.AddSlot("14:30", "16:30", "BLUE", [1, 3], active: false);
        _ = harness.AddSlot("09:30", "11:00");

        var slots = await new ListSlotsQueryHandler(harness.Slotting).Handle(new ListSlotsQuery(), default);

        Assert.Equal(["09:30", "14:30"], slots.Select(s => s.StartTime));
        Assert.Equal([90, 120], slots.Select(s => s.DurationMinutes));
        Assert.Equal([1, 3], slots[1].Weekdays);
        Assert.Null(slots[0].Weekdays);
        Assert.False(slots[1].IsActive);
        Assert.Equal("BLUE", slots[1].WristbandColor);
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListSlotsQueryHandler(harness.Slotting).Handle(null!, default));
        Assert.Throws<ArgumentNullException>(() => SlotDto.From(null!));
    }

    [Fact]
    public async Task Create_StoresTheSlotWithTheNextFreeColourOfThePalette()
    {
        var harness = new AdventureParksHarness();
        _ = harness.AddSlot(colour: "RED");
        _ = harness.AddSlot("12:00", "13:00", "BLUE");
        var command = NewSlot("15:00", "16:00") with
        {
            Weekdays = new Optional<IReadOnlyList<decimal>?>([5m, 1m, 5m]),
            IsActive = new Optional<bool?>(false),
        };

        var slot = await Creator(harness).Handle(command, default);

        var stored = Assert.Single(harness.Slots.Added);
        Assert.Equal(1, harness.Saves);
        Assert.Equal(("GREEN", false, 60), (slot.WristbandColor, slot.IsActive, slot.DurationMinutes));
        Assert.Equal([1, 5], slot.Weekdays);
        Assert.Equal(stored.Id, slot.Id);
    }

    [Fact]
    public async Task Create_KeepsTheColourThatWasSent_AndOpensEveryDayByDefault()
    {
        var harness = new AdventureParksHarness();

        var slot = await Creator(harness).Handle(NewSlot() with { WristbandColor = new Optional<string?>("PINK") }, default);

        Assert.Equal("PINK", slot.WristbandColor);
        Assert.True(slot.IsActive);
        Assert.Null(slot.Weekdays);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Creator(harness).Handle(null!, default));
    }

    [Fact]
    public async Task Create_WrapsAroundThePaletteWhenEveryColourIsTaken()
    {
        var harness = new AdventureParksHarness();
        foreach (var colour in AdventureParksDefaults.WristbandPalette)
        {
            _ = harness.AddSlot(colour: colour);
        }

        var slot = await Creator(harness).Handle(NewSlot(), default);

        Assert.Equal(AdventureParksDefaults.WristbandPalette[0], slot.WristbandColor);
    }

    [Fact]
    public async Task Create_UsesThePaletteOfTheParkConfiguration()
    {
        var harness = new AdventureParksHarness();
        harness.Configs.Items.Add(new ParkConfig { WristbandPalette = ["BLACK", "GOLD"] });
        _ = harness.AddSlot(colour: "BLACK");

        var slot = await Creator(harness).Handle(NewSlot(), default);

        Assert.Equal("GOLD", slot.WristbandColor);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatWereSent()
    {
        var harness = new AdventureParksHarness();
        var existing = harness.AddSlot("09:30", "11:30", "RED", [1, 2]);
        var command = new UpdateSlotCommand
        {
            Id = existing.Id,
            EndTime = new Optional<string?>("12:00"),
            WristbandColor = new Optional<string?>("BLUE"),
            IsActive = new Optional<bool?>(false),
        };

        var slot = await Updater(harness).Handle(command, default);

        Assert.Equal(("09:30", "12:00", "BLUE", false), (slot.StartTime, slot.EndTime, slot.WristbandColor, slot.IsActive));
        Assert.Equal([1, 2], slot.Weekdays);
        Assert.Equal(150, slot.DurationMinutes);
        Assert.Equal(1, harness.Saves);
    }

    [Fact]
    public async Task Update_ReplacesOrClearsTheWeekdaysWhenTheyAreSent()
    {
        var harness = new AdventureParksHarness();
        var existing = harness.AddSlot(weekdays: [1, 2]);

        var replaced = await Updater(harness).Handle(new UpdateSlotCommand { Id = existing.Id, Weekdays = new Optional<IReadOnlyList<decimal>?>([7m, 6m]) }, default);
        var cleared = await Updater(harness).Handle(new UpdateSlotCommand { Id = existing.Id, Weekdays = new Optional<IReadOnlyList<decimal>?>([]) }, default);
        var nulled = await Updater(harness).Handle(new UpdateSlotCommand { Id = existing.Id, Weekdays = new Optional<IReadOnlyList<decimal>?>(value: null) }, default);

        Assert.Equal([6, 7], replaced.Weekdays);
        Assert.Null(cleared.Weekdays);
        Assert.Null(nulled.Weekdays);
    }

    [Fact]
    public async Task Update_IgnoresANullColour()
    {
        var harness = new AdventureParksHarness();
        var existing = harness.AddSlot(colour: "RED");

        var slot = await Updater(harness).Handle(new UpdateSlotCommand { Id = existing.Id, WristbandColor = new Optional<string?>(value: null) }, default);

        Assert.Equal("RED", slot.WristbandColor);
    }

    [Fact]
    public async Task Update_RefusesASlotThatWouldEndBeforeItStarts_AndAMissingSlot()
    {
        var harness = new AdventureParksHarness();
        var existing = harness.AddSlot("09:30", "11:30");

        var inverted = await Assert.ThrowsAsync<AdventureParksRuleException>(() =>
            Updater(harness).Handle(new UpdateSlotCommand { Id = existing.Id, EndTime = new Optional<string?>("09:00") }, default));
        var late = await Assert.ThrowsAsync<AdventureParksRuleException>(() =>
            Updater(harness).Handle(new UpdateSlotCommand { Id = existing.Id, StartTime = new Optional<string?>("11:30") }, default));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Updater(harness).Handle(new UpdateSlotCommand { Id = Guid.CreateVersion7() }, default));

        Assert.Equal(AdventureParksErrors.SlotInvalid, inverted.Code);
        Assert.Equal(AdventureParksErrors.SlotInvalid, late.Code);
        Assert.Equal(AdventureParksErrors.SlotNotFound, missing.Code);
        Assert.Equal("11:30", existing.EndTime);
        Assert.Equal(0, harness.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Updater(harness).Handle(null!, default));
    }

    [Fact]
    public async Task Delete_RemovesASlotWithoutOpenBookings()
    {
        var harness = new AdventureParksHarness();
        var slot = harness.AddSlot();
        var other = harness.AddSlot("12:00", "13:00");
        _ = harness.AddTicket(slot, AdventureParksHarness.Today.AddDays(-1));
        _ = harness.AddTicket(slot, AdventureParksHarness.Today.AddDays(3), TicketStatuses.Returned);
        _ = harness.AddTicket(slot, AdventureParksHarness.Today.AddDays(3), TicketStatuses.NoShow);
        _ = harness.AddTicket(other, AdventureParksHarness.Today.AddDays(3));

        var done = await Deleter(harness).Handle(new DeleteSlotCommand(slot.Id), default);

        Assert.True(done);
        Assert.DoesNotContain(slot, harness.Slots.Items);
        Assert.Equal(1, harness.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Deleter(harness).Handle(null!, default));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public async Task Delete_RefusesASlotWithAnOpenBookingFromTodayOn(int daysAhead)
    {
        var harness = new AdventureParksHarness();
        var slot = harness.AddSlot();
        _ = harness.AddTicket(slot, AdventureParksHarness.Today.AddDays(daysAhead));

        var refusal = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Deleter(harness).Handle(new DeleteSlotCommand(slot.Id), default));

        Assert.Equal(AdventureParksErrors.SlotHasTickets, refusal.Code);
        Assert.Equal(slot.Id, refusal.Parameters["slot_id"]);
        Assert.Contains(slot, harness.Slots.Items);
        Assert.Equal(0, harness.Saves);
    }

    [Fact]
    public async Task Delete_ReportsAMissingSlot()
    {
        var harness = new AdventureParksHarness();

        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => Deleter(harness).Handle(new DeleteSlotCommand(Guid.CreateVersion7()), default));

        Assert.Equal(AdventureParksErrors.SlotNotFound, missing.Code);
    }

    [Fact]
    public async Task CreateValidator_AcceptsTheSmallestSlotAndTheBoundaries()
    {
        var validator = new CreateSlotCommandValidator();

        Assert.True((await validator.ValidateAsync(NewSlot("00:00", "23:59"))).IsValid);
        Assert.True((await validator.ValidateAsync(NewSlot() with
        {
            WristbandColor = new Optional<string?>("WHITE"),
            Weekdays = new Optional<IReadOnlyList<decimal>?>([1m, 2m, 3m, 4m, 5m, 6m, 7m]),
            IsActive = new Optional<bool?>(true),
        })).IsValid);
        Assert.True((await validator.ValidateAsync(NewSlot() with { WristbandColor = new Optional<string?>(value: null), Weekdays = new Optional<IReadOnlyList<decimal>?>(value: null) })).IsValid);
    }

    [Fact]
    public async Task CreateValidator_RequiresTheTimes()
    {
        var validator = new CreateSlotCommandValidator();

        Assert.Equal(["end_time", "start_time"], await FailuresAsync(validator, new CreateSlotCommand()));
        Assert.Equal(["end_time", "start_time"], await FailuresAsync(validator, new CreateSlotCommand { StartTime = new Optional<string?>(value: null), EndTime = new Optional<string?>(value: null) }));
    }

    [Fact]
    public async Task Validators_RefuseMalformedTimesColoursWeekdaysAndFlags()
    {
        var validator = new CreateSlotCommandValidator();
        var command = NewSlot("9:30", "25:00") with
        {
            WristbandColor = new Optional<string?>("BLACK"),
            Weekdays = new Optional<IReadOnlyList<decimal>?>([0m, 8m, 1.5m, 3m, 3m]),
            IsActive = new Optional<bool?>(value: null),
        };

        var failures = await FailuresAsync(validator, command);
        var many = await FailuresAsync(validator, NewSlot() with { Weekdays = new Optional<IReadOnlyList<decimal>?>([1m, 2m, 3m, 4m, 5m, 6m, 7m, 1m]) });

        Assert.Equal(["end_time", "is_active", "start_time", "weekdays.0", "weekdays.1", "weekdays.2", "weekdays.4", "wristband_color"], failures);
        Assert.Equal(["weekdays", "weekdays.7"], many);
    }

    [Fact]
    public async Task Validators_RefuseAnEndThatIsNotAfterTheStart()
    {
        var create = new CreateSlotCommandValidator();
        var update = new UpdateSlotCommandValidator();

        Assert.Equal(["end_time"], await FailuresAsync(create, NewSlot("10:00", "10:00")));
        Assert.Equal(["end_time"], await FailuresAsync(update, new UpdateSlotCommand { StartTime = new Optional<string?>("10:00"), EndTime = new Optional<string?>("09:59") }));
    }

    [Fact]
    public async Task UpdateValidator_AcceptsAnEmptyChange_AndRefusesANullTime()
    {
        var validator = new UpdateSlotCommandValidator();

        Assert.True((await validator.ValidateAsync(new UpdateSlotCommand())).IsValid);
        Assert.Equal(["end_time", "start_time"], await FailuresAsync(validator, new UpdateSlotCommand { StartTime = new Optional<string?>(value: null), EndTime = new Optional<string?>("nope") }));
    }

    [Fact]
    public void NormalizedWeekdays_SortsAndDeduplicates_OrReturnsNull()
    {
        var sent = NewSlot() with { Weekdays = new Optional<IReadOnlyList<decimal>?>([6m, 2m, 6m]) };

        Assert.Equal([2, 6], sent.NormalizedWeekdays());
        Assert.Null(NewSlot().NormalizedWeekdays());
        Assert.Null((NewSlot() with { Weekdays = new Optional<IReadOnlyList<decimal>?>([]) }).NormalizedWeekdays());
    }

    [Fact]
    public async Task Availability_CountsTheHarnessesThatAreInTheParkAndValidOnTheDay()
    {
        var harness = new AdventureParksHarness();
        var slot = harness.AddSlot("09:30", "11:30");
        _ = harness.AddAsset("AD-1", configure: a => a.Size = PpeSizes.Adult);
        _ = harness.AddAsset("AD-2", configure: AdventureParksHarness.Sized(PpeSizes.Adult, status: PpeStatuses.InUse));
        _ = harness.AddAsset("AD-3", configure: AdventureParksHarness.Sized(PpeSizes.Adult, status: PpeStatuses.MaintenanceRequired));
        _ = harness.AddAsset("AD-4", lifespan: new DateOnly(2026, 6, 1), configure: a => a.Size = PpeSizes.Adult);
        _ = harness.AddAsset("AD-5", configure: AdventureParksHarness.Sized(PpeSizes.Adult, nextInspection: new DateOnly(2026, 6, 1)));
        _ = harness.AddAsset("UN-1", configure: a => a.Size = PpeSizes.Universal);
        _ = harness.AddAsset("HEL-1", PpeCategories.Helmet, configure: a => a.Size = PpeSizes.Adult);
        _ = harness.AddAsset("XL-1", configure: a => a.Size = PpeSizes.Xl);

        var day = await harness.Availability.LoadAsync(AdventureParksHarness.Today, default);
        var stock = day.StockFor(slot);

        Assert.Equal(["BABY", "JUNIOR", "ADULT", "XL"], stock.Keys);
        Assert.Equal(new SizeStockDto(2, 0, 2), stock[PpeSizes.Adult]);
        Assert.Equal(new SizeStockDto(1, 0, 1), stock[PpeSizes.Xl]);
        Assert.Equal(new SizeStockDto(0, 0, 0), stock[PpeSizes.Baby]);
        Assert.Throws<ArgumentNullException>(() => day.StockFor(null!));
    }

    [Fact]
    public async Task Availability_SubtractsTheHarnessesHeldByTheSlotsThatOverlapWithTheBuffer()
    {
        var harness = new AdventureParksHarness();
        var morning = harness.AddSlot("09:30", "11:30");
        var adjacent = harness.AddSlot("11:40", "13:00");
        var far = harness.AddSlot("14:00", "15:00");
        for (var i = 0; i < 6; i++)
        {
            _ = harness.AddAsset($"AD-{i.ToString(System.Globalization.CultureInfo.InvariantCulture)}", configure: a => a.Size = PpeSizes.Adult);
        }

        _ = harness.AddTicket(morning, lines: [(PpeSizes.Adult, 2), (PpeSizes.Junior, 1)]);
        _ = harness.AddTicket(far, lines: [(PpeSizes.Adult, 1)]);
        _ = harness.AddTicket(morning, status: TicketStatuses.NoShow, lines: [(PpeSizes.Adult, 3)]);
        _ = harness.AddTicket(morning, AdventureParksHarness.Today.AddDays(1), lines: [(PpeSizes.Adult, 3)]);
        _ = harness.AddTicket(morning, lines: [("UNIVERSAL", 4)]);

        var slots = await harness.Availability.SlotsForAsync(AdventureParksHarness.Today, default);

        Assert.Equal(["09:30", "11:40", "14:00"], slots.Select(s => s.StartTime));
        Assert.Equal(new SizeStockDto(6, 2, 4), slots[0].Stock[PpeSizes.Adult]);
        Assert.Equal(new SizeStockDto(6, 2, 4), slots[1].Stock[PpeSizes.Adult]);
        Assert.Equal(new SizeStockDto(6, 1, 5), slots[2].Stock[PpeSizes.Adult]);
        Assert.Equal(1, slots[0].Stock[PpeSizes.Junior].Booked);
        Assert.Equal(0, slots[0].Stock[PpeSizes.Junior].Remaining);
        Assert.Equal(adjacent.Id, slots[1].Id);
    }

    [Fact]
    public async Task Availability_UsesTheBufferOfTheParkConfiguration()
    {
        var harness = new AdventureParksHarness();
        harness.Configs.Items.Add(new ParkConfig { BufferMinutes = 0 });
        var morning = harness.AddSlot("09:30", "11:30");
        _ = harness.AddSlot("11:30", "12:30");
        _ = harness.AddAsset("AD-1", configure: a => a.Size = PpeSizes.Adult);
        _ = harness.AddTicket(morning, lines: [(PpeSizes.Adult, 1)]);

        var slots = await harness.Availability.SlotsForAsync(AdventureParksHarness.Today, default);

        Assert.Equal(1, slots[0].Stock[PpeSizes.Adult].Booked);
        Assert.Equal(0, slots[1].Stock[PpeSizes.Adult].Booked);
    }

    [Fact]
    public async Task Availability_ReportsTheVisitorsOnTheDeskAndWhetherTheSlotIsOpen()
    {
        var harness = new AdventureParksHarness();
        var open = harness.AddSlot("09:30", "11:30");
        var weekend = harness.AddSlot("12:00", "13:00", weekdays: [6, 7]);
        _ = harness.AddTicket(open, status: TicketStatuses.Equipped, headcount: 3);
        _ = harness.AddTicket(open, status: TicketStatuses.OnCourse, headcount: 2);
        _ = harness.AddTicket(open, status: TicketStatuses.WaiverSigned, headcount: 4);
        _ = harness.AddTicket(weekend, status: TicketStatuses.OnCourse, headcount: 5);

        var slots = await harness.Availability.SlotsForAsync(AdventureParksHarness.Today, default);

        Assert.Equal([5, 5], slots.Select(s => s.ActiveVisitors));
        Assert.Equal([true, false], slots.Select(s => s.IsOpen));
        Assert.Equal([120, 60], slots.Select(s => s.DurationMinutes));
    }

    [Fact]
    public async Task AvailabilityQuery_ReadsTheRequestedDayOrToday()
    {
        var harness = new AdventureParksHarness();
        _ = harness.AddSlot();
        var handler = new GetSlotAvailabilityQueryHandler(harness.Availability, harness.Clock.Object);

        var today = await handler.Handle(new GetSlotAvailabilityQuery(null), default);
        var empty = await handler.Handle(new GetSlotAvailabilityQuery(string.Empty), default);
        var other = await handler.Handle(new GetSlotAvailabilityQuery("2026-07-01"), default);

        Assert.Equal(AdventureParksHarness.Today, today.Date);
        Assert.Equal(AdventureParksHarness.Today, empty.Date);
        Assert.Equal(new DateOnly(2026, 7, 1), other.Date);
        Assert.Single(other.Slots);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("2026-07-01", true)]
    [InlineData("2026-02-30", false)]
    [InlineData("2026/07/01", false)]
    [InlineData("x", false)]
    public async Task AvailabilityQueryValidator_AcceptsAnEmptyOrWellFormedDay(string? date, bool valid)
    {
        var result = await new GetSlotAvailabilityQueryValidator().ValidateAsync(new GetSlotAvailabilityQuery(date));

        Assert.Equal(valid, result.IsValid);
        Assert.All(result.Errors, e => Assert.Equal("date", e.PropertyName));
    }

    [Fact]
    public void ParkDay_ResolvesTheParameter()
    {
        Assert.Equal(new DateOnly(2026, 7, 1), ParkDay.ParseOrNull("2026-07-01"));
        Assert.Null(ParkDay.ParseOrNull(null));
        Assert.Equal(AdventureParksHarness.Today, ParkDay.Resolve(null, new AdventureParksHarness().Clock.Object));
        Assert.Throws<ArgumentNullException>(() => ParkDay.Resolve(null, null!));
    }

    [Fact]
    public async Task TheSettings_FallBackToTheDefaultsAndReadTheRowOfTheCompany()
    {
        var harness = new AdventureParksHarness();

        var defaults = await harness.Settings.GetAsync(default);
        harness.Configs.Items.Add(new ParkConfig { BufferMinutes = 5, TeacherFreeRatio = 0, TeacherFreePerDisabled = 2, PicnicCapacity = 10, WaiverVersionId = "v7", WristbandPalette = [] });
        var emptyPalette = await harness.Settings.GetAsync(default);
        harness.Configs.Items.Clear();
        harness.Configs.Items.Add(new ParkConfig { WristbandPalette = ["BLACK"] });
        var own = await harness.Settings.GetAsync(default);

        Assert.Equal((15, 15, 1, 60, "v1"), (defaults.BufferMinutes, defaults.TeacherFreeRatio, defaults.TeacherFreePerDisabled, defaults.PicnicCapacity, defaults.WaiverVersionId));
        Assert.Equal(AdventureParksDefaults.WristbandPalette, defaults.WristbandPalette);
        Assert.Equal((5, 1, 2, 10, "v7"), (emptyPalette.BufferMinutes, emptyPalette.TeacherFreeRatio, emptyPalette.TeacherFreePerDisabled, emptyPalette.PicnicCapacity, emptyPalette.WaiverVersionId));
        Assert.Equal(AdventureParksDefaults.WristbandPalette, emptyPalette.WristbandPalette);
        Assert.Equal(["BLACK"], own.WristbandPalette);
    }

    private static CreateSlotCommand NewSlot(string start = "09:30", string end = "11:30") => new()
    {
        StartTime = new Optional<string?>(start),
        EndTime = new Optional<string?>(end),
    };

    private static CreateSlotCommandHandler Creator(AdventureParksHarness harness) =>
        new(harness.Slots, harness.Settings, harness.UnitOfWork.Object);

    private static UpdateSlotCommandHandler Updater(AdventureParksHarness harness) =>
        new(harness.Slotting, harness.UnitOfWork.Object);

    private static DeleteSlotCommandHandler Deleter(AdventureParksHarness harness) =>
        new(harness.Slotting, harness.Slots, harness.Tickets, harness.Clock.Object, harness.UnitOfWork.Object);

    private static async Task<string[]> FailuresAsync<T>(FluentValidation.IValidator<T> validator, T command) =>
        [.. (await validator.ValidateAsync(command)).Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
