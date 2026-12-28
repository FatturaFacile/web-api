// <copyright file="AssociationsDeskTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of course setup, credentials, donations and enrolment applications (T2-12).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsDeskTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Admin = "/api/v1/associations";

    /// <summary>Every route needs a user, writes need the write level and stay inside the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccessAndTenant()
    {
        var seed = await factory.SeedDeskAsync();
        var other = await factory.SeedDeskAsync();
        using var anonymous = factory.CreateHttpsClient();
        foreach (var path in new[] { "donations", "enrolment-applications", $"courses/{seed.Base.EventId}/registrations" })
        {
            using var response = await anonymous.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        using var reader = await factory.CreateBearerClientAsync(seed.Base.Base.World.ReaderEmail);
        using var write = await reader.PostAsJsonAsync($"{Admin}/donations", new { kind = "money", amount = 1 });
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        using var revoke = await reader.DeleteAsync($"{Admin}/credentials/{seed.CredentialId}");
        Assert.Equal(HttpStatusCode.Forbidden, revoke.StatusCode);
        using var personal = await reader.GetAsync($"{Admin}/enrolment-applications/{seed.ApplicationId}");
        Assert.Equal(HttpStatusCode.Forbidden, personal.StatusCode);

        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        foreach (var path in new[] { $"courses/{other.Base.EventId}/registrations", $"enrolment-applications/{other.ApplicationId}", $"donation-receipts/{Guid.NewGuid()}/pdf" })
        {
            using var response = await owner.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        using var foreignCredential = await owner.DeleteAsync($"{Admin}/credentials/{other.CredentialId}");
        Assert.Equal(HttpStatusCode.NotFound, foreignCredential.StatusCode);
        using var foreignApproval = await owner.PostAsJsonAsync($"{Admin}/enrolment-applications/{other.ApplicationId}/approve", new { });
        Assert.Equal(HttpStatusCode.NotFound, foreignApproval.StatusCode);
        using var foreignDonor = await owner.PostAsJsonAsync($"{Admin}/donations", new { kind = "in_kind", amount = 5, in_kind_description = "Chairs", received_on = Today(), donor_id = other.DonorId });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignDonor.StatusCode);
    }

    /// <summary>Instructors, lesson times, pauses and ticket types are added to a course.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Course_IsSetUp()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var course = $"{Admin}/courses/{seed.Base.CourseId}";

        using var taken = await owner.PostAsJsonAsync($"{course}/instructors", new { member_id = seed.Base.Base.AdultId });
        Assert.Equal(HttpStatusCode.Conflict, taken.StatusCode);
        using var assigned = await owner.PostAsJsonAsync($"{course}/instructors", new { member_id = seed.Base.Base.MinorId });
        Assert.Equal("Luca Bianchi", (await assigned.DataAsync(HttpStatusCode.Created)).GetProperty("name").GetString());

        using var backwards = await owner.PostAsJsonAsync($"{course}/schedules", new { pattern = "weekday", weekday = 1, starts_at = "19:00", ends_at = "18:00" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        using var schedule = await owner.PostAsJsonAsync($"{course}/schedules", new { pattern = "weekday", weekday = 1, starts_at = "18:00", ends_at = "19:30" });
        Assert.Equal("19:30", (await schedule.DataAsync(HttpStatusCode.Created)).GetProperty("ends_at").GetString());

        using var pause = await owner.PostAsJsonAsync($"{course}/suspensions", new { starts_on = Today(), ends_on = Today(), reason = "Works" });
        Assert.Equal("Works", (await pause.DataAsync(HttpStatusCode.Created)).GetProperty("reason").GetString());

        using var ticket = await owner.PostAsJsonAsync($"{Admin}/courses/{seed.Base.EventId}/ticket-types", new { name = "Reduced", price = "5.50", quantity = 10 });
        Assert.Equal(5.5m, (await ticket.DataAsync(HttpStatusCode.Created)).GetProperty("price").GetDecimal());
        using var registrations = await owner.GetAsync($"{Admin}/courses/{seed.Base.EventId}/registrations");
        var rows = await registrations.DataAsync();
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal("Entry", rows[0].GetProperty("ticket_type").GetProperty("name").GetString());

        using var revoked = await owner.DeleteAsync($"{Admin}/credentials/{seed.CredentialId}");
        Assert.Equal(HttpStatusCode.NoContent, revoked.StatusCode);
    }

    /// <summary>A donation is recorded, receipted once, printed and cancelled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Donations_AreReceipted()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync($"{Admin}/donations", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        using var unposted = await owner.PostAsJsonAsync($"{Admin}/donations", new { kind = "money", amount = 20, received_on = Today(), payment_method = "cash" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unposted.StatusCode);

        using var created = await owner.PostAsJsonAsync($"{Admin}/donations", new { kind = "money", amount = "20.00", received_on = Today(), payment_method = "cash", donor_id = seed.DonorId, revenue_account_id = seed.AccountId });
        var donation = await created.DataAsync(HttpStatusCode.Created);
        Assert.NotEqual(Guid.Empty, donation.GetProperty("journal_entry_id").GetGuid());
        var receiptPath = $"{Admin}/donations/{donation.GetProperty("id").GetString()}/receipt";
        using var issued = await owner.PostAsync(receiptPath, content: null);
        var receipt = await issued.DataAsync(HttpStatusCode.Created);
        Assert.Equal("Maria Rossi", receipt.GetProperty("holder").GetProperty("name").GetString());
        using var twice = await owner.PostAsync(receiptPath, content: null);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);

        var entry = $"{Admin}/donation-receipts/{receipt.GetProperty("id").GetString()}";
        using var pdf = await owner.GetAsync($"{entry}/pdf");
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        using var noReason = await owner.PostAsJsonAsync($"{entry}/cancel", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        using var cancelled = await owner.PostAsJsonAsync($"{entry}/cancel", new { reason = "Wrong donor" });
        Assert.Equal("Wrong donor", (await cancelled.DataAsync()).GetProperty("cancellation_reason").GetString());
        using var again = await owner.PostAsJsonAsync($"{entry}/cancel", new { reason = "Again" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);

        using var anonymousGift = await owner.PostAsJsonAsync($"{Admin}/donations", new { kind = "in_kind", amount = 5, in_kind_description = "Chairs", received_on = Today() });
        var gift = await anonymousGift.DataAsync(HttpStatusCode.Created);
        using var noDonor = await owner.PostAsync($"{Admin}/donations/{gift.GetProperty("id").GetString()}/receipt", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDonor.StatusCode);

        using var list = await owner.GetAsync($"{Admin}/donations?donor_id={seed.DonorId}");
        var page = await list.DataAsync();
        Assert.Equal(1, page.GetArrayLength());
        Assert.Equal(1, page[0].GetProperty("receipts").GetArrayLength());
    }

    /// <summary>An application is read with its data and decided once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Applications_AreDecidedOnce()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var entry = $"{Admin}/enrolment-applications/{seed.ApplicationId}";

        using var list = await owner.GetAsync($"{Admin}/enrolment-applications?status=submitted");
        Assert.Equal(1, (await list.DataAsync()).GetArrayLength());
        using var shown = await owner.GetAsync(entry);
        var detail = await shown.DataAsync();
        Assert.Equal("Anna", detail.GetProperty("payload").GetProperty("person").GetProperty("first_name").GetString());

        using var tooLong = await owner.PostAsJsonAsync($"{entry}/reject", new { notes = new string('x', 1001) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        using var rejected = await owner.PostAsJsonAsync($"{entry}/reject", new { reference = "Board 3", notes = "No places" });
        Assert.Equal("rejected", (await rejected.DataAsync()).GetProperty("status").GetString());
        using var late = await owner.PostAsJsonAsync($"{entry}/approve", new { });
        Assert.Equal(HttpStatusCode.Conflict, late.StatusCode);
    }

    private static string Today() => DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
