// <copyright file="AdventureParksTicketTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdventureParksTicketTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Tickets = AdventureParksTestSupport.Root + "/tickets";

    [Fact]
    public async Task Book_StoresTheTicketAndMergesTheLinesOfTheSameSize()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketBook");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var day = AdventureParksDeskSupport.Tomorrow();
        _ = await manager.StockHarnessesAsync("ADULT", 3, "AD");
        var slot = await manager.CreateSlotAsync("09:30", "11:30");

        var ticket = await op.BookAsync(slot.Id(), day, ("ADULT", 1), ("ADULT", 1));

        Assert.StartsWith("PK-", ticket.GetProperty("booking_code").GetString(), StringComparison.Ordinal);
        Assert.Equal(40, ticket.GetProperty("public_token").GetString()!.Length);
        Assert.Equal(("BOOKED", "PENDING", 2, "RED", false, false), (ticket.GetProperty("status").GetString(), ticket.GetProperty("payment_status").GetString(), ticket.GetProperty("headcount").GetInt32(), ticket.GetProperty("wristband_color").GetString(), ticket.GetProperty("waiver_signed").GetBoolean(), ticket.GetProperty("briefing_completed").GetBoolean()));
        Assert.Equal(day.Iso(), ticket.GetProperty("slot_date").GetString());
        Assert.Equal((slot.Id(), "09:30", "11:30"), (ticket.GetProperty("slot").Id(), ticket.GetProperty("slot").GetProperty("start_time").GetString(), ticket.GetProperty("slot").GetProperty("end_time").GetString()));
        Assert.Equal(("Mario Rossi", "mario@example.test"), (ticket.GetProperty("contact_name").GetString(), ticket.GetProperty("contact_email").GetString()));
        var line = Assert.Single(ticket.GetProperty("lines").EnumerateArray());
        Assert.Equal(("ADULT", 2), (line.GetProperty("size").GetString(), line.GetProperty("quantity").GetInt32()));
        Assert.Empty(ticket.GetProperty("participants").EnumerateArray());
        Assert.EndsWith(ticket.GetProperty("public_token").GetString(), ticket.GetProperty("waiver_url_path").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Book_AcceptsAPaymentStatusAndSeveralSizes()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketBookPaid");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        _ = await manager.StockHarnessesAsync("ADULT", 1, "AD");
        _ = await manager.StockHarnessesAsync("JUNIOR", 1, "JR");
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var body = new
        {
            slot_id = slot.Id(),
            slot_date = AdventureParksDeskSupport.Tomorrow().Iso(),
            contact_name = "Anna",
            payment_status = "PAID",
            lines = new object[] { new { size = "ADULT", quantity = 1 }, new { size = "JUNIOR", quantity = 1 } },
        };

        var ticket = await manager.CreateAsync(Tickets, body);

        Assert.Equal("PAID", ticket.GetProperty("payment_status").GetString());
        Assert.Equal(["ADULT", "JUNIOR"], ticket.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("size").GetString()!).Order(StringComparer.Ordinal));
        Assert.Equal(JsonValueKind.Null, ticket.GetProperty("contact_phone").ValueKind);
    }

    [Fact]
    public async Task Book_RefusesMoreHarnessesThanTheSlotHasLeft_AlsoThroughAnOverlappingSlot()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketSoldOut");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var day = AdventureParksDeskSupport.Tomorrow();
        _ = await manager.StockHarnessesAsync("ADULT", 3, "AD");
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var overlapping = await manager.CreateSlotAsync("10:00", "11:00");
        var later = await manager.CreateSlotAsync("15:00", "16:00");
        _ = await manager.BookAsync(slot.Id(), day, ("ADULT", 2));

        using var sameSlot = await manager.PostAsJsonAsync(Tickets, AdventureParksDeskSupport.BookingBody(slot.Id(), day, ("ADULT", 2)));
        using var neighbour = await manager.PostAsJsonAsync(Tickets, AdventureParksDeskSupport.BookingBody(overlapping.Id(), day, ("ADULT", 2)));
        using var noStock = await manager.PostAsJsonAsync(Tickets, AdventureParksDeskSupport.BookingBody(slot.Id(), day, ("XL", 1)));
        var fits = await manager.BookAsync(later.Id(), day, ("ADULT", 3));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, sameSlot.StatusCode);
        var problem = await sameSlot.ReadJsonAsync();
        Assert.Equal("slot_sold_out", problem.GetProperty("code").GetString());
        Assert.Equal(("ADULT", 2, 1), (problem.GetProperty("context").GetProperty("size").GetString(), problem.GetProperty("context").GetProperty("requested").GetInt32(), problem.GetProperty("context").GetProperty("remaining").GetInt32()));
        Assert.Equal("slot_sold_out", await neighbour.ProblemCodeAsync());
        Assert.Equal("slot_sold_out", await noStock.ProblemCodeAsync());
        Assert.Equal(3, fits.GetProperty("headcount").GetInt32());
    }

    [Fact]
    public async Task Book_RefusesASlotThatIsClosedOnTheDay()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketClosed");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var day = AdventureParksDeskSupport.Tomorrow();
        _ = await manager.StockHarnessesAsync("ADULT", 2, "AD");
        var inactive = await manager.CreateSlotAsync("09:30", "11:30", ("is_active", false));
        var otherWeekday = await manager.CreateSlotAsync("12:00", "13:00", ("weekdays", new[] { (day.IsoWeekday() % 7) + 1 }));
        var openWeekday = await manager.CreateSlotAsync("14:00", "15:00", ("weekdays", new[] { day.IsoWeekday() }));

        using var inactiveResponse = await manager.PostAsJsonAsync(Tickets, AdventureParksDeskSupport.BookingBody(inactive.Id(), day, ("ADULT", 1)));
        using var weekdayResponse = await manager.PostAsJsonAsync(Tickets, AdventureParksDeskSupport.BookingBody(otherWeekday.Id(), day, ("ADULT", 1)));
        var opened = await manager.BookAsync(openWeekday.Id(), day, ("ADULT", 1));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactiveResponse.StatusCode);
        var problem = await inactiveResponse.ReadJsonAsync();
        Assert.Equal("slot_closed", problem.GetProperty("code").GetString());
        Assert.Equal(day.Iso(), problem.GetProperty("context").GetProperty("date").GetString());
        Assert.Equal("slot_closed", await weekdayResponse.ProblemCodeAsync());
        Assert.Equal("BOOKED", opened.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Book_RefusesAnUnknownSlot_AndASlotOfAnotherTenant()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketUnknownSlot");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var theirs = await foreign.CreateSlotAsync("09:30", "11:30");
        var day = AdventureParksDeskSupport.Tomorrow();

        using var unknown = await manager.PostAsJsonAsync(Tickets, AdventureParksDeskSupport.BookingBody(Guid.CreateVersion7().ToString(), day, ("ADULT", 1)));
        using var other = await manager.PostAsJsonAsync(Tickets, AdventureParksDeskSupport.BookingBody(theirs.Id(), day, ("ADULT", 1)));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal("adventure_parks_slot_invalid", await unknown.ProblemCodeAsync());
        Assert.True((await unknown.ReadJsonAsync()).HasError("slot_id"));
        Assert.Equal("adventure_parks_slot_invalid", await other.ProblemCodeAsync());
    }

    [Theory]
    [InlineData("{}", new[] { "slot_id", "slot_date", "contact_name", "lines" })]
    [InlineData(/*lang=json,strict*/ """{"slot_id":"x","slot_date":"bad","contact_name":"A","contact_email":"nope","payment_status":"Z","lines":[{"size":"HUGE","quantity":0},{"quantity":201},5]}""", new[] { "slot_id", "slot_date", "contact_email", "payment_status", "lines.0.size", "lines.0.quantity", "lines.1.size", "lines.1.quantity" })]
    [InlineData(/*lang=json,strict*/ """{"slot_id":"00000000-0000-7000-8000-000000000001","slot_date":"2030-01-01","contact_name":"A","lines":[]}""", new[] { "lines" })]
    public async Task Book_RejectsInvalidInput(string json, string[] fields)
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketInvalid");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        using var response = await op.PostAsync(new Uri(Tickets, UriKind.Relative), content);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var body = await response.ReadJsonAsync();
        Assert.Equal("validation_failed", body.GetProperty("code").GetString());
        Assert.All(fields, field => Assert.True(body.HasError(field), field));
    }

    [Fact]
    public async Task Book_RejectsMoreThanEightLines()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketTooManyLines");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);

        using var response = await op.PostAsJsonAsync(Tickets, AdventureParksDeskSupport.BookingBody(Guid.CreateVersion7().ToString(), AdventureParksDeskSupport.Tomorrow(), [.. Enumerable.Repeat(("ADULT", 1), 9)]));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("lines"));
    }

    [Fact]
    public async Task Book_WithTheSameIdempotencyKey_ReplaysTheStoredBookingWithoutHoldingMoreStock()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketIdempotency");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var day = AdventureParksDeskSupport.Tomorrow();
        _ = await manager.StockHarnessesAsync("ADULT", 2, "AD");
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var body = AdventureParksDeskSupport.BookingBody(slot.Id(), day, ("ADULT", 2));
        var key = "ticket-" + Guid.NewGuid().ToString("N");

        using var first = await op.PostIdempotentAsync(Tickets, body, key);
        using var replay = await op.PostIdempotentAsync(Tickets, body, key);
        using var reused = await op.PostIdempotentAsync(Tickets, new { other = 1 }, key);
        using var list = await op.GetAtAsync($"{Tickets}?date={day.Iso()}");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.False(first.Headers.Contains("Idempotent-Replayed"));
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal("idempotency_key_reused", await reused.ProblemCodeAsync());
        Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Show_FindsATicketByItsIdentifier_AndHidesThoseOfOtherTenants()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketShow");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        _ = await manager.StockHarnessesAsync("ADULT", 1, "AD");
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var ticket = await manager.BookAsync(slot.Id(), AdventureParksDeskSupport.Tomorrow(), ("ADULT", 1));

        using var found = await reader.GetAtAsync($"{Tickets}/{ticket.Id()}");
        using var missing = await reader.GetAtAsync($"{Tickets}/{Guid.CreateVersion7()}");
        using var other = await foreign.GetAtAsync($"{Tickets}/{ticket.Id()}");

        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        Assert.Equal(ticket.GetProperty("booking_code").GetString(), (await found.ReadJsonAsync()).GetProperty("data").GetProperty("booking_code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("ticket_not_found", await missing.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal("ticket_not_found", await other.ProblemCodeAsync());
    }

    [Fact]
    public async Task ByCode_FindsATicketByBookingCodeInAnyCaseOrByItsPublicToken()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketByCode");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        _ = await manager.StockHarnessesAsync("ADULT", 1, "AD");
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var ticket = await manager.BookAsync(slot.Id(), AdventureParksDeskSupport.Tomorrow(), ("ADULT", 1));
        var code = ticket.GetProperty("booking_code").GetString()!;
        var token = ticket.GetProperty("public_token").GetString()!;

        var byCode = await ByCodeAsync(manager, code);
        var lower = await ByCodeAsync(manager, code.ToLowerInvariant());
        var byToken = await ByCodeAsync(manager, token);
        using var unknown = await manager.GetAtAsync($"{Tickets}/by-code/NOPE");
        using var other = await foreign.GetAtAsync($"{Tickets}/by-code/{code}");

        Assert.All(new[] { byCode, lower, byToken }, found => Assert.Equal(ticket.Id(), found));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("ticket_not_found", await unknown.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }

    [Fact]
    public async Task List_FiltersByDayAndStatus_AndStaysInsideTheTenant()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketList");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var day = AdventureParksDeskSupport.Tomorrow();
        _ = await manager.StockHarnessesAsync("ADULT", 4, "AD");
        var late = await manager.CreateSlotAsync("15:00", "16:00");
        var early = await manager.CreateSlotAsync("09:30", "10:30");
        var a = await manager.BookAsync(late.Id(), day, ("ADULT", 1));
        var b = await manager.BookAsync(early.Id(), day, ("ADULT", 1));
        var c = await manager.BookAsync(early.Id(), day.AddDays(1), ("ADULT", 1));
        using var noShow = await manager.DeskAsync(b.Id(), "no-show");
        _ = await foreign.StockHarnessesAsync("ADULT", 1, "AD");

        var onDay = await ListAsync(manager, $"?date={day.Iso()}");
        var booked = await ListAsync(manager, "?status=BOOKED");
        var noShows = await ListAsync(manager, "?status=NO_SHOW");
        var none = await ListAsync(manager, "?date=2000-01-01");
        var all = await ListAsync(manager, string.Empty);
        var theirs = await ListAsync(foreign, string.Empty);
        using var invalid = await manager.GetAtAsync($"{Tickets}?date=1&status=Z");

        Assert.Equal(HttpStatusCode.OK, noShow.StatusCode);
        Assert.Equal([b.Id(), a.Id()], onDay);
        Assert.Equal(new[] { a.Id(), c.Id() }.Order(StringComparer.Ordinal), booked.Order(StringComparer.Ordinal));
        Assert.Equal([b.Id()], noShows);
        Assert.Empty(none);
        Assert.Equal(3, all.Length);
        Assert.Empty(theirs);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("date"));
        Assert.True(errors.HasError("status"));
    }

    [Fact]
    public async Task TheDesk_WalksAGroupFromTheWaiverToTheReturnOfItsEquipment()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketDesk");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var day = AdventureParksDeskSupport.Tomorrow();
        var harnesses = await manager.StockHarnessesAsync("ADULT", 2, "AD");
        var first = harnesses[0].Id();
        _ = await manager.CreateAsync(AdventureParksTestSupport.Root + "/ppe", AdventureParksTestSupport.PpeBody("HEL-1"));
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var ticket = await op.BookAsync(slot.Id(), day, ("ADULT", 2));
        var id = ticket.Id();
        var visitors = await factory.SeedVisitorsAsync(world, id, ["ADULT", "ADULT"], signWaiver: false);

        using var unsigned = await op.DeskAsync(id, "assign-ppe", new { participant_id = visitors[0], barcode = "AD-000001" });
        _ = await factory.SeedVisitorsAsync(world, id, [], signWaiver: true);

        using var firstHarness = await op.DeskAsync(id, "assign-ppe", new { participant_id = visitors[0], barcode = "AD-000001" });
        using var helmet = await op.DeskAsync(id, "assign-ppe", new { participant_id = visitors[0], barcode = "HEL-1" });
        using var twice = await op.DeskAsync(id, "assign-ppe", new { participant_id = visitors[0], barcode = "AD-000002" });
        using var rented = await op.DeskAsync(id, "assign-ppe", new { participant_id = visitors[1], barcode = "AD-000001" });
        using var deleteWhileOut = await manager.DeleteAtAsync($"{AdventureParksTestSupport.Root}/ppe/{first}");
        var afterFirst = (await firstHarness.ReadJsonAsync()).GetProperty("data");
        using var secondHarness = await op.DeskAsync(id, "assign-ppe", new { participant_id = visitors[1], barcode = "AD-000002" });
        using var started = await op.DeskAsync(id, "start-course");
        using var startedAgain = await op.DeskAsync(id, "start-course");
        using var noShowOnCourse = await op.DeskAsync(id, "no-show");
        using var briefed = await op.DeskAsync(id, "briefing", new { instructor_id = Guid.CreateVersion7() });
        using var partial = await op.DeskAsync(id, "return-ppe", new { barcodes = new[] { "AD-000001" }, usage_hours = 1.5 });
        using var rest = await op.DeskAsync(id, "return-ppe");
        using var again = await op.DeskAsync(id, "return-ppe");
        using var ppe = await manager.GetAtAsync($"{AdventureParksTestSupport.Root}/ppe?search=AD-00000");

        Assert.Equal("waiver_missing", await unsigned.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.OK, firstHarness.StatusCode);
        Assert.Equal("WAIVER_SIGNED", afterFirst.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, helmet.StatusCode);
        Assert.Equal("ppe_already_assigned", await twice.ProblemCodeAsync());
        var rentedProblem = await rented.ReadJsonAsync();
        Assert.Equal("ppe_blocked", rentedProblem.GetProperty("code").GetString());
        Assert.Equal(("STATUS", "IN_USE"), (rentedProblem.GetProperty("context").GetProperty("reason").GetString(), rentedProblem.GetProperty("context").GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, deleteWhileOut.StatusCode);
        Assert.Equal("ppe_in_use", await deleteWhileOut.ProblemCodeAsync());
        Assert.Equal("EQUIPPED", (await secondHarness.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("ON_COURSE", (await started.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("adventure_parks_invalid_transition", await startedAgain.ProblemCodeAsync());
        Assert.Equal("adventure_parks_invalid_transition", await noShowOnCourse.ProblemCodeAsync());
        Assert.True((await briefed.ReadJsonAsync()).GetProperty("data").GetProperty("briefing_completed").GetBoolean());
        Assert.Equal("ON_COURSE", (await partial.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var done = (await rest.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("RETURNED", done.GetProperty("status").GetString());
        foreach (var participant in done.GetProperty("participants").EnumerateArray())
        {
            foreach (var assignment in participant.GetProperty("assignments").EnumerateArray())
            {
                Assert.NotEqual(JsonValueKind.Null, assignment.GetProperty("returned_at").ValueKind);
            }
        }

        Assert.Equal("RETURNED", (await again.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var items = (await ppe.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(i => i.GetProperty("serial_code").GetString()!, StringComparer.Ordinal);
        Assert.Equal(("AVAILABLE", 1, 1.5m), (items["AD-000001"].GetProperty("status").GetString(), items["AD-000001"].GetProperty("rental_cycle_count").GetInt32(), items["AD-000001"].GetProperty("cumulative_usage_hours").AsDecimal()));
        Assert.Equal(("AVAILABLE", 1), (items["AD-000002"].GetProperty("status").GetString(), items["AD-000002"].GetProperty("rental_cycle_count").GetInt32()));
    }

    [Fact]
    public async Task Assign_RefusesTheWrongItemParticipantOrTicket()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketAssignErrors");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var day = AdventureParksDeskSupport.Tomorrow();
        _ = await manager.StockHarnessesAsync("ADULT", 1, "AD");
        _ = await manager.CreateAsync(AdventureParksTestSupport.Root + "/ppe", AdventureParksTestSupport.PpeBody("JR-1", ("category", "HARNESS"), ("size", "JUNIOR")));
        _ = await manager.CreateAsync(AdventureParksTestSupport.Root + "/ppe", AdventureParksTestSupport.PpeBody("OLD-1", ("category", "HARNESS"), ("size", "ADULT"), ("manufacturer_max_lifespan_date", "2020-01-01")));
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var ticket = await op.BookAsync(slot.Id(), day, ("ADULT", 1));
        var visitors = await factory.SeedVisitorsAsync(world, ticket.Id(), ["ADULT"]);
        var participant = visitors[0];

        using var invalid = await op.DeskAsync(ticket.Id(), "assign-ppe", new { participant_id = "x", barcode = new string('a', 61) });
        using var empty = await op.DeskAsync(ticket.Id(), "assign-ppe");
        using var strangerParticipant = await op.DeskAsync(ticket.Id(), "assign-ppe", new { participant_id = Guid.CreateVersion7(), barcode = "AD-000001" });
        using var unknownBarcode = await op.DeskAsync(ticket.Id(), "assign-ppe", new { participant_id = participant, barcode = "ZZZ" });
        using var missingTicket = await op.DeskAsync(Guid.CreateVersion7().ToString(), "assign-ppe", new { participant_id = participant, barcode = "AD-000001" });
        using var otherTenant = await foreign.DeskAsync(ticket.Id(), "assign-ppe", new { participant_id = participant, barcode = "AD-000001" });
        using var wrongSize = await op.DeskAsync(ticket.Id(), "assign-ppe", new { participant_id = participant, barcode = "JR-1" });
        using var expired = await op.DeskAsync(ticket.Id(), "assign-ppe", new { participant_id = participant, barcode = "OLD-1" });
        using var expiredAgain = await op.DeskAsync(ticket.Id(), "assign-ppe", new { participant_id = participant, barcode = "OLD-1" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.True(invalidBody.HasError("participant_id"));
        Assert.True(invalidBody.HasError("barcode"));
        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("participant_id"));
        Assert.True(emptyBody.HasError("barcode"));
        Assert.Equal(HttpStatusCode.NotFound, strangerParticipant.StatusCode);
        Assert.Equal("adventure_parks_participant_not_found", await strangerParticipant.ProblemCodeAsync());
        Assert.Equal("ppe_not_found", await unknownBarcode.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, missingTicket.StatusCode);
        Assert.Equal("ticket_not_found", await missingTicket.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, otherTenant.StatusCode);
        var mismatch = await wrongSize.ReadJsonAsync();
        Assert.Equal("ppe_size_mismatch", mismatch.GetProperty("code").GetString());
        Assert.Equal(("JUNIOR", "ADULT"), (mismatch.GetProperty("context").GetProperty("ppe_size").GetString(), mismatch.GetProperty("context").GetProperty("participant_size").GetString()));
        var blocked = await expired.ReadJsonAsync();
        Assert.Equal("ppe_blocked", blocked.GetProperty("code").GetString());
        Assert.Equal("LIFESPAN_EXPIRED", blocked.GetProperty("context").GetProperty("reason").GetString());
        Assert.Equal("EXPIRED_BLOCKED", (await expiredAgain.ReadJsonAsync()).GetProperty("context").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Return_RefusesABarcodeThatIsNotOutOnTheTicket_AndInvalidInput()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketReturnErrors");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        _ = await manager.StockHarnessesAsync("ADULT", 2, "AD");
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var ticket = await op.BookAsync(slot.Id(), AdventureParksDeskSupport.Tomorrow(), ("ADULT", 1));
        var visitors = await factory.SeedVisitorsAsync(world, ticket.Id(), ["ADULT"]);
        _ = await op.DeskAsync(ticket.Id(), "assign-ppe", new { participant_id = visitors[0], barcode = "AD-000001" });

        using var notOut = await op.DeskAsync(ticket.Id(), "return-ppe", new { barcodes = new[] { "AD-000002" } });
        using var invalid = await op.DeskAsync(ticket.Id(), "return-ppe", new { barcodes = new object[] { 5 }, usage_hours = 25 });
        using var missing = await op.DeskAsync(Guid.CreateVersion7().ToString(), "return-ppe");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notOut.StatusCode);
        var problem = await notOut.ReadJsonAsync();
        Assert.Equal("ppe_not_found", problem.GetProperty("code").GetString());
        Assert.Equal("AD-000002", problem.GetProperty("context").GetProperty("barcode").GetString());
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.True(invalidBody.HasError("barcodes.0"));
        Assert.True(invalidBody.HasError("usage_hours"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Briefing_NeedsTheSignedWaiverAndTheInstructor()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketBriefing");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        _ = await manager.StockHarnessesAsync("ADULT", 2, "AD");
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var unsigned = await op.BookAsync(slot.Id(), AdventureParksDeskSupport.Tomorrow(), ("ADULT", 1));
        var signed = await op.BookAsync(slot.Id(), AdventureParksDeskSupport.Tomorrow(), ("ADULT", 1));
        _ = await factory.SeedVisitorsAsync(world, signed.Id(), ["ADULT"]);
        var instructor = Guid.CreateVersion7();

        using var noWaiver = await op.DeskAsync(unsigned.Id(), "briefing", new { instructor_id = instructor });
        using var invalid = await op.DeskAsync(signed.Id(), "briefing");
        using var missing = await op.DeskAsync(Guid.CreateVersion7().ToString(), "briefing", new { instructor_id = instructor });
        using var done = await op.DeskAsync(signed.Id(), "briefing", new { instructor_id = instructor });
        using var shown = await op.GetAtAsync($"{Tickets}/{signed.Id()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noWaiver.StatusCode);
        Assert.Equal("waiver_missing", await noWaiver.ProblemCodeAsync());
        Assert.True((await invalid.ReadJsonAsync()).HasError("instructor_id"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, done.StatusCode);
        Assert.True((await shown.ReadJsonAsync()).GetProperty("data").GetProperty("briefing_completed").GetBoolean());
    }

    [Fact]
    public async Task NoShow_FreesTheHarnessesOfATicketThatNeverStarted()
    {
        var world = await factory.SeedAdventureParksWorldAsync("TicketNoShow");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var day = AdventureParksDeskSupport.Tomorrow();
        _ = await manager.StockHarnessesAsync("ADULT", 1, "AD");
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var ticket = await op.BookAsync(slot.Id(), day, ("ADULT", 1));

        using var otherTenant = await foreign.DeskAsync(ticket.Id(), "no-show");
        using var missing = await op.DeskAsync(Guid.CreateVersion7().ToString(), "no-show");
        using var done = await op.DeskAsync(ticket.Id(), "no-show");
        using var again = await op.DeskAsync(ticket.Id(), "no-show");
        using var availability = await op.GetAtAsync($"{AdventureParksTestSupport.Root}/slots/availability?date={day.Iso()}");
        using var started = await op.DeskAsync(ticket.Id(), "start-course");
        var rebooked = await op.BookAsync(slot.Id(), day, ("ADULT", 1));

        Assert.Equal(HttpStatusCode.NotFound, otherTenant.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("NO_SHOW", (await done.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("adventure_parks_invalid_transition", await again.ProblemCodeAsync());
        var stock = (await availability.ReadJsonAsync()).GetProperty("data").GetProperty("slots")[0].GetProperty("stock").GetProperty("ADULT");
        Assert.Equal(0, stock.GetProperty("booked").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, started.StatusCode);
        Assert.Equal("BOOKED", rebooked.GetProperty("status").GetString());
    }

    private static async Task<string> ByCodeAsync(HttpClient client, string code)
    {
        using var response = await client.GetAtAsync($"{Tickets}/by-code/{code}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<string[]> ListAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Tickets + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(t => t.Id())];
    }
}
