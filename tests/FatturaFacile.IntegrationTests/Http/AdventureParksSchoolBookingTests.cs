// <copyright file="AdventureParksSchoolBookingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdventureParksSchoolBookingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Bookings = AdventureParksSchoolSupport.Bookings;

    [Fact]
    public async Task ABooking_IsCreatedPricedReadChangedAndDeleted()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SchoolCrud");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        var ids = await manager.WorkshopIdsAsync();
        var day = AdventureParksDeskSupport.Tomorrow();

        var created = await manager.CreateSchoolBookingAsync(
            day,
            [ids["BEES"], ids["GARDEN"]],
            ("paying_students", 31),
            ("accompanying_teachers", 6),
            ("picnic_reserved", true));
        var id = created.Id();

        Assert.Equal("DRAFT", created.GetProperty("status").GetString());
        Assert.Equal((3, 3, 38), (created.GetProperty("free_teachers").GetInt32(), created.GetProperty("charged_teachers").GetInt32(), created.GetProperty("picnic_seats").GetInt32()));
        Assert.Equal(442m, created.GetProperty("total_amount").GetDecimal());
        Assert.Equal(10m, created.GetProperty("vat_rate").GetDecimal());
        Assert.True(created.GetProperty("split_payment").GetBoolean());
        Assert.Equal(day.Iso(), created.GetProperty("visit_date").GetString());
        Assert.Equal(["BEES", "GARDEN"], created.GetProperty("workshops").EnumerateArray().Select(w => w.GetProperty("code").GetString()));
        Assert.Equal(JsonValueKind.Null, created.GetProperty("fattura_invoice_id").ValueKind);

        using var shown = await op.GetAtAsync($"{Bookings}/{id}");
        using var listed = await op.GetAtAsync(Bookings);
        using var draftOnly = await op.GetAtAsync(Bookings + "?status=DRAFT");
        using var confirmedOnly = await op.GetAtAsync(Bookings + "?status=CONFIRMED");
        using var badStatus = await op.GetAtAsync(Bookings + "?status=NOPE");
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(id, (await shown.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal([id], (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(b => b.Id()));
        Assert.Single((await draftOnly.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await confirmedOnly.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.True((await badStatus.ReadJsonAsync()).GetProperty("errors").TryGetProperty("status", out _));

        using var updated = await manager.PutAsJsonAsync(
            $"{Bookings}/{id}",
            AdventureParksSchoolSupport.SchoolBody(day, [ids["BEES"]], ("institute_name", "Scuola Nuova"), ("split_payment", false), ("cig_code", null)));
        var change = (await updated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("Scuola Nuova", change.GetProperty("institute_name").GetString());
        Assert.False(change.GetProperty("split_payment").GetBoolean());
        Assert.Equal(JsonValueKind.Null, change.GetProperty("cig_code").ValueKind);
        Assert.Equal(["BEES"], change.GetProperty("workshops").EnumerateArray().Select(w => w.GetProperty("code").GetString()));
        Assert.Equal(147m, change.GetProperty("total_amount").GetDecimal());
        Assert.True(change.GetProperty("picnic_reserved").GetBoolean());
        Assert.Equal(24, change.GetProperty("picnic_seats").GetInt32());

        using var deleted = await manager.DeleteAtAsync($"{Bookings}/{id}");
        using var gone = await manager.GetAtAsync($"{Bookings}/{id}");
        using var goneAgain = await manager.DeleteAtAsync($"{Bookings}/{id}");
        using var goneUpdate = await manager.PutAsJsonAsync($"{Bookings}/{id}", AdventureParksSchoolSupport.SchoolBody(day, [ids["BEES"]]));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal("adventure_parks_school_booking_not_found", await gone.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, goneAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, goneUpdate.StatusCode);
    }

    [Fact]
    public async Task TheQuote_IsComputedFromTheQueryString()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SchoolQuote");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        var ids = await op.WorkshopIdsAsync();
        const string path = Bookings + "/quote";

        using var bracketed = await op.GetAtAsync($"{path}?paying_students=31&disabled_students=1&accompanying_teachers=6&workshop_ids[]={ids["BEES"]}&workshop_ids[]={ids["GARDEN"]}");
        using var indexed = await op.GetAtAsync($"{path}?paying_students=31&disabled_students=1&accompanying_teachers=6&workshop_ids[0]={ids["BEES"]}&workshop_ids[1]={ids["GARDEN"]}");
        using var repeated = await op.GetAtAsync($"{path}?paying_students=31&disabled_students=1&accompanying_teachers=6&workshop_ids={ids["BEES"]}&workshop_ids={ids["GARDEN"]}");
        using var bare = await op.GetAtAsync($"{path}?paying_students=10");

        foreach (var response in new[] { bracketed, indexed, repeated })
        {
            var quote = (await response.ReadJsonAsync()).GetProperty("data");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal((3, 3, 38, 442m), (quote.GetProperty("free_teachers").GetInt32(), quote.GetProperty("charged_teachers").GetInt32(), quote.GetProperty("picnic_seats").GetInt32(), quote.GetProperty("total_amount").GetDecimal()));
        }

        var empty = (await bare.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0, 0, 10, 0m), (empty.GetProperty("free_teachers").GetInt32(), empty.GetProperty("charged_teachers").GetInt32(), empty.GetProperty("picnic_seats").GetInt32(), empty.GetProperty("total_amount").GetDecimal()));
    }

    [Fact]
    public async Task TheQuote_RefusesBadNumbersBadIdentifiersAndUnknownWorkshops()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SchoolQuoteInvalid");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        const string path = Bookings + "/quote";

        using var invalid = await op.GetAtAsync($"{path}?paying_students=x&disabled_students=-1&accompanying_teachers=501&workshop_ids[]=zzz");
        using var missing = await op.GetAtAsync(path);
        using var unknown = await op.GetAtAsync($"{path}?paying_students=5&workshop_ids[]={Guid.CreateVersion7()}");

        var errors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(errors.TryGetProperty("paying_students", out _));
        Assert.True(errors.TryGetProperty("disabled_students", out _));
        Assert.True(errors.TryGetProperty("accompanying_teachers", out _));
        Assert.True(errors.TryGetProperty("workshop_ids.0", out _));
        Assert.True((await missing.ReadJsonAsync()).GetProperty("errors").TryGetProperty("paying_students", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal("workshop_not_found", await unknown.ProblemCodeAsync());
    }

    [Fact]
    public async Task TheBody_IsValidatedAndTypeErrorsAreReportedWithTheOthers()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SchoolInvalid");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);

        using var empty = await manager.PostAsJsonAsync(Bookings, new { });
        using var broken = await manager.PostAsJsonAsync(Bookings, new { institute_name = string.Empty, ipa_office_code = "U", split_payment = true, workshop_ids = new[] { "a", "a" }, paying_students = 0, start_time = "10:00", end_time = "09:00" });
        using var typed = await manager.PostAsJsonAsync(Bookings, new { institute_name = "Scuola", ipa_office_code = "UF1234", cig_code = "ABCDE12345", visit_date = "tomorrow", start_time = "09:00", end_time = "10:00", workshop_ids = "not-a-list", paying_students = "many", picnic_reserved = "maybe" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var required = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "institute_name", "ipa_office_code", "cig_code", "visit_date", "start_time", "end_time", "workshop_ids", "paying_students" })
        {
            Assert.True(required.TryGetProperty(field, out _), field);
        }

        var errors = (await broken.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "institute_name", "ipa_office_code", "end_time", "workshop_ids.0", "workshop_ids.1", "paying_students" })
        {
            Assert.True(errors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        var typeErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "visit_date", "workshop_ids", "paying_students", "picnic_reserved" })
        {
            Assert.True(typeErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task ThePicnicArea_HoldsAtMostItsCapacityPerDay()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SchoolPicnic");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var bees = (await manager.WorkshopIdsAsync())["BEES"];
        var day = AdventureParksDeskSupport.Tomorrow();
        var first = await manager.CreateSchoolBookingAsync(day, [bees], ("picnic_reserved", true), ("paying_students", 30), ("disabled_students", 0), ("accompanying_teachers", 0));

        using var full = await manager.PostAsJsonAsync(Bookings, AdventureParksSchoolSupport.SchoolBody(day, [bees], ("picnic_reserved", true), ("paying_students", 31), ("disabled_students", 0), ("accompanying_teachers", 0)));
        var fits = await manager.CreateSchoolBookingAsync(day, [bees], ("picnic_reserved", true), ("paying_students", 30), ("disabled_students", 0), ("accompanying_teachers", 0));
        using var nextDay = await manager.PostAsJsonAsync(Bookings, AdventureParksSchoolSupport.SchoolBody(day.AddDays(1), [bees], ("picnic_reserved", true), ("paying_students", 60), ("disabled_students", 0), ("accompanying_teachers", 0)));
        using var withoutPicnic = await manager.PostAsJsonAsync(Bookings, AdventureParksSchoolSupport.SchoolBody(day, [bees], ("paying_students", 500)));
        using var resize = await manager.PutAsJsonAsync($"{Bookings}/{first.Id()}", AdventureParksSchoolSupport.SchoolBody(day, [bees], ("picnic_reserved", true), ("paying_students", 30), ("disabled_students", 0), ("accompanying_teachers", 0)));

        var refusal = await full.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, full.StatusCode);
        Assert.Equal("picnic_capacity_exceeded", refusal.GetProperty("code").GetString());
        Assert.Equal((60, 30, 31), (refusal.GetProperty("context").GetProperty("capacity").GetInt32(), refusal.GetProperty("context").GetProperty("taken").GetInt32(), refusal.GetProperty("context").GetProperty("requested").GetInt32()));
        Assert.Equal(30, fits.GetProperty("picnic_seats").GetInt32());
        Assert.Equal(HttpStatusCode.Created, nextDay.StatusCode);
        Assert.Equal(HttpStatusCode.Created, withoutPicnic.StatusCode);
        Assert.Equal(HttpStatusCode.OK, resize.StatusCode);
    }

    [Fact]
    public async Task TheCustomerContact_MustExistInTheCompany()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SchoolContact");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var bees = (await manager.WorkshopIdsAsync())["BEES"];
        var day = AdventureParksDeskSupport.Tomorrow();
        var contact = await owner.CreateAsync("/api/v1/crm/contacts", new { type = "customer", company_name = "Scuola Elementare", country = "IT" });
        var theirs = await foreign.CreateAsync("/api/v1/crm/contacts", new { type = "customer", company_name = "Altra Scuola", country = "IT" });

        var linked = await manager.CreateSchoolBookingAsync(day, [bees], ("customer_contact_id", contact.Id()));
        using var unknown = await manager.PostAsJsonAsync(Bookings, AdventureParksSchoolSupport.SchoolBody(day, [bees], ("customer_contact_id", Guid.CreateVersion7())));
        using var foreignContact = await manager.PostAsJsonAsync(Bookings, AdventureParksSchoolSupport.SchoolBody(day, [bees], ("customer_contact_id", theirs.Id())));

        Assert.Equal(contact.Id(), linked.GetProperty("customer_contact_id").GetString());
        foreach (var refusal in new[] { unknown, foreignContact })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, refusal.StatusCode);
            Assert.Equal("adventure_parks_contact_invalid", await refusal.ProblemCodeAsync());
            Assert.True((await refusal.ReadJsonAsync()).GetProperty("errors").TryGetProperty("customer_contact_id", out _));
        }
    }

    [Fact]
    public async Task TheLifeCycle_EndsInAnInvoiceThatCarriesThePublicAdministrationReferences()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SchoolInvoice");
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2024, DateTime.UtcNow.Year + 2);
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var bees = (await manager.WorkshopIdsAsync())["BEES"];
        var day = AdventureParksDeskSupport.Tomorrow();
        var id = (await manager.CreateSchoolBookingAsync(day, [bees])).Id();

        using var operatorConfirm = await op.SchoolActionAsync(id, "confirm");
        using var earlyInvoice = await owner.SchoolActionAsync(id, "generate-fattura-pa");
        using var earlyComplete = await manager.SchoolActionAsync(id, "complete");
        using var confirmed = await manager.SchoolActionAsync(id, "confirm");
        using var confirmedAgain = await manager.SchoolActionAsync(id, "confirm");
        using var lockedDelete = await manager.DeleteAtAsync($"{Bookings}/{id}");
        using var managerInvoice = await manager.SchoolActionAsync(id, "generate-fattura-pa");
        using var readerInvoice = await reader.SchoolActionAsync(id, "generate-fattura-pa");
        using var invoiced = await owner.SchoolActionAsync(id, "generate-fattura-pa");
        using var invoicedAgain = await owner.SchoolActionAsync(id, "generate-fattura-pa");
        using var lockedUpdate = await manager.PutAsJsonAsync($"{Bookings}/{id}", AdventureParksSchoolSupport.SchoolBody(day, [bees]));
        using var invoicedDelete = await manager.DeleteAtAsync($"{Bookings}/{id}");

        Assert.Equal(HttpStatusCode.Forbidden, operatorConfirm.StatusCode);
        Assert.Equal("module_access_denied", await operatorConfirm.ProblemCodeAsync());
        Assert.Equal("booking_not_confirmed", await earlyInvoice.ProblemCodeAsync());
        Assert.Equal("adventure_parks_invalid_transition", await earlyComplete.ProblemCodeAsync());
        Assert.Equal("CONFIRMED", (await confirmed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("adventure_parks_invalid_transition", await confirmedAgain.ProblemCodeAsync());
        Assert.Equal("booking_locked", await lockedDelete.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Forbidden, managerInvoice.StatusCode);
        Assert.Equal("module_access_denied", await managerInvoice.ProblemCodeAsync());
        Assert.Contains("adventure_parks_invoice", (await managerInvoice.ReadJsonAsync()).GetProperty("message").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, readerInvoice.StatusCode);

        Assert.Equal(HttpStatusCode.OK, invoiced.StatusCode);
        var booking = (await invoiced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("INVOICED", booking.GetProperty("status").GetString());
        Assert.False(string.IsNullOrWhiteSpace(booking.GetProperty("fattura_number").GetString()));
        Assert.NotEqual(JsonValueKind.Null, booking.GetProperty("invoiced_at").ValueKind);
        Assert.NotNull(booking.GetProperty("customer_contact_id").GetString());
        Assert.Equal("already_invoiced", await invoicedAgain.ProblemCodeAsync());
        Assert.Equal("already_invoiced", await lockedUpdate.ProblemCodeAsync());
        Assert.Equal("booking_locked", await invoicedDelete.ProblemCodeAsync());

        var invoiceId = Guid.Parse(booking.GetProperty("fattura_invoice_id").GetString()!);
        var invoice = await factory.InGlobalScopeAsync(context => context.Set<Invoice>().IgnoreQueryFilters().SingleAsync(i => i.Id == invoiceId));
        Assert.Equal(world.Tenant, invoice.TenantId);
        Assert.Equal(("ABCDE12345", "J12B34567890001", "MIEE12345A", "order"), (invoice.PaCig, invoice.PaCup, invoice.PaReferenceId, invoice.PaReferenceBlock));
        Assert.Equal((DateOnly?)day, invoice.PaReferenceDate);
        Assert.True(invoice.SplitPayment);
        Assert.Equal(147m, invoice.TotalNet);
        Assert.Equal(14.7m, invoice.TotalTax);
        Assert.Contains("Scuola Primaria Manzoni", invoice.Notes, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ACompletedVisit_CanStillBeInvoiced()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SchoolCompleted");
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2024, DateTime.UtcNow.Year + 2);
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bees = (await manager.WorkshopIdsAsync())["BEES"];
        var id = (await manager.CreateSchoolBookingAsync(AdventureParksDeskSupport.Tomorrow(), [bees], ("split_payment", false), ("cig_code", null))).Id();

        _ = await manager.SchoolActionAsync(id, "confirm");
        using var completed = await manager.SchoolActionAsync(id, "complete");
        using var invoiced = await owner.SchoolActionAsync(id, "generate-fattura-pa");

        Assert.Equal("COMPLETED", (await completed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, invoiced.StatusCode);
        Assert.Equal("INVOICED", (await invoiced.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task AWorkshopThatASchoolBooked_CannotBeDeleted()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SchoolWorkshopUse");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bees = (await manager.WorkshopIdsAsync())["BEES"];
        using var copy = await manager.PutAsJsonAsync($"{AdventureParksTestSupport.Root}/workshops/{bees}", new { price_per_student = 9 });
        var own = (await copy.ReadJsonAsync()).GetProperty("data").Id();
        var booking = await manager.CreateSchoolBookingAsync(AdventureParksDeskSupport.Tomorrow(), [own]);

        using var refused = await owner.DeleteAtAsync($"{AdventureParksTestSupport.Root}/workshops/{own}");
        _ = await manager.DeleteAtAsync($"{Bookings}/{booking.Id()}");
        using var allowed = await owner.DeleteAtAsync($"{AdventureParksTestSupport.Root}/workshops/{own}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("workshop_in_use", await refused.ProblemCodeAsync());
        Assert.True(allowed.IsSuccessStatusCode);
    }

    [Fact]
    public async Task ACompany_NeverSeesTheBookingsOrTheWorkshopCopiesOfAnother()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SchoolTenancy");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var bees = (await manager.WorkshopIdsAsync())["BEES"];
        var day = AdventureParksDeskSupport.Tomorrow();
        var id = (await manager.CreateSchoolBookingAsync(day, [bees])).Id();
        using var foreignCopy = await foreign.PutAsJsonAsync($"{AdventureParksTestSupport.Root}/workshops/{bees}", new { price_per_student = 11 });
        var theirWorkshop = (await foreignCopy.ReadJsonAsync()).GetProperty("data").Id();

        using var shown = await foreign.GetAtAsync($"{Bookings}/{id}");
        using var listed = await foreign.GetAtAsync(Bookings);
        using var updated = await foreign.PutAsJsonAsync($"{Bookings}/{id}", AdventureParksSchoolSupport.SchoolBody(day, [bees]));
        using var confirmed = await foreign.SchoolActionAsync(id, "confirm");
        using var deleted = await foreign.DeleteAtAsync($"{Bookings}/{id}");
        using var borrowed = await manager.PostAsJsonAsync(Bookings, AdventureParksSchoolSupport.SchoolBody(day, [theirWorkshop]));

        Assert.Equal(HttpStatusCode.NotFound, shown.StatusCode);
        Assert.Empty((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, updated.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, confirmed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, borrowed.StatusCode);
        Assert.Equal("workshop_not_found", await borrowed.ProblemCodeAsync());
    }

    [Fact]
    public async Task CreatingWithAnIdempotencyKey_ReplaysTheStoredBooking()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SchoolIdempotency");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var bees = (await manager.WorkshopIdsAsync())["BEES"];
        var body = AdventureParksSchoolSupport.SchoolBody(AdventureParksDeskSupport.Tomorrow(), [bees]);
        var key = "school-" + Guid.NewGuid().ToString("N");

        using var first = await manager.PostIdempotentAsync(Bookings, body, key);
        using var replay = await manager.PostIdempotentAsync(Bookings, body, key);
        using var list = await manager.GetAtAsync(Bookings);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }
}
