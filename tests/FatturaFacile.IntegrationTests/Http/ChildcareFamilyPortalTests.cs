// <copyright file="ChildcareFamilyPortalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The family portal of childcare: each guardian reaches only its own children.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ChildcareFamilyPortalTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Root = "/api/v1/childcare";
    private const string Portal = "/api/v1/childcare-family";

    /// <summary>A guardian sees only its own children; other families and companies are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Family_ReachesOnlyItsOwnChildren()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareFamilyA");
        var other = await factory.SeedInvoicingWorldAsync("CareFamilyB");
        using var staff = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var strangerStaff = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var mine = await AddFamilyAsync(staff, world.Tenant, "Mia", "mia@family.example");
        var neighbour = await AddFamilyAsync(staff, world.Tenant, "Ada", "ada@family.example");
        var foreign = await AddFamilyAsync(strangerStaff, other.Tenant, "Leo", "leo@family.example");

        // Listed as a relative of another child, without being a guardian: no access to that child.
        using var relative = await staff.PostJsonAsync($"{Root}/children/{neighbour.Child}/reference-persons", new { full_name = "Friend", relationship = "relative", is_guardian = false, can_pick_up = true, portal_contact_id = mine.Contact });
        Assert.Equal(HttpStatusCode.Created, relative.StatusCode);
        using var client = FamilyClient(mine.Token);

        using var children = await client.GetAtAsync($"{Portal}/children");
        var list = (await children.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(1, list.GetArrayLength());
        Assert.Equal("Mia", list[0].GetProperty("first_name").GetString());

        foreach (var child in new[] { neighbour.Child, foreign.Child, Guid.NewGuid().ToString() })
        {
            using var attendance = await client.GetAtAsync($"{Portal}/children/{child}/attendance?month=2026-03");
            using var report = await client.GetAtAsync($"{Portal}/children/{child}/daily-report?date=2026-03-02");
            using var message = await client.PostJsonAsync($"{Portal}/messages", new { child_id = child, body = "Hello" });
            Assert.Equal(HttpStatusCode.NotFound, attendance.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, report.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, message.StatusCode);
        }
    }

    /// <summary>A missing, unknown or replaced link is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Family_InvalidLinks_AreUnauthorized()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareFamilyLinks");
        using var staff = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var family = await AddFamilyAsync(staff, world.Tenant, "Mia", "links@family.example");
        using var anonymous = factory.CreateHttpsClient();
        using var garbage = FamilyClient("nonsense");
        using var old = FamilyClient(family.Token);

        using var missing = await anonymous.GetAtAsync($"{Portal}/children");
        using var unknown = await garbage.GetAtAsync($"{Portal}/children");
        using var before = await old.GetAtAsync($"{Portal}/children");
        using var again = await staff.PostJsonAsync($"{Root}/reference-persons/{family.Person}/portal-access", new { });
        using var after = await old.GetAtAsync($"{Portal}/children");

        Assert.Equal(HttpStatusCode.Unauthorized, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, before.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, again.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, after.StatusCode);
    }

    /// <summary>Attendance, daily report and messages show what the family may see.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Family_AttendanceReportAndMessages()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareFamilyDay");
        using var staff = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var family = await AddFamilyAsync(staff, world.Tenant, "Mia", "day@family.example");
        using var client = FamilyClient(family.Token);

        using var present = await staff.PostJsonAsync($"{Root}/attendances/check-in", new { child_id = family.Child, at = "2026-03-02T08:00:00Z" });
        using var internalNote = await staff.PostJsonAsync($"{Root}/notes", new { child_id = family.Child, date = "2026-03-02", category = "note", body = "internal only", visible_to_family = false });
        using var outbound = await staff.PostJsonAsync($"{Root}/children/{family.Child}/messages", new { body = "Bring boots" });
        Assert.Equal(HttpStatusCode.OK, present.StatusCode);
        Assert.Equal(HttpStatusCode.Created, outbound.StatusCode);

        using var attendance = await client.GetAtAsync($"{Portal}/children/{family.Child}/attendance?month=2026-03");
        using var badMonth = await client.GetAtAsync($"{Portal}/children/{family.Child}/attendance?month=2026-13");
        using var report = await client.GetAtAsync($"{Portal}/children/{family.Child}/daily-report?date=2026-03-02");
        using var noDate = await client.GetAtAsync($"{Portal}/children/{family.Child}/daily-report");
        var days = (await attendance.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("08:00", days[0].GetProperty("check_in_at").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMonth.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDate.StatusCode);
        Assert.DoesNotContain("internal only", await report.Content.ReadAsStringAsync(), StringComparison.Ordinal);

        using var sent = await client.PostJsonAsync($"{Portal}/messages", new { child_id = family.Child, body = "Thank you" });
        using var empty = await client.PostJsonAsync($"{Portal}/messages", new { child_id = family.Child, body = string.Empty });
        using var inbox = await client.GetAtAsync($"{Portal}/messages");
        Assert.Equal(HttpStatusCode.Created, sent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(2, (await inbox.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetArrayLength());

        var messages = await factory.InGlobalScopeAsync(ctx => ctx.ChildcareMessages.IgnoreQueryFilters().Where(m => m.ChildId == Guid.Parse(family.Child)).ToListAsync());
        Assert.NotNull(messages.Single(m => string.Equals(m.Direction, "to_family", StringComparison.Ordinal)).ReadAt);
        Assert.Null(messages.Single(m => string.Equals(m.Direction, "from_family", StringComparison.Ordinal)).ReadAt);
    }

    /// <summary>A guardian downloads and signs only the documents of its own children, once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Family_DocumentsDownloadAndSignature()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareFamilyDocsA");
        var other = await factory.SeedInvoicingWorldAsync("CareFamilyDocsB");
        using var staff = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var strangerStaff = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var mine = await AddFamilyAsync(staff, world.Tenant, "Mia", "docs@family.example");
        var neighbour = await AddFamilyAsync(staff, world.Tenant, "Ada", "docs2@family.example");
        var foreign = await AddFamilyAsync(strangerStaff, other.Tenant, "Leo", "docs3@family.example");
        var own = await AddDocumentAsync(staff, mine.Child, "%PDF-1.4 own");
        var theirs = await AddDocumentAsync(staff, neighbour.Child, "%PDF-1.4 theirs");
        var abroad = await AddDocumentAsync(strangerStaff, foreign.Child, "%PDF-1.4 abroad");
        using var client = FamilyClient(mine.Token);
        var signature = new { signed_name = "Anna Rossi", accept = true };

        using var list = await client.GetAtAsync($"{Portal}/documents");
        var documents = (await list.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(1, documents.GetArrayLength());
        Assert.True(documents[0].GetProperty("has_file").GetBoolean());

        using var download = await client.GetAtAsync($"{Portal}/documents/{own}/download");
        Assert.Equal("%PDF-1.4 own", await download.Content.ReadAsStringAsync());

        // A document that is only requested from the family has no file to download.
        using var form = new MultipartFormDataContent { { new StringContent("Health form"), "title" } };
        using var requested = await staff.PostAsync(new Uri($"{Root}/children/{mine.Child}/documents", UriKind.Relative), form);
        var empty = (await requested.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        using var nothing = await client.GetAtAsync($"{Portal}/documents/{empty}/download");
        Assert.Equal(HttpStatusCode.NotFound, nothing.StatusCode);

        foreach (var id in new[] { theirs, abroad, Guid.NewGuid().ToString() })
        {
            using var denied = await client.GetAtAsync($"{Portal}/documents/{id}/download");
            using var unsigned = await client.PostJsonAsync($"{Portal}/documents/{id}/sign", signature);
            Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, unsigned.StatusCode);
        }

        using var notAccepted = await client.PostJsonAsync($"{Portal}/documents/{own}/sign", new { signed_name = "Anna Rossi", accept = false });
        using var tooShort = await client.PostJsonAsync($"{Portal}/documents/{own}/sign", new { signed_name = "A", accept = true });
        using var signed = await client.PostJsonAsync($"{Portal}/documents/{own}/sign", signature);
        using var twice = await client.PostJsonAsync($"{Portal}/documents/{own}/sign", signature);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAccepted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooShort.StatusCode);
        Assert.Equal("signed", (await signed.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);

        var stored = await factory.InGlobalScopeAsync(ctx => ctx.ChildcareChildDocuments.IgnoreQueryFilters().SingleAsync(d => d.Id == Guid.Parse(own)));
        Assert.Equal(mine.Contact, stored.SignedByContactId);
        Assert.DoesNotContain("Anna", stored.SignedNameProtected, StringComparison.Ordinal);
    }

    /// <summary>Only the invoices of the own children are listed, and skipped billing reasons are translated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Family_InvoicesAndTranslatedSkipReasons()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareFamilyBill");
        using var staff = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var german = await factory.CreateBearerClientAsync(world.OwnerEmail);
        german.DefaultRequestHeaders.Add("X-Language-Code", "de");
        var mine = await AddFamilyAsync(staff, world.Tenant, "Mia", "bill@family.example");
        var neighbour = await AddFamilyAsync(staff, world.Tenant, "Ada", "bill2@family.example");
        var unplanned = await AddFamilyAsync(staff, world.Tenant, "Noa", "bill3@family.example");

        using var plan = await staff.PostJsonAsync($"{Root}/fee-plans", new { name = "Flat", basis = "monthly_flat", amount = 800, tax_rate = 22, currency = "EUR" });
        var planId = (await plan.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        foreach (var child in new[] { mine.Child, neighbour.Child })
        {
            using var fee = await staff.PostJsonAsync($"{Root}/children/{child}/fees", new { fee_plan_id = planId, valid_from = "2026-01-01" });
            Assert.Equal(HttpStatusCode.Created, fee.StatusCode);
        }

        using var run = await german.PostJsonAsync($"{Root}/billing/runs", new { period = "2026-03", date = "2026-03-31" });
        var result = (await run.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(unplanned.Child, result.GetProperty("skipped")[0].GetProperty("child_id").GetString());
        Assert.Equal("Kein Tarif für diesen Monat.", result.GetProperty("skipped")[0].GetProperty("reason").GetString());

        using var client = FamilyClient(mine.Token);
        using var invoices = await client.GetAtAsync($"{Portal}/invoices");
        var rows = (await invoices.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(1, rows.GetArrayLength());
        Assert.Equal("976.00", rows[0].GetProperty("total_gross").GetString());
    }

    private static async Task<string> AddDocumentAsync(HttpClient client, string childId, string content)
    {
        using var form = new MultipartFormDataContent { { new StringContent("Consent"), "title" } };
        form.Add(new ByteArrayContent(Encoding.UTF8.GetBytes(content)), "file", "form.pdf");
        using var response = await client.PostAsync(new Uri($"{Root}/children/{childId}/documents", UriKind.Relative), form);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
    }

    private HttpClient FamilyClient(string token)
    {
        var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Family-Token", token);
        return client;
    }

    private async Task<Family> AddFamilyAsync(HttpClient staff, Guid tenant, string firstName, string email)
    {
        var contact = await factory.AddContactAsync(tenant, $"Family {firstName}", configure: c => c.SetChannels(email, null));
        using var created = await staff.PostJsonAsync($"{Root}/children", new { billing_contact_id = contact, first_name = firstName, last_name = "Rossi", enrolled_on = "2026-01-01" });
        var child = (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        using var added = await staff.PostJsonAsync($"{Root}/children/{child}/reference-persons", new { full_name = $"Parent {firstName}", relationship = "mother", is_guardian = true, can_pick_up = true, portal_contact_id = contact });
        var person = (await added.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        using var access = await staff.PostJsonAsync($"{Root}/reference-persons/{person}/portal-access", new { });
        Assert.Equal(HttpStatusCode.Accepted, access.StatusCode);
        var link = factory.Mailer.MagicLinks.Last(m => string.Equals(m.RecipientEmail, email, StringComparison.Ordinal)).VerifyUrl;
        return new Family(contact, child, person, link[(link.IndexOf("token=", StringComparison.Ordinal) + 6)..]);
    }

    private sealed record Family(Guid Contact, string Child, string Person, string Token);
}
