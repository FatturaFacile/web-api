// <copyright file="AssociationsFeesAndFormsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of enrolment forms, event cancellations, fees, payment reversal and the 5x1000 (T2-13).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsFeesAndFormsTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Admin = "/api/v1/associations";

    private const string Public = "/api/v1/association-public/enrolment";

    /// <summary>Every route needs a user and the records capability, and stays inside the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccessAndTenant()
    {
        var seed = await factory.SeedDeskAsync();
        var other = await factory.SeedDeskAsync();
        var foreignForm = await FormIdAsync(other.Base.Base.FormToken);
        using var anonymous = factory.CreateHttpsClient();
        foreach (var path in new[] { "enrolment-forms", "fee-assignments", "five-per-mille", $"enrolment-forms/{foreignForm}" })
        {
            using var response = await anonymous.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        using var reader = await factory.CreateBearerClientAsync(seed.Base.Base.World.ReaderEmail);
        foreach (var path in new[] { "enrolment-forms", "fee-assignments", "five-per-mille" })
        {
            using var response = await reader.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        using var write = await reader.PostAsJsonAsync($"{Admin}/five-per-mille", new { });
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);

        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        using var show = await owner.GetAsync($"{Admin}/enrolment-forms/{foreignForm}");
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        using var remove = await owner.DeleteAsync($"{Admin}/enrolment-forms/{foreignForm}");
        Assert.Equal(HttpStatusCode.NotFound, remove.StatusCode);
        using var document = await owner.DeleteAsync($"{Admin}/enrolment-form-documents/{other.Base.Base.RequiredDocumentId}");
        Assert.Equal(HttpStatusCode.NotFound, document.StatusCode);
        using var upload = await owner.GetAsync($"{Admin}/enrolment-uploads/{Guid.NewGuid()}/download");
        Assert.Equal(HttpStatusCode.NotFound, upload.StatusCode);
        using var cancel = await owner.PostAsync($"{Admin}/event-registrations/{Guid.NewGuid()}/cancel", content: null);
        Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
        using var fee = await owner.PostAsync($"{Admin}/fee-assignments/{Guid.NewGuid()}/cancel", content: null);
        Assert.Equal(HttpStatusCode.NotFound, fee.StatusCode);
        using var payment = await owner.PostAsJsonAsync($"{Admin}/fee-payments/{Guid.NewGuid()}/reverse", new { reason = "x" });
        Assert.Equal(HttpStatusCode.NotFound, payment.StatusCode);
        using var foreignFee = await owner.PostAsJsonAsync($"{Admin}/fee-assignments", new { member_id = other.Base.Base.AdultId, fee_plan_id = seed.Base.FeePlanId });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignFee.StatusCode);
    }

    /// <summary>A form is created, partially updated, gets documents and is deleted with its link.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EnrolmentForms_RunTheirCycle()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        using var existing = await owner.GetAsync($"{Admin}/enrolment-forms/{await FormIdAsync(seed.Base.Base.FormToken)}");
        var seeded = await existing.DataAsync();
        Assert.Equal(2, seeded.GetProperty("documents").GetArrayLength());
        var yearId = seeded.GetProperty("year_id").GetGuid();
        var typeId = seeded.GetProperty("membership_type_id").GetGuid();

        using var empty = await owner.PostAsJsonAsync($"{Admin}/enrolment-forms", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        using var unknown = await owner.PostAsJsonAsync($"{Admin}/enrolment-forms", new { title = "Autumn", year_id = Guid.NewGuid(), membership_type_id = typeId });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        using var badField = await owner.PostAsJsonAsync($"{Admin}/enrolment-forms", new { title = "Autumn", year_id = yearId, membership_type_id = typeId, fields = new[] { new { code = "Bad Code", label = "x" } } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badField.StatusCode);

        using var created = await owner.PostAsJsonAsync($"{Admin}/enrolment-forms", new { title = "Autumn", description = "Join", year_id = yearId, membership_type_id = typeId, fields = new[] { new { code = "size", label = "Size", type = "text" } } });
        var form = await created.DataAsync(HttpStatusCode.Created);
        var token = form.GetProperty("public_token").GetString()!;
        Assert.Equal(48, token.Length);
        var entry = $"{Admin}/enrolment-forms/{form.GetProperty("id").GetString()}";

        using var updated = await owner.PutAsJsonAsync(entry, new { title = "Winter", year_id = yearId, membership_type_id = typeId, approval_mode = "board" });
        var changed = await updated.DataAsync();
        Assert.Equal("Join", changed.GetProperty("description").GetString());
        Assert.Equal("board", changed.GetProperty("approval_mode").GetString());
        Assert.Equal(1, changed.GetProperty("fields").GetArrayLength());

        using var missingFile = await AddDocumentAsync(owner, entry, "download_only", file: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingFile.StatusCode);
        using var badFile = await AddDocumentAsync(owner, entry, "optional", "virus.exe");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFile.StatusCode);
        using var added = await AddDocumentAsync(owner, entry, "download_only", "rules.pdf");
        var document = await added.DataAsync(HttpStatusCode.Created);
        Assert.Equal("rules.pdf", document.GetProperty("original_name").GetString());

        using var anonymous = factory.CreateHttpsClient();
        using var download = await anonymous.GetAsync($"{Public}/{token}/documents/{document.GetProperty("id").GetString()}");
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        using var removed = await owner.DeleteAsync($"{Admin}/enrolment-form-documents/{document.GetProperty("id").GetString()}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        using var list = await owner.GetAsync($"{Admin}/enrolment-forms");
        Assert.Equal(4, (await list.DataAsync()).GetArrayLength());

        using var deleted = await owner.DeleteAsync(entry);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        using var gone = await anonymous.GetAsync($"{Public}/{token}");
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>An uploaded document of an application is downloaded by the staff.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EnrolmentUploads_AreDownloaded()
    {
        var seed = await factory.SeedDeskAsync();
        var uploadId = await UploadAsync(seed);
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);

        using var download = await owner.GetAsync($"{Admin}/enrolment-uploads/{uploadId}/download");

        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
    }

    /// <summary>Cancelling a confirmed registration promotes the waiting list and charges the ticket.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EventRegistrationCancel_PromotesTheWaitingList()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var path = $"{Admin}/courses/{seed.Base.EventId}/registrations";
        using var before = await owner.GetAsync(path);
        var confirmed = (await before.DataAsync()).EnumerateArray().Single(r => string.Equals(r.GetProperty("status").GetString(), "confirmed", StringComparison.Ordinal));

        using var cancelled = await owner.PostAsync($"{Admin}/event-registrations/{confirmed.GetProperty("id").GetString()}/cancel", content: null);
        Assert.Equal("cancelled", (await cancelled.DataAsync()).GetProperty("status").GetString());

        using var after = await owner.GetAsync(path);
        var promoted = (await after.DataAsync()).EnumerateArray().Single(r => string.Equals(r.GetProperty("status").GetString(), "confirmed", StringComparison.Ordinal));
        Assert.Equal(seed.Base.Base.MinorId, promoted.GetProperty("member_id").GetGuid());
        Assert.NotEqual(Guid.Empty, promoted.GetProperty("fee_assignment_id").GetGuid());
    }

    /// <summary>A fee is assigned with its schedule, listed and cancelled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task FeeAssignments_RunTheirCycle()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var member = seed.Base.Base.AdultId;

        using var empty = await owner.PostAsJsonAsync($"{Admin}/fee-assignments", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        using var backwards = await owner.PostAsJsonAsync($"{Admin}/fee-assignments", new { member_id = member, fee_plan_id = seed.Base.FeePlanId, ends_on = "2000-01-01" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        using var strange = await owner.PostAsJsonAsync($"{Admin}/fee-assignments", new { member_id = member, fee_plan_id = seed.Base.FeePlanId, course_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, strange.StatusCode);

        using var created = await owner.PostAsJsonAsync($"{Admin}/fee-assignments", new { member_id = member, fee_plan_id = seed.Base.FeePlanId, course_id = seed.Base.CourseId });
        var assignment = await created.DataAsync(HttpStatusCode.Created);
        Assert.Equal(50m, assignment.GetProperty("net_amount").AsDecimal());
        Assert.Equal(1, assignment.GetProperty("instalments").GetArrayLength());

        using var list = await owner.GetAsync($"{Admin}/fee-assignments?course_id={seed.Base.CourseId}&member_id={member}");
        var rows = await list.DataAsync();
        Assert.Equal("Giulia Bianchi", rows[0].GetProperty("member").GetProperty("name").GetString());

        using var cancelled = await owner.PostAsync($"{Admin}/fee-assignments/{assignment.GetProperty("id").GetString()}/cancel", content: null);
        var closed = await cancelled.DataAsync();
        Assert.Equal("cancelled", closed.GetProperty("status").GetString());
        Assert.Equal("cancelled", closed.GetProperty("instalments")[0].GetProperty("status").GetString());
    }

    /// <summary>A reversed payment cancels the receipt, reopens the instalment and cannot be reversed again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task FeePayments_AreReversedOnce()
    {
        var seed = await factory.SeedDeskAsync();
        var paymentId = await PaymentAsync(seed);
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var path = $"{Admin}/fee-payments/{paymentId}/reverse";

        using var noReason = await owner.PostAsJsonAsync(path, new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        using var future = await owner.PostAsJsonAsync(path, new { reason = "x", reversed_on = DateTime.UtcNow.AddDays(2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        using var reversed = await owner.PostAsJsonAsync(path, new { reason = "Bounced" });
        var payment = await reversed.DataAsync();
        Assert.Equal("Bounced", payment.GetProperty("reversal_reason").GetString());
        Assert.Equal("Bounced", payment.GetProperty("receipt").GetProperty("cancellation_reason").GetString());
        using var again = await owner.PostAsJsonAsync(path, new { reason = "Again" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);

        using var list = await owner.GetAsync($"{Admin}/fee-assignments?member_id={seed.Base.Base.AdultId}");
        var instalment = (await list.DataAsync())[0].GetProperty("instalments")[0];
        Assert.Equal("open", instalment.GetProperty("status").GetString());
        Assert.Equal(0m, instalment.GetProperty("paid_amount").AsDecimal());
    }

    /// <summary>The 5x1000 is recorded, posted when a revenue account is set, and listed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task FivePerMille_IsRecorded()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var body = new { reference_year = "2025", received_on = "2026-03-01", amount = "1200.50" };

        using var invalid = await owner.PostAsJsonAsync($"{Admin}/five-per-mille", new { amount = 0 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var unposted = await owner.PostAsJsonAsync($"{Admin}/five-per-mille", body);
        Assert.Equal(JsonValueKind.Null, (await unposted.DataAsync(HttpStatusCode.Created)).GetProperty("journal_entry_id").ValueKind);

        await SetFivePerMilleAccountAsync(seed);
        using var posted = await owner.PostAsJsonAsync($"{Admin}/five-per-mille", body);
        Assert.NotEqual(Guid.Empty, (await posted.DataAsync(HttpStatusCode.Created)).GetProperty("journal_entry_id").GetGuid());
        using var list = await owner.GetAsync($"{Admin}/five-per-mille");
        Assert.Equal(2, (await list.DataAsync()).GetArrayLength());
    }

    private static async Task<HttpResponseMessage> AddDocumentAsync(HttpClient client, string entry, string mode, string? file)
    {
        using var content = new MultipartFormDataContent
        {
            { new StringContent("Rules"), "title" },
            { new StringContent(mode), "mode" },
            { new StringContent("2"), "sort_order" },
        };
        if (file is not null)
        {
            content.Add(new ByteArrayContent("%PDF-1.4 rules"u8.ToArray()), "file", file);
        }

        return await client.PostAsync($"{entry}/documents", content);
    }

    private async Task<Guid> FormIdAsync(string token)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return (await db.Set<AssociationEnrolmentForm>().IgnoreQueryFilters().SingleAsync(f => f.PublicToken == token)).Id;
    }

    private async Task<Guid> UploadAsync(AssociationsDeskSeed seed)
    {
        var path = $"tenants/{seed.Base.Base.World.Tenant:N}/associations/enrolment/{Guid.NewGuid():N}.pdf";
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await scope.ServiceProvider.GetRequiredService<IAssociationFileStore>().SaveAsync(path, "%PDF-1.4 x"u8.ToArray(), CancellationToken.None);
        var upload = new AssociationEnrolmentUpload { ApplicationId = seed.ApplicationId, FormDocumentId = seed.Base.Base.RequiredDocumentId, Path = path, OriginalName = "id.pdf", MimeType = "application/pdf", Size = 10 };
        upload.AssignTenant(seed.Base.Base.World.Tenant);
        _ = db.Add(upload);
        _ = await db.SaveChangesAsync();
        return upload.Id;
    }

    private async Task<Guid> PaymentAsync(AssociationsDeskSeed seed)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var tenant = seed.Base.Base.World.Tenant;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var instalment = await db.Set<AssociationFeeInstalment>().IgnoreQueryFilters().SingleAsync(i => i.Id == seed.Base.Base.InstalmentId);
        instalment.PaidAmount = instalment.Amount;
        instalment.Status = AssociationFeeInstalment.PaidStatus;
        var receipt = new AssociationReceipt { Number = "REC-1", FiscalYear = today.Year, SequentialNumber = 1, MemberId = seed.Base.Base.AdultId, IssuedOn = today, Amount = instalment.Amount, Description = "Fee" };
        receipt.AssignTenant(tenant);
        _ = db.Add(receipt);
        var payment = new AssociationFeePayment { FeeInstalmentId = instalment.Id, MemberId = seed.Base.Base.AdultId, Amount = instalment.Amount, PaidOn = today, Method = "cash", ReceiptId = receipt.Id };
        payment.AssignTenant(tenant);
        _ = db.Add(payment);
        _ = await db.SaveChangesAsync();
        return payment.Id;
    }

    private async Task SetFivePerMilleAccountAsync(AssociationsDeskSeed seed)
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

        setting.FivePerMilleRevenueAccountId = seed.AccountId;
        _ = await db.SaveChangesAsync();
    }
}
