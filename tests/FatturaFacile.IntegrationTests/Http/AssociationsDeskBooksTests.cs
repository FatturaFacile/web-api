// <copyright file="AssociationsDeskBooksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the 5x1000 use, instalments, fee payments, Law 398/1991 register and meeting removals (T2-14).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsDeskBooksTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Admin = "/api/v1/associations";

    private static readonly string Today = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Every route needs a user and the capability, and unknown records are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccessAndUnknownRecords()
    {
        var seed = await factory.SeedDeskAsync();
        var id = Guid.NewGuid();
        var year = DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture);
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.Base.Base.World.ReaderEmail);
        foreach (var path in new[] { $"five-per-mille/{id}/csv", $"five-per-mille/{id}/report", "instalments", $"lex398/{year}/monitor", $"lex398/{year}/register", $"lex398/{year}/register/csv", $"meeting-attachments/{id}/download" })
        {
            using var unauthenticated = await anonymous.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            using var forbidden = await reader.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        foreach (var path in new[] { $"five-per-mille/{id}/csv", $"five-per-mille/{id}/report", $"meeting-attachments/{id}/download" })
        {
            using var missing = await owner.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }

        foreach (var path in new[] { $"guardians/{id}", $"meeting-participants/{id}", $"meeting-participants/{id}/proxy" })
        {
            using var missing = await owner.DeleteAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }

        using var link = await owner.PostAsync($"{Admin}/instalments/{id}/payment-link", content: null);
        Assert.Equal(HttpStatusCode.NotFound, link.StatusCode);
        using var pay = await owner.PostAsJsonAsync($"{Admin}/instalments/{id}/payments", new { amount = "1", paid_on = Today, method = "cash" });
        Assert.Equal(HttpStatusCode.NotFound, pay.StatusCode);
    }

    /// <summary>Expenses are kept within the amount received and reported by category.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task FivePerMille_ExpensesAreReportedAndExported()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var categoryId = await AddAsync(seed, new AssociationExpenseCategory { Scope = "five_per_mille", Code = "A", Name = "=Staff" });
        using var created = await owner.PostAsJsonAsync($"{Admin}/five-per-mille", new { reference_year = "2025", received_on = "2026-03-01", amount = "100.00" });
        var path = $"{Admin}/five-per-mille/{(await created.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";

        using var invalid = await owner.PostAsJsonAsync($"{path}/expenses", new { amount = 0 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var unknown = await owner.PostAsJsonAsync($"{path}/expenses", new { category_id = Guid.NewGuid(), incurred_on = "2026-04-01", description = "x", amount = "1" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        using var spent = await owner.PostAsJsonAsync($"{path}/expenses", new { category_id = categoryId, incurred_on = "2026-04-01", description = "Salaries", amount = "60.00" });
        Assert.Equal(HttpStatusCode.Created, spent.StatusCode);
        using var tooMuch = await owner.PostAsJsonAsync($"{path}/expenses", new { category_id = categoryId, incurred_on = "2026-04-02", description = "More", amount = "40.01" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);

        using var report = await owner.GetAsync($"{path}/report");
        var data = await report.DataAsync();
        Assert.Equal(60m, data.GetProperty("spent").AsDecimal());
        Assert.Equal(40m, data.GetProperty("remaining").AsDecimal());
        Assert.Equal("A", data.GetProperty("categories")[0].GetProperty("code").GetString());

        using var csv = await owner.GetAsync($"{path}/csv");
        Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
        var text = await csv.Content.ReadAsStringAsync();
        Assert.Contains("Salaries", text, StringComparison.Ordinal);
        Assert.DoesNotContain(";=Staff", text, StringComparison.Ordinal);
    }

    /// <summary>A guardian is removed once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Guardians_AreRemoved()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        Guid id;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            id = (await db.Set<AssociationGuardianship>().IgnoreQueryFilters().SingleAsync(g => g.MinorMemberId == seed.Base.Base.MinorId)).Id;
        }

        using var removed = await owner.DeleteAsync($"{Admin}/guardians/{id}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        using var again = await owner.DeleteAsync($"{Admin}/guardians/{id}");
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    /// <summary>A desk payment posts its document and collection; the reversal credits it back.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task FeePayments_ReachTheLedgerAndAreReversed()
    {
        var seed = await factory.SeedDeskAsync();
        var year = DateTime.UtcNow.Year;
        _ = await factory.SeedPostingLedgerAsync(seed.Base.Base.World.Tenant, year, year);
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var instalment = $"{Admin}/instalments/{seed.Base.Base.InstalmentId}";

        using var list = await owner.GetAsync($"{Admin}/instalments?status=open&member_id={seed.Base.Base.AdultId}");
        Assert.True((await list.DataAsync()).GetArrayLength() > 0);
        using var link = await owner.PostAsync($"{instalment}/payment-link", content: null);
        Assert.StartsWith("/local-payment/", (await link.DataAsync(HttpStatusCode.Created)).GetProperty("url").GetString(), StringComparison.Ordinal);

        using var invalid = await owner.PostAsJsonAsync($"{instalment}/payments", new { amount = "0", method = "gold" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var tooMuch = await owner.PostAsJsonAsync($"{instalment}/payments", new { amount = "100000", paid_on = Today, method = "cash" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        using var paid = await owner.PostAsJsonAsync($"{instalment}/payments", new { amount = "120.00", paid_on = Today, method = "cash" });
        var payment = await paid.DataAsync(HttpStatusCode.Created);
        var number = payment.GetProperty("receipt").GetProperty("number").GetString()!;
        using var closed = await owner.PostAsync($"{instalment}/payment-link", content: null);
        Assert.Equal(HttpStatusCode.Conflict, closed.StatusCode);

        var document = await DocumentAsync(seed, number);
        Assert.Equal(120m, document.TotalGross);
        Assert.Equal(120m, document.TotalPaid);
        Assert.NotNull(document.JournalEntryId);

        using var reversed = await owner.PostAsJsonAsync($"{Admin}/fee-payments/{payment.GetProperty("id").GetString()}/reverse", new { reason = "Bounced" });
        Assert.Equal(HttpStatusCode.OK, reversed.StatusCode);
        var creditNote = await DocumentAsync(seed, "NC-" + number);
        Assert.Equal(document.Id, creditNote.RelatedInvoiceId);
        Assert.Equal(120m, (await DocumentAsync(seed, number)).TotalPaid);
    }

    /// <summary>The register takes manual entries only when enabled and never the fee documents.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lex398_RecordsMonitorsAndExports()
    {
        var seed = await factory.SeedDeskAsync();
        var year = DateTime.UtcNow.Year;
        _ = await factory.SeedPostingLedgerAsync(seed.Base.Base.World.Tenant, year, year);
        var register398 = string.Create(CultureInfo.InvariantCulture, $"{Admin}/lex398/{year}");
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var entry = new { entry_date = Today, document_number = "1", taxable_amount = "100.00", vat_rate = "22", vat_amount = "22.00" };

        using var disabled = await owner.PostAsJsonAsync($"{Admin}/lex398/entries", entry);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, disabled.StatusCode);
        await EnableLex398Async(seed);
        using var invalid = await owner.PostAsJsonAsync($"{Admin}/lex398/entries", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var recorded = await owner.PostAsJsonAsync($"{Admin}/lex398/entries", entry);
        Assert.Equal(122m, (await recorded.DataAsync(HttpStatusCode.Created)).GetProperty("total_amount").AsDecimal());

        using var paid = await owner.PostAsJsonAsync($"{Admin}/instalments/{seed.Base.Base.InstalmentId}/payments", new { amount = "120.00", paid_on = Today, method = "cash" });
        Assert.Equal(HttpStatusCode.Created, paid.StatusCode);
        using var synced = await owner.PostAsync($"{register398}/sync-invoices", content: null);
        Assert.Equal(0, (await synced.DataAsync()).GetProperty("added").GetInt32());

        using var monitor = await owner.GetAsync($"{register398}/monitor");
        var figures = await monitor.DataAsync();
        Assert.Equal(100m, figures.GetProperty("commercial_income").AsDecimal());
        Assert.Equal("not_configured", figures.GetProperty("status").GetString());
        using var register = await owner.GetAsync($"{register398}/register");
        Assert.Equal(22m, (await register.DataAsync()).GetProperty("totals").GetProperty("vat").AsDecimal());
        using var csv = await owner.GetAsync($"{register398}/register/csv");
        Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
    }

    /// <summary>Proxies are revoked before their holder is removed; attachments download from the private store.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Meetings_RemoveParticipantsAndDownloadAttachments()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var meetingId = await AddAsync(seed, new AssociationMeeting { Body = "assembly", Title = "Spring" });
        var holder = await AddAsync(seed, new AssociationMeetingParticipant { MeetingId = meetingId, MemberId = seed.Base.Base.AdultId });
        var grantor = await AddAsync(seed, new AssociationMeetingParticipant { MeetingId = meetingId, MemberId = seed.Base.Base.MinorId, ProxyHolderId = holder });

        using var blocked = await owner.DeleteAsync($"{Admin}/meeting-participants/{holder}");
        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        using var revoked = await owner.DeleteAsync($"{Admin}/meeting-participants/{grantor}/proxy");
        Assert.Equal(System.Text.Json.JsonValueKind.Null, (await revoked.DataAsync()).GetProperty("proxy_holder_id").ValueKind);
        using var removed = await owner.DeleteAsync($"{Admin}/meeting-participants/{holder}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);

        var path = $"tenants/{seed.Base.Base.World.Tenant:N}/associations/meetings/{Guid.NewGuid():N}.pdf";
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<IAssociationFileStore>().SaveAsync(path, "%PDF-1.4 m"u8.ToArray(), CancellationToken.None);
        }

        var attachment = await AddAsync(seed, new AssociationMeetingAttachment { MeetingId = meetingId, Path = path, OriginalName = "agenda.pdf", MimeType = "application/pdf", Size = 10 });
        using var download = await owner.GetAsync($"{Admin}/meeting-attachments/{attachment}/download");
        Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
    }

    private async Task<Guid> AddAsync<T>(AssociationsDeskSeed seed, T entity)
        where T : Domain.Primitives.BaseEnterpriseEntity
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var tenant = seed.Base.Base.World.Tenant;
        if (entity is Domain.Primitives.ITenantEntity owned)
        {
            owned.AssignTenant(tenant);
        }

        _ = db.Add(entity);
        _ = await db.SaveChangesAsync();
        return entity.Id;
    }

    private async Task<Invoice> DocumentAsync(AssociationsDeskSeed seed, string number)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var tenant = seed.Base.Base.World.Tenant;

        // The numbers restart in every company of the shared database
        return await db.Set<Invoice>().IgnoreQueryFilters().AsNoTracking().SingleAsync(i => i.TenantId == tenant && i.InvoiceNumber == number);
    }

    private async Task EnableLex398Async(AssociationsDeskSeed seed)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var tenant = seed.Base.Base.World.Tenant;
        var setting = await db.Set<AssociationSetting>().IgnoreQueryFilters().SingleOrDefaultAsync(s => s.TenantId == tenant);
        if (setting is null)
        {
            setting = new AssociationSetting();
            setting.AssignTenant(tenant);
            _ = db.Add(setting);
        }

        setting.Lex398Enabled = true;
        _ = await db.SaveChangesAsync();
    }
}
