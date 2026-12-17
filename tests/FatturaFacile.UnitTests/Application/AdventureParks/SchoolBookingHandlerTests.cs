// <copyright file="SchoolBookingHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.SchoolBookings;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class SchoolBookingHandlerTests
{
    private static readonly DateOnly Visit = new(2026, 9, 21);

    [Fact]
    public async Task Create_PricesTheTripAndStoresOneLinePerWorkshop()
    {
        var harness = new AdventureParksHarness();
        var pony = harness.AddWorkshop("PONY", configure: w => w.PricePerStudent = 5m);
        var bees = harness.AddWorkshop("BEES", configure: w => w.PricePerStudent = 3.5m);

        var created = await Creator(harness).Handle(NewBooking(pony, bees) with { AccompanyingTeachers = new Optional<int?>(3), PicnicReserved = new Optional<bool?>(true) }, default);

        Assert.Equal(1, harness.Saves);
        Assert.Equal(SchoolBookingStatuses.Draft, created.Status);
        Assert.Equal(187m, created.TotalAmount);
        Assert.Equal((1, 2, 23), (created.FreeTeachers, created.ChargedTeachers, created.PicnicSeats));
        Assert.Equal(["BEES", "PONY"], created.Workshops.Select(w => w.Code));
        Assert.Equal(2, harness.SchoolWorkshops.Added.Count);
        Assert.Equal(new[] { 3.5m, 5m }, harness.SchoolWorkshops.Added.Select(l => l.UnitPrice).Order());
        Assert.Equal(10m, created.VatRate);
        Assert.True(created.SplitPayment);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Creator(harness).Handle(null!, default));
    }

    [Fact]
    public async Task Create_RefusesAnUnknownContactAnUnknownWorkshopAndAFullPicnicArea()
    {
        var harness = new AdventureParksHarness();
        var pony = harness.AddWorkshop("PONY");
        _ = harness.AddWorkshop("OFF", configure: w => w.IsActive = false);
        _ = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Draft, 55, picnic: true, seats: 55);

        var contact = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Creator(harness).Handle(NewBooking(pony) with { CustomerContactId = new Optional<Guid?>(Guid.CreateVersion7()) }, default));
        var unknown = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Creator(harness).Handle(NewBooking(pony) with { WorkshopIds = new Optional<IReadOnlyList<string>?>([Guid.CreateVersion7().ToString()]) }, default));
        var inactive = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Creator(harness).Handle(NewBooking(harness.Workshops.Items.Single(w => string.Equals(w.Code, "OFF", StringComparison.Ordinal))), default));
        var full = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Creator(harness).Handle(NewBooking(pony) with { PicnicReserved = new Optional<bool?>(true) }, default));

        Assert.Equal(AdventureParksErrors.ContactSelectionInvalid, contact.Code);
        Assert.Equal(AdventureParksErrors.WorkshopUnavailable, unknown.Code);
        Assert.Equal(AdventureParksErrors.WorkshopUnavailable, inactive.Code);
        Assert.Equal(AdventureParksErrors.PicnicCapacityExceeded, full.Code);
        Assert.Equal(0, harness.Saves);
    }

    [Fact]
    public async Task Create_AcceptsAnExistingContactAndAPicnicThatJustFits()
    {
        var harness = new AdventureParksHarness();
        var pony = harness.AddWorkshop("PONY");
        var contact = new Contact(ContactTypes.Customer, "IT");
        harness.Contacts.Items.Add(contact);
        _ = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Draft, 20, picnic: true, seats: 40);
        _ = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Draft, 20, picnic: false, seats: 40);

        var created = await Creator(harness).Handle(NewBooking(pony) with { CustomerContactId = new Optional<Guid?>(contact.Id), PicnicReserved = new Optional<bool?>(true), PayingStudents = new Optional<int?>(20) }, default);

        Assert.Equal(contact.Id, created.CustomerContactId);
        Assert.Equal(20, created.PicnicSeats);
    }

    [Fact]
    public async Task Update_ReplacesTheDataAndTheWorkshops_AndExcludesItselfFromThePicnicCount()
    {
        var harness = new AdventureParksHarness();
        var pony = harness.AddWorkshop("PONY");
        var bees = harness.AddWorkshop("BEES", configure: w => w.PricePerStudent = 2m);
        var booking = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Draft, 30, picnic: true, seats: 60, workshops: pony);

        var updated = await Updater(harness).Handle(
            AsUpdate(booking.Id, NewBooking(bees) with { InstituteName = new Optional<string?>("Scuola Nuova"), PayingStudents = new Optional<int?>(30), PicnicReserved = new Optional<bool?>(true), SplitPayment = new Optional<bool?>(false), CigCode = new Optional<string?>(value: null) }),
            default);

        Assert.Equal("Scuola Nuova", updated.InstituteName);
        Assert.False(updated.SplitPayment);
        Assert.Null(updated.CigCode);
        Assert.Equal(["BEES"], updated.Workshops.Select(w => w.Code));
        Assert.Equal(60m, updated.TotalAmount);
        var line = Assert.Single(harness.SchoolWorkshops.Items);
        Assert.Equal(bees.Id, line.WorkshopId);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Updater(harness).Handle(null!, default));
    }

    [Fact]
    public async Task Update_RefusesAnInvoicedOrMissingBooking()
    {
        var harness = new AdventureParksHarness();
        var pony = harness.AddWorkshop("PONY");
        var booking = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Confirmed, 20, workshops: pony);
        booking.MarkInvoiced(Guid.CreateVersion7(), "INV-1", DateTime.UtcNow);

        var invoiced = await Assert.ThrowsAsync<AdventureParksRuleException>(() => Updater(harness).Handle(AsUpdate(booking.Id, NewBooking(pony)), default));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Updater(harness).Handle(AsUpdate(Guid.CreateVersion7(), NewBooking(pony)), default));

        Assert.Equal("already_invoiced", invoiced.Code);
    }

    [Fact]
    public async Task Delete_RemovesADraftWithItsLines_AndRefusesALockedOrMissingOne()
    {
        var harness = new AdventureParksHarness();
        var pony = harness.AddWorkshop("PONY");
        var draft = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Draft, 20, workshops: pony);
        var confirmed = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Confirmed, 20, workshops: pony);
        var handler = new DeleteSchoolBookingCommandHandler(harness.SchoolReader, harness.Planner, harness.SchoolBookings, harness.UnitOfWork.Object);

        var locked = await Assert.ThrowsAsync<AdventureParksRuleException>(() => handler.Handle(new DeleteSchoolBookingCommand(confirmed.Id), default));
        Assert.True(await handler.Handle(new DeleteSchoolBookingCommand(draft.Id), default));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteSchoolBookingCommand(draft.Id), default));

        Assert.Equal("booking_locked", locked.Code);
        Assert.Equal([confirmed], harness.SchoolBookings.Items);
        Assert.Equal(confirmed.Id, Assert.Single(harness.SchoolWorkshops.Items).SchoolBookingId);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task ConfirmAndComplete_WalkTheLifeCycleAndRefuseTheOtherTransitions()
    {
        var harness = new AdventureParksHarness();
        var booking = harness.AddSchoolBooking(Visit);
        var confirm = new ConfirmSchoolBookingCommandHandler(harness.SchoolReader, harness.UnitOfWork.Object);
        var complete = new CompleteSchoolBookingCommandHandler(harness.SchoolReader, harness.UnitOfWork.Object);

        var early = await Assert.ThrowsAsync<AdventureParksRuleException>(() => complete.Handle(new CompleteSchoolBookingCommand(booking.Id), default));
        var confirmed = await confirm.Handle(new ConfirmSchoolBookingCommand(booking.Id), default);
        var again = await Assert.ThrowsAsync<AdventureParksRuleException>(() => confirm.Handle(new ConfirmSchoolBookingCommand(booking.Id), default));
        var completed = await complete.Handle(new CompleteSchoolBookingCommand(booking.Id), default);

        Assert.Equal("adventure_parks_invalid_transition", early.Code);
        Assert.Equal("adventure_parks_invalid_transition", again.Code);
        Assert.Equal(SchoolBookingStatuses.Confirmed, confirmed.Status);
        Assert.Equal(SchoolBookingStatuses.Completed, completed.Status);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => confirm.Handle(new ConfirmSchoolBookingCommand(Guid.CreateVersion7()), default));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => complete.Handle(new CompleteSchoolBookingCommand(Guid.CreateVersion7()), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => confirm.Handle(null!, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => complete.Handle(null!, default));
    }

    [Fact]
    public async Task GetAndList_ReturnTheBookingsLatestVisitFirst_FilteredByStatus()
    {
        var harness = new AdventureParksHarness();
        var pony = harness.AddWorkshop("PONY");
        var first = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Draft, 20, workshops: pony);
        var later = harness.AddSchoolBooking(Visit.AddDays(7), SchoolBookingStatuses.Confirmed);
        var sameDay = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Confirmed);
        sameDay.InstituteName = "Aaa";

        var all = await new ListSchoolBookingsQueryHandler(harness.SchoolReader).Handle(new ListSchoolBookingsQuery(null), default);
        var blank = await new ListSchoolBookingsQueryHandler(harness.SchoolReader).Handle(new ListSchoolBookingsQuery(string.Empty), default);
        var confirmed = await new ListSchoolBookingsQueryHandler(harness.SchoolReader).Handle(new ListSchoolBookingsQuery(SchoolBookingStatuses.Confirmed), default);
        var one = await new GetSchoolBookingQueryHandler(harness.SchoolReader).Handle(new GetSchoolBookingQuery(first.Id), default);

        Assert.Equal([later.Id, sameDay.Id, first.Id], all.Select(b => b.Id));
        Assert.Equal(all.Select(b => b.Id), blank.Select(b => b.Id));
        Assert.Equal([later.Id, sameDay.Id], confirmed.Select(b => b.Id));
        Assert.Equal(["PONY"], one.Workshops.Select(w => w.Code));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetSchoolBookingQueryHandler(harness.SchoolReader).Handle(new GetSchoolBookingQuery(Guid.CreateVersion7()), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetSchoolBookingQueryHandler(harness.SchoolReader).Handle(null!, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListSchoolBookingsQueryHandler(harness.SchoolReader).Handle(null!, default));
    }

    [Fact]
    public async Task Quote_PricesWithoutStoringAnything_AndTreatsMissingNumbersAsZero()
    {
        var harness = new AdventureParksHarness();
        var pony = harness.AddWorkshop("PONY", configure: w => w.PricePerStudent = 4m);
        var handler = new QuoteSchoolBookingQueryHandler(harness.Planner);

        var quote = await handler.Handle(new QuoteSchoolBookingQuery("30", "1", "5", [pony.Id.ToString()]), default);
        var bare = await handler.Handle(new QuoteSchoolBookingQuery("10", " ", null, null), default);

        Assert.Equal(new SchoolQuoteDto(3, 2, 36, 128m), quote);
        Assert.Equal(new SchoolQuoteDto(0, 0, 10, 0m), bare);
        Assert.Equal(0, harness.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task TheValidators_CheckTheWholeBody()
    {
        var create = new CreateSchoolBookingCommandValidator();
        var update = new UpdateSchoolBookingCommandValidator();
        var valid = NewBooking() with { WorkshopIds = new Optional<IReadOnlyList<string>?>([Guid.CreateVersion7().ToString()]) };
        var empty = new CreateSchoolBookingCommand();
        var broken = new CreateSchoolBookingCommand
        {
            InstituteName = new Optional<string?>(new string('x', 256)),
            MechanographicCode = new Optional<string?>(new string('x', 21)),
            IpaOfficeCode = new Optional<string?>("AB-12"),
            CigCode = new Optional<string?>("SHORT"),
            CupCode = new Optional<string?>(new string('y', 16)),
            SplitPayment = new Optional<bool?>(value: null),
            PicnicReserved = new Optional<bool?>(value: null),
            VisitDate = new Optional<DateOnly?>(Visit),
            StartTime = new Optional<string?>("13:00"),
            EndTime = new Optional<string?>("09:00"),
            WorkshopIds = new Optional<IReadOnlyList<string>?>(["no", "no"]),
            PayingStudents = new Optional<int?>(0),
            DisabledStudents = new Optional<int?>(2001),
            AccompanyingTeachers = new Optional<int?>(-1),
        };

        Assert.True((await create.ValidateAsync(valid)).IsValid);
        Assert.True((await update.ValidateAsync(new UpdateSchoolBookingCommand { InstituteName = valid.InstituteName, IpaOfficeCode = valid.IpaOfficeCode, CigCode = valid.CigCode, VisitDate = valid.VisitDate, StartTime = valid.StartTime, EndTime = valid.EndTime, WorkshopIds = valid.WorkshopIds, PayingStudents = valid.PayingStudents })).IsValid);
        Assert.Equal(
            ["cig_code", "end_time", "institute_name", "ipa_office_code", "paying_students", "start_time", "visit_date", "workshop_ids"],
            await WorkshopTests.FailuresAsync(create, empty));
        Assert.Equal(
            ["accompanying_teachers", "cig_code", "cup_code", "disabled_students", "end_time", "institute_name", "ipa_office_code", "mechanographic_code", "paying_students", "picnic_reserved", "split_payment", "workshop_ids.0", "workshop_ids.1"],
            await WorkshopTests.FailuresAsync(create, broken));
    }

    [Fact]
    public async Task TheValidators_AcceptTheBoundaryValuesAndNeedNoCigWithoutASplitPayment()
    {
        var validator = new CreateSchoolBookingCommandValidator();
        var workshopIds = Enumerable.Range(0, 20).Select(_ => Guid.CreateVersion7().ToString()).ToList();

        Assert.True((await validator.ValidateAsync(NewBooking() with { SplitPayment = new Optional<bool?>(false), CigCode = new Optional<string?>(value: null), PayingStudents = new Optional<int?>(2000), DisabledStudents = new Optional<int?>(2000), AccompanyingTeachers = new Optional<int?>(500), WorkshopIds = new Optional<IReadOnlyList<string>?>(workshopIds) })).IsValid);
        Assert.Equal(["end_time", "start_time"], await WorkshopTests.FailuresAsync(validator, NewBooking() with { WorkshopIds = new Optional<IReadOnlyList<string>?>(workshopIds), StartTime = new Optional<string?>("9am"), EndTime = new Optional<string?>("25:00") }));
        Assert.Equal(["workshop_ids"], await WorkshopTests.FailuresAsync(validator, NewBooking() with { WorkshopIds = new Optional<IReadOnlyList<string>?>([]) }));
        Assert.Equal(["workshop_ids"], await WorkshopTests.FailuresAsync(validator, NewBooking() with { WorkshopIds = new Optional<IReadOnlyList<string>?>([.. workshopIds, Guid.CreateVersion7().ToString()]) }));
        Assert.Equal(["paying_students"], await WorkshopTests.FailuresAsync(validator, NewBooking() with { WorkshopIds = new Optional<IReadOnlyList<string>?>(workshopIds), PayingStudents = new Optional<int?>(2001) }));
    }

    [Fact]
    public async Task TheQuoteAndListValidators_CheckTheirQueryString()
    {
        var quote = new QuoteSchoolBookingQueryValidator();
        var list = new ListSchoolBookingsQueryValidator();
        var id = Guid.CreateVersion7().ToString();

        Assert.True((await quote.ValidateAsync(new QuoteSchoolBookingQuery("10", "0", "2", [id]))).IsValid);
        Assert.True((await quote.ValidateAsync(new QuoteSchoolBookingQuery("10", null, string.Empty, null))).IsValid);
        Assert.Equal(["paying_students"], await WorkshopTests.FailuresAsync(quote, new QuoteSchoolBookingQuery(null, null, null, null)));
        Assert.Equal(["accompanying_teachers", "disabled_students", "paying_students"], await WorkshopTests.FailuresAsync(quote, new QuoteSchoolBookingQuery("x", "-1", "501", null)));
        Assert.Equal(["paying_students"], await WorkshopTests.FailuresAsync(quote, new QuoteSchoolBookingQuery("2001", null, null, null)));
        Assert.Equal(["workshop_ids", "workshop_ids.0"], await WorkshopTests.FailuresAsync(quote, new QuoteSchoolBookingQuery("1", null, null, ["bad", .. Enumerable.Repeat(id, 20)])));
        Assert.True((await list.ValidateAsync(new ListSchoolBookingsQuery(null))).IsValid);
        Assert.True((await list.ValidateAsync(new ListSchoolBookingsQuery(string.Empty))).IsValid);
        Assert.True((await list.ValidateAsync(new ListSchoolBookingsQuery(SchoolBookingStatuses.Invoiced))).IsValid);
        Assert.Equal(["status"], await WorkshopTests.FailuresAsync(list, new ListSchoolBookingsQuery("nope")));
    }

    [Fact]
    public void TheFields_ApplyOnlyWhatWasSent()
    {
        var booking = new SchoolBooking("Old", "UF0000", Visit, "09:00", "10:00", 5) { MechanographicCode = "KEEP", CigCode = "CIG0000000", CupCode = "CUP" };
        var fields = new CreateSchoolBookingCommand { MechanographicCode = new Optional<string?>(value: null), CupCode = new Optional<string?>("NEWCUP") };

        fields.ApplyTo(booking);

        Assert.Equal("Old", booking.InstituteName);
        Assert.Null(booking.MechanographicCode);
        Assert.Equal("CIG0000000", booking.CigCode);
        Assert.Equal("NEWCUP", booking.CupCode);
        Assert.Equal(Visit, booking.VisitDate);
        Assert.Throws<ArgumentNullException>(() => fields.ApplyTo(null!));
        Assert.Empty(fields.WorkshopGuids());
    }

    [Fact]
    public async Task ThePlanner_GuardsItsArguments()
    {
        var planner = new AdventureParksHarness().Planner;
        var booking = new SchoolBooking("S", "UF0000", Visit, "09:00", "10:00", 5);

        await Assert.ThrowsAsync<ArgumentNullException>(() => planner.ResolveWorkshopsAsync(null!, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => planner.QuoteAsync(1, 0, 0, null!, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => planner.PriceAsync(null!, [], default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => planner.PriceAsync(booking, null!, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => planner.StoreWorkshopsAsync(null!, [], default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => planner.StoreWorkshopsAsync(booking, null!, default));
        await planner.EnsureContactAsync(null, default);
    }

    [Fact]
    public async Task TheReaderAndTheDtoHandleABookingWithoutWorkshops()
    {
        var harness = new AdventureParksHarness();
        var booking = harness.AddSchoolBooking(Visit);

        var dto = await harness.SchoolReader.FreshAsync(booking.Id, default);

        Assert.Empty(dto.Workshops);
        Assert.Throws<ArgumentNullException>(() => SchoolBookingDto.From(null!, []));
        Assert.Throws<ArgumentNullException>(() => SchoolBookingDto.From(booking, null!));
        Assert.Throws<ArgumentNullException>(() => SchoolQuoteDto.From(null!));
    }

    [Fact]
    public async Task GenerateInvoice_BillsEveryHeadOfEachWorkshopAndMarksTheBooking()
    {
        var previous = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = new CultureInfo("it-IT");
        try
        {
            await BillEveryHeadAsync();
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact]
    public async Task GenerateInvoice_FallsBackToEnglishTextsAndSkipsTheFreeTeachersLine()
    {
        var harness = new AdventureParksHarness();
        var booking = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Confirmed, 12);
        var line = new SchoolBookingWorkshop(booking.Id, Guid.CreateVersion7(), 12, 4m);
        harness.SchoolWorkshops.Items.Add(line);
        var issuer = new Mock<ISchoolInvoiceIssuer>();
        string? wording = null;
        IReadOnlyList<SchoolInvoiceLine>? sent = null;
        _ = issuer.Setup(i => i.IssueAsync(booking, It.IsAny<IReadOnlyList<SchoolInvoiceLine>>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<SchoolBooking, IReadOnlyList<SchoolInvoiceLine>, string, CancellationToken>((_, lines, text, _) => (sent, wording) = (lines, text))
            .ReturnsAsync(new SchoolInvoiceReference(Guid.CreateVersion7(), "INV-1"));

        _ = await Generator(harness, issuer, new Mock<ITranslator>()).Handle(new GenerateSchoolInvoiceCommand(booking.Id), default);

        Assert.Equal("Educational farm visit of Scuola Manzoni on 2026-09-21, 12 students.", wording);
        Assert.Equal("Workshop - Scuola Manzoni", Assert.Single(sent!).Description);
    }

    [Fact]
    public async Task GenerateInvoice_FallsBackToTheEnglishFreeTeachersText()
    {
        var harness = new AdventureParksHarness();
        var booking = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Confirmed, 30);
        booking.ApplyQuote(new SchoolQuote(1, 0, 0, 10m));
        IReadOnlyList<SchoolInvoiceLine>? sent = null;
        var issuer = new Mock<ISchoolInvoiceIssuer>();
        _ = issuer.Setup(i => i.IssueAsync(booking, It.IsAny<IReadOnlyList<SchoolInvoiceLine>>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<SchoolBooking, IReadOnlyList<SchoolInvoiceLine>, string, CancellationToken>((_, lines, _, _) => sent = lines)
            .ReturnsAsync(new SchoolInvoiceReference(Guid.CreateVersion7(), "INV-1"));

        _ = await Generator(harness, issuer, new Mock<ITranslator>()).Handle(new GenerateSchoolInvoiceCommand(booking.Id), default);

        Assert.Equal("Accompanying teachers (free of charge)", Assert.Single(sent!).Description);
    }

    [Fact]
    public async Task GenerateInvoice_RefusesADraftAnInvoicedAndAMissingBooking()
    {
        var harness = new AdventureParksHarness();
        var draft = harness.AddSchoolBooking(Visit);
        var invoiced = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Confirmed);
        invoiced.MarkInvoiced(Guid.CreateVersion7(), "INV-1", DateTime.UtcNow);
        var issuer = new Mock<ISchoolInvoiceIssuer>(MockBehavior.Strict);
        var handler = Generator(harness, issuer, new Mock<ITranslator>());

        var notConfirmed = await Assert.ThrowsAsync<AdventureParksRuleException>(() => handler.Handle(new GenerateSchoolInvoiceCommand(draft.Id), default));
        var already = await Assert.ThrowsAsync<AdventureParksRuleException>(() => handler.Handle(new GenerateSchoolInvoiceCommand(invoiced.Id), default));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GenerateSchoolInvoiceCommand(Guid.CreateVersion7()), default));

        Assert.Equal("booking_not_confirmed", notConfirmed.Code);
        Assert.Equal("already_invoiced", already.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    private static async Task BillEveryHeadAsync()
    {
        var harness = new AdventureParksHarness();
        var pony = harness.AddWorkshop("PONY", configure: w => w.PricePerStudent = 5m);
        var bees = harness.AddWorkshop("BEES", configure: w => w.PricePerStudent = 3m);
        var booking = harness.AddSchoolBooking(Visit, SchoolBookingStatuses.Confirmed, 30, workshops: [pony, bees]);
        booking.AccompanyingTeachers = 4;
        booking.ApplyQuote(new SchoolQuote(2, 2, 0, 300m));
        var issuer = new Mock<ISchoolInvoiceIssuer>();
        IReadOnlyList<SchoolInvoiceLine>? sent = null;
        string? wording = null;
        var invoiceId = Guid.CreateVersion7();
        _ = issuer.Setup(i => i.IssueAsync(booking, It.IsAny<IReadOnlyList<SchoolInvoiceLine>>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<SchoolBooking, IReadOnlyList<SchoolInvoiceLine>, string, CancellationToken>((_, lines, text, _) => (sent, wording) = (lines, text))
            .ReturnsAsync(new SchoolInvoiceReference(invoiceId, "INV-2026-0007"));
        var translator = new Mock<ITranslator>();
        _ = translator.Setup(t => t.TranslateAsync("adventure_parks.invoice.wording", null, It.IsAny<IReadOnlyDictionary<string, object?>>(), It.IsAny<CancellationToken>())).ReturnsAsync("Translated wording");
        _ = translator.Setup(t => t.TranslateAsync("adventure_parks.invoice.free_teachers", null, null, It.IsAny<CancellationToken>())).ReturnsAsync("Free teachers");

        var result = await Generator(harness, issuer, translator).Handle(new GenerateSchoolInvoiceCommand(booking.Id), default);

        Assert.Equal(SchoolBookingStatuses.Invoiced, result.Status);
        Assert.Equal(invoiceId, result.FatturaInvoiceId);
        Assert.Equal("INV-2026-0007", result.FatturaNumber);
        Assert.Equal("Translated wording", wording);
        Assert.NotNull(sent);
        Assert.Equal(
            [("BEES IT - Scuola Manzoni", 32, 3m), ("PONY IT - Scuola Manzoni", 32, 5m), ("Free teachers", 2, 0m)],
            sent.Select(l => (l.Description, l.Quantity, l.UnitPrice)));
        Assert.All(sent, l => Assert.Equal(10m, l.TaxRate));
    }

    private static CreateSchoolBookingCommand NewBooking(params EducationalWorkshop[] workshops) => new()
    {
        InstituteName = new Optional<string?>("Scuola Manzoni"),
        IpaOfficeCode = new Optional<string?>("UF1234"),
        CigCode = new Optional<string?>("ABCDE12345"),
        VisitDate = new Optional<DateOnly?>(Visit),
        StartTime = new Optional<string?>("09:00"),
        EndTime = new Optional<string?>("13:00"),
        WorkshopIds = new Optional<IReadOnlyList<string>?>([.. workshops.Select(w => w.Id.ToString())]),
        PayingStudents = new Optional<int?>(20),
    };

    private static UpdateSchoolBookingCommand AsUpdate(Guid id, CreateSchoolBookingCommand fields) => new()
    {
        Id = id,
        InstituteName = fields.InstituteName,
        MechanographicCode = fields.MechanographicCode,
        IpaOfficeCode = fields.IpaOfficeCode,
        CigCode = fields.CigCode,
        CupCode = fields.CupCode,
        SplitPayment = fields.SplitPayment,
        VisitDate = fields.VisitDate,
        StartTime = fields.StartTime,
        EndTime = fields.EndTime,
        WorkshopIds = fields.WorkshopIds,
        PicnicReserved = fields.PicnicReserved,
        PayingStudents = fields.PayingStudents,
        DisabledStudents = fields.DisabledStudents,
        AccompanyingTeachers = fields.AccompanyingTeachers,
        CustomerContactId = fields.CustomerContactId,
    };

    private static CreateSchoolBookingCommandHandler Creator(AdventureParksHarness harness) =>
        new(harness.Planner, harness.SchoolBookings, harness.SchoolReader, harness.UnitOfWork.Object);

    private static UpdateSchoolBookingCommandHandler Updater(AdventureParksHarness harness) =>
        new(harness.Planner, harness.SchoolReader, harness.UnitOfWork.Object);

    private static GenerateSchoolInvoiceCommandHandler Generator(AdventureParksHarness harness, Mock<ISchoolInvoiceIssuer> issuer, Mock<ITranslator> translator) =>
        new(harness.SchoolReader, harness.SchoolWorkshops, harness.Workshops, translator.Object, issuer.Object, harness.Clock.Object, harness.UnitOfWork.Object);
}
