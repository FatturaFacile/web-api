// <copyright file="CustomsAssessmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the assessment decisions and their ledger posting.</summary>
/// <param name="factory">The application factory.</param>
public sealed class CustomsAssessmentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Decisions = CustomsTestSupport.Root + "/assessment-decisions";

    private const string Reconciliation = CustomsTestSupport.Root + "/ledger/reconciliation";

    private const string Period = "?date_from=2026-01-01&date_to=2026-12-31";

    /// <summary>An uploaded decision is archived once and can be read, downloaded and checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Upload_ArchivesOnce_AndServesTheFiles()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsArchive");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var xml = CustomsAssessmentXml.Build("26CH000000000001", CustomsAssessmentDocumentTypes.CustomsDuties, duty: 45.5m);

        using var created = await client.PostAsync(new Uri(Decisions + "/upload", UriKind.Relative), Form(xml, "%PDF-1.4"));
        var data = await created.DataAsync(HttpStatusCode.Created);
        var id = CustomsTestSupport.Id(data);
        using var again = await client.PostAsync(new Uri(Decisions + "/upload", UriKind.Relative), Form(xml, pdf: null));
        using var listed = await client.GetAtAsync(Decisions + "?mrn=26CH&direction=import&document_type=" + CustomsAssessmentDocumentTypes.CustomsDuties + "&date_from=2026-03-01&date_to=2026-03-31");
        using var shown = await client.GetAtAsync($"{Decisions}/{id}");
        using var file = await client.GetAtAsync($"{Decisions}/{id}/xml");
        using var signed = await client.GetAtAsync($"{Decisions}/{id}/xml?signed=true");
        using var pdf = await client.GetAtAsync($"{Decisions}/{id}/pdf");
        using var integrity = await client.GetAtAsync($"{Decisions}/{id}/integrity");
        using var control = await client.GetAtAsync(Decisions + "/control-list");
        using var statistics = await client.GetAtAsync(Decisions + "/statistics" + Period);
        using var missing = await client.GetAtAsync($"{Decisions}/{Guid.NewGuid()}");

        Assert.Equal(45.5m, data.GetProperty("duty_amount").GetDecimal());
        Assert.Equal("not_signed", data.GetProperty("signature_status").GetString());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(xml, await file.Content.ReadAsByteArrayAsync());
        Assert.Equal(HttpStatusCode.NotFound, signed.StatusCode);
        Assert.Equal("%PDF-1.4", await pdf.Content.ReadAsStringAsync());
        Assert.True((await integrity.DataAsync()).GetProperty("is_intact").GetBoolean());
        Assert.Contains("no_declaration", (await control.DataAsync()).GetProperty("decisions")[0].GetProperty("flags").EnumerateArray().Select(f => f.GetString()));
        Assert.Equal("2026-03", (await statistics.DataAsync())[0].GetProperty("month").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>A signed message is unwrapped and a readable copy stands in for a missing PDF.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Upload_UnwrapsTheEnvelope_AndRendersACopy()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsEnvelope");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var inner = Encoding.UTF8.GetString(CustomsAssessmentXml.Build("26CH000000000002", CustomsAssessmentDocumentTypes.Export));
        var envelope = Encoding.UTF8.GetBytes("<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\"><s:Body>" + inner + "</s:Body></s:Envelope>");

        using var created = await client.PostAsync(new Uri(Decisions + "/upload", UriKind.Relative), Form(envelope, pdf: null));
        var data = await created.DataAsync(HttpStatusCode.Created);
        var id = CustomsTestSupport.Id(data);
        using var signed = await client.GetAtAsync($"{Decisions}/{id}/xml?signed=true");
        using var pdf = await client.GetAtAsync($"{Decisions}/{id}/pdf");
        using var empty = await client.PostAsync(new Uri(Decisions + "/upload", UriKind.Relative), new MultipartFormDataContent { { new StringContent("x"), "other" } });
        using var unreadable = await client.PostAsync(new Uri(Decisions + "/upload", UriKind.Relative), Form(Encoding.UTF8.GetBytes("<nothing/>"), pdf: null));
        using var wrongPdf = await client.PostAsync(new Uri(Decisions + "/upload", UriKind.Relative), Form(envelope, "not a pdf"));

        Assert.Equal("export", data.GetProperty("direction").GetString());
        Assert.Equal(envelope, await signed.Content.ReadAsByteArrayAsync());
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unreadable.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongPdf.StatusCode);
    }

    /// <summary>Retrieval records a run; the statistics and the run list need their periods.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Retrieve_RecordsARun()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsRetrieve");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var retrieved = await client.PostJsonAsync(Decisions + "/retrieve", new { date_from = "2026-03-01", date_to = "2026-03-02" });
        using var invalid = await client.PostJsonAsync(Decisions + "/retrieve", new { date_from = "2026-03-02", date_to = "2026-03-01" });
        using var runs = await client.GetAtAsync(Decisions + "/retrieval-runs");
        using var statistics = await client.GetAtAsync(Decisions + "/statistics");

        Assert.Equal("completed", (await retrieved.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(1, (await runs.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, statistics.StatusCode);
    }

    /// <summary>Duty and import VAT are posted once, a correction posts the difference, and the ledger reconciles.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Post_WritesTheLedger_AndReconciles()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsPost");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var duty = await UploadAsync(client, CustomsAssessmentXml.Build("26CH000000000003", CustomsAssessmentDocumentTypes.CustomsDuties, duty: 100m));
        using var notSetUp = await client.PostAtAsync($"{Decisions}/{duty}/post");
        await SetUpLedgerAsync(world.Tenant);
        var vat = await UploadAsync(client, CustomsAssessmentXml.Build("26CH000000000003", CustomsAssessmentDocumentTypes.Vat, vat: 81m));
        var correction = await UploadAsync(client, CustomsAssessmentXml.Build("26CH000000000003", CustomsAssessmentDocumentTypes.CustomsDuties, version: 2, duty: 120m));
        var export = await UploadAsync(client, CustomsAssessmentXml.Build("26CH000000000004", CustomsAssessmentDocumentTypes.Export));

        using var posted = await client.PostAtAsync($"{Decisions}/{duty}/post");
        using var twice = await client.PostAtAsync($"{Decisions}/{duty}/post");
        using var postedVat = await client.PostAtAsync($"{Decisions}/{vat}/post");
        using var corrected = await client.PostAtAsync($"{Decisions}/{correction}/post");
        using var refused = await client.PostAtAsync($"{Decisions}/{export}/post");
        using var reconciled = await client.GetAtAsync(Reconciliation + Period);
        using var shown = await client.GetAtAsync($"{Decisions}/{duty}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notSetUp.StatusCode);
        var first = await posted.DataAsync();
        Assert.Equal("posted", first.GetProperty("status").GetString());
        Assert.Equal(first.GetProperty("journal_entry_id").GetGuid(), (await twice.DataAsync()).GetProperty("journal_entry_id").GetGuid());
        Assert.Equal("posted", (await postedVat.DataAsync()).GetProperty("status").GetString());
        Assert.Equal("posted", (await corrected.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        var report = await reconciled.DataAsync();
        Assert.Equal(201m, report.GetProperty("assessed_total").GetDecimal());
        Assert.Equal(201m, report.GetProperty("ledger_total").GetDecimal());
        Assert.Equal("posted", (await shown.DataAsync()).GetProperty("ledger_posting").GetProperty("status").GetString());
    }

    /// <summary>A member who is not finance may neither post nor reconcile.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ledger_IsForFinanceOnly()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsFinance");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await UploadAsync(owner, CustomsAssessmentXml.Build("26CH000000000005", CustomsAssessmentDocumentTypes.CustomsDuties, duty: 10m));
        var (_, email) = await factory.AddMemberAsync(world.Tenant, "CustomsClerk", TenantRoles.Member, "customs.read", "customs.write");
        using var clerk = await factory.CreateBearerClientAsync(email);

        using var posted = await clerk.PostAtAsync($"{Decisions}/{id}/post");
        using var reconciled = await clerk.GetAtAsync(Reconciliation + Period);

        Assert.Equal(HttpStatusCode.Forbidden, posted.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, reconciled.StatusCode);
    }

    private static MultipartFormDataContent Form(byte[] xml, string? pdf)
    {
        var file = new ByteArrayContent(xml);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/xml");
        var form = new MultipartFormDataContent { { file, "xml", "decision.xml" } };
        if (pdf is not null)
        {
            form.Add(new ByteArrayContent(Encoding.ASCII.GetBytes(pdf)), "pdf", "decision.pdf");
        }

        return form;
    }

    private static async Task<Guid> UploadAsync(HttpClient client, byte[] xml)
    {
        using var created = await client.PostAsync(new Uri(Decisions + "/upload", UriKind.Relative), Form(xml, pdf: null));
        return CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));
    }

    private async Task SetUpLedgerAsync(Guid tenant)
    {
        var accounts = await factory.SeedPostingLedgerAsync(tenant);
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            var company = await context.Tenants.SingleAsync(t => t.Id == tenant);
            context.Entry(company).Property(t => t.DefaultCurrency).CurrentValue = "CHF";
            var settings = new CustomsSettings
            {
                DutyExpenseAccountId = accounts[PostingAccountRoles.PurchaseExpense],
                CustomsPayableAccountId = accounts[PostingAccountRoles.Payables],
            };
            settings.AssignTenant(tenant);
            _ = context.Add(settings);
            return await context.SaveChangesAsync();
        });
    }
}
