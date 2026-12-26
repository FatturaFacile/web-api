// <copyright file="DataExportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Export history, signed downloads, direct downloads, schedules, import and feed over HTTP, with tenant isolation.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DataExportTests(DataExportFactory factory) : IClassFixture<DataExportFactory>
{
    private const string Root = "/api/v1/exports";

    private const string Feed = "/api/v1/reporting/feed";

    /// <summary>A job runs, is downloaded through its link, expires, and stays invisible to another tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Job_Lifecycle_LinkAndIsolation()
    {
        var world = await factory.SeedCatalogWorldAsync("ExpJob");
        _ = await factory.SeedExportDataAsync(world.Tenant, "MINE");
        var (_, strangerEmail) = await factory.AddMemberAsync(world.Foreign, "ExpStranger", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(strangerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var queued = await DataAsync(await owner.PostJsonAsync($"{Root}/jobs", new { dataset = "invoices" }), HttpStatusCode.Accepted);
        var id = queued.GetProperty("id").GetGuid();
        using var early = await owner.GetAtAsync($"{Root}/jobs/{id}/link");
        _ = await factory.RunDataExportsAsync();
        var shown = await DataAsync(await owner.GetAtAsync($"{Root}/jobs/{id}"));
        var listed = await DataAsync(await owner.GetAtAsync($"{Root}/jobs?status=completed&dataset=invoices"));
        using var badFilter = await owner.GetAtAsync($"{Root}/jobs?status=nope");
        var link = await DataAsync(await owner.GetAtAsync($"{Root}/jobs/{id}/link"));
        var url = new Uri(link.GetProperty("url").GetString()!);
        using var file = await anonymous.GetAsync(url);
        var csv = await file.Content.ReadAsStringAsync();
        using var tampered = await anonymous.GetAsync(new Uri(url.AbsoluteUri + "x"));
        using var otherJob = await anonymous.GetAsync(new Uri(url.AbsoluteUri.Replace(id.ToString("D"), Guid.NewGuid().ToString("D"), StringComparison.Ordinal)));
        using var foreignShow = await stranger.GetAtAsync($"{Root}/jobs/{id}");
        using var foreignLink = await stranger.GetAtAsync($"{Root}/jobs/{id}/link");
        using var foreignRetry = await stranger.PostJsonAsync($"{Root}/jobs/{id}/retry", new { });
        var foreignList = await DataAsync(await stranger.GetAtAsync($"{Root}/jobs"));
        using var notFailed = await owner.PostJsonAsync($"{Root}/jobs/{id}/retry", new { });
        await factory.ChangeExportJobAsync(id, j => j.ExpiresAt = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        using var expiredLink = await owner.GetAtAsync($"{Root}/jobs/{id}/link");
        using var expiredFile = await anonymous.GetAsync(url);
        _ = await factory.RunDataExportsAsync();
        var actions = await factory.InGlobalScopeAsync(ctx => ctx.Set<FatturaFacile.Domain.AuditLedger.AuditLedgerEntry>()
            .IgnoreQueryFilters().Where(e => e.TenantId == world.Tenant).Select(e => e.Action).ToListAsync());

        Assert.Equal("queued", queued.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal("completed", shown.GetProperty("status").GetString());
        Assert.Equal(2, shown.GetProperty("row_count").GetInt32());
        Assert.True(shown.GetProperty("is_downloadable").GetBoolean());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(60, link.GetProperty("expires_in_minutes").GetInt32());
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Contains("MINE-1", csv, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, tampered.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, otherJob.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignLink.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignRetry.StatusCode);
        Assert.Equal(0, foreignList.GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, notFailed.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, expiredLink.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, expiredFile.StatusCode);
        Assert.Contains("DATA_EXPORT_REQUESTED", actions);
        Assert.Contains("DATA_EXPORT_COMPLETED", actions);
        Assert.Contains("DATA_EXPORT_LINK_CREATED", actions);
        Assert.Contains("DATA_EXPORT_DOWNLOADED", actions);
    }

    /// <summary>Roles gate the module; a job of a user who lost the right fails and can be retried.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Permissions_AreCheckedOnRequestAndOnRun()
    {
        var world = await factory.SeedCatalogWorldAsync("ExpRole");
        var (accountantId, accountantEmail) = await factory.AddMemberAsync(world.Tenant, "ExpAccountant", TenantRoles.Accountant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var accountant = await factory.CreateBearerClientAsync(accountantEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var readerList = await reader.GetAtAsync($"{Root}/jobs");
        using var readerStore = await reader.PostJsonAsync($"{Root}/jobs", new { dataset = "contacts" });
        using var deniedList = await denied.GetAtAsync($"{Root}/jobs");
        using var signedOut = await anonymous.GetAtAsync($"{Root}/jobs");
        using var invalid = await owner.PostJsonAsync($"{Root}/jobs", new { dataset = "users" });
        using var archiveWithoutPeriod = await owner.PostJsonAsync($"{Root}/jobs", new { dataset = "accountant_archive" });
        using var archiveTooLong = await owner.PostJsonAsync($"{Root}/jobs", new { dataset = "accountant_archive", from = "2025-01-01", to = "2026-01-01" });
        var queued = await DataAsync(await accountant.PostJsonAsync($"{Root}/jobs", new { dataset = "contacts" }), HttpStatusCode.Accepted);
        var id = queued.GetProperty("id").GetGuid();
        _ = await factory.InGlobalScopeAsync(ctx => ctx.Set<TenantMembership>().IgnoreQueryFilters()
            .Where(m => m.UserId == accountantId).ExecuteDeleteAsync());
        _ = await factory.RunDataExportsAsync();
        var failed = await DataAsync(await owner.GetAtAsync($"{Root}/jobs/{id}"));
        var retried = await DataAsync(await owner.PostJsonAsync($"{Root}/jobs/{id}/retry", new { }), HttpStatusCode.Accepted);
        _ = await factory.RunDataExportsAsync();
        var done = await DataAsync(await owner.GetAtAsync($"{Root}/jobs/{id}"));

        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, signedOut.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, archiveWithoutPeriod.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, archiveTooLong.StatusCode);
        Assert.Equal("failed", failed.GetProperty("status").GetString());
        Assert.Equal("queued", retried.GetProperty("status").GetString());
        Assert.Equal("completed", done.GetProperty("status").GetString());
    }

    /// <summary>CSV and archive downloads hold only the records of the tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DirectDownloads_HoldOnlyOwnData()
    {
        var world = await factory.SeedCatalogWorldAsync("ExpCsv");
        _ = await factory.SeedExportDataAsync(world.Tenant, "MINE");
        _ = await factory.SeedExportDataAsync(world.Foreign, "THEIRS");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var all = new StringBuilder();
        foreach (var dataset in new[] { "invoices", "purchases", "payments", "contacts" })
        {
            using var response = await owner.GetAtAsync($"{Root}/csv/{dataset}?from=2026-01-01&to=2026-12-31");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            _ = all.Append(await response.Content.ReadAsStringAsync());
        }

        using var empty = await owner.GetAtAsync($"{Root}/csv/invoices?from=2027-01-01");
        using var unknown = await owner.GetAtAsync($"{Root}/csv/users");
        using var badDate = await owner.GetAtAsync($"{Root}/csv/invoices?from=yesterday");
        using var archive = await owner.GetAtAsync($"{Root}/accountant-archive?from=2026-01-01&to=2026-12-31");
        using var tooLong = await owner.GetAtAsync($"{Root}/accountant-archive?from=2025-01-01&to=2026-01-01");
        using var reversed = await owner.GetAtAsync($"{Root}/accountant-archive?from=2026-02-01&to=2026-01-01");
        await using var zip = new ZipArchive(await archive.Content.ReadAsStreamAsync(), ZipArchiveMode.Read);
        using var reader = new StreamReader(await zip.GetEntry("index.csv")!.OpenAsync());
        var index = await reader.ReadToEndAsync();

        Assert.Contains("MINE-1", all.ToString(), StringComparison.Ordinal);
        Assert.Contains("MINE-P1", all.ToString(), StringComparison.Ordinal);
        Assert.Contains("\"'=MINE SA\"", all.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("THEIRS", all.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("MINE-1", await empty.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, archive.StatusCode);
        Assert.Equal(["index.csv", "issued/MINE.xml", "received/MINE_in.xml"], zip.Entries.Select(e => e.FullName).Order(StringComparer.Ordinal));
        Assert.Contains("xml_missing", index, StringComparison.Ordinal);
        Assert.DoesNotContain("THEIRS", index, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
    }

    /// <summary>Schedules are created, run when due, changed and deleted, and stay private to the tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Schedules_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("ExpSch");
        var (_, strangerEmail) = await factory.AddMemberAsync(world.Foreign, "ExpSchStranger", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(strangerEmail);
        var body = new { dataset = "payments", frequency = "weekly", period = "year_to_date" };

        var created = await DataAsync(await owner.PostJsonAsync($"{Root}/schedules", body), HttpStatusCode.Created);
        var id = created.GetProperty("id").GetGuid();
        using var invalid = await owner.PostJsonAsync($"{Root}/schedules", new { dataset = "accountant_archive", frequency = "daily", period = "all" });
        using var foreignPut = await stranger.PutJsonAsync($"{Root}/schedules/{id}", body);
        using var foreignDelete = await stranger.DeleteAtAsync($"{Root}/schedules/{id}");
        _ = await factory.InGlobalScopeAsync(ctx => ctx.Set<DataExportSchedule>().IgnoreQueryFilters().Where(s => s.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.NextRunOn, new DateOnly(2020, 1, 1))));
        _ = await factory.RunDataExportsAsync();
        var jobs = await DataAsync(await owner.GetAtAsync($"{Root}/jobs"));
        var listed = await DataAsync(await owner.GetAtAsync($"{Root}/schedules"));
        var updated = await DataAsync(await owner.PutJsonAsync($"{Root}/schedules/{id}", new { dataset = "contacts", frequency = "monthly", period = "all", is_active = false }));
        using var deleted = await owner.DeleteAtAsync($"{Root}/schedules/{id}");
        var remaining = await DataAsync(await owner.GetAtAsync($"{Root}/schedules"));

        Assert.True(created.GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignPut.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(1, jobs.GetArrayLength());
        Assert.Equal("completed", jobs[0].GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, listed[0].GetProperty("last_run_at").ValueKind);
        Assert.False(updated.GetProperty("is_active").GetBoolean());
        Assert.Equal("contacts", updated.GetProperty("dataset").GetString());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(0, remaining.GetArrayLength());
    }

    /// <summary>A contact file is previewed, checked and imported; bad and duplicate rows are reported.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_PreviewDryRunAndImport()
    {
        var world = await factory.SeedCatalogWorldAsync("ExpImp");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        const string File = "company_name;email;country\nAlpha SA;a@imp.example;CH\nAlpha copy;A@imp.example;CH\nBroken;nobody;CH\n";
        var mapping = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["mapping[company_name]"] = "company_name",
            ["mapping[email]"] = "email",
            ["mapping[country]"] = "country",
        };

        var preview = await DataAsync(await UploadAsync(owner, "imports/preview", File, []));
        var dry = await DataAsync(await UploadAsync(owner, "imports", File, new(mapping, StringComparer.Ordinal) { ["dry_run"] = "1" }));
        var done = await DataAsync(await UploadAsync(owner, "imports", File, mapping));
        var again = await DataAsync(await UploadAsync(owner, "imports", File, mapping));
        using var noMapping = await UploadAsync(owner, "imports", File, []);
        using var mappedPreview = await UploadAsync(owner, "imports/preview", File, mapping);
        using var forbidden = await UploadAsync(reader, "imports", File, mapping);
        using var stored = await owner.GetAtAsync($"{Root}/csv/contacts");

        Assert.Equal(3, preview.GetProperty("row_count").GetInt32());
        Assert.Equal("email", preview.GetProperty("suggested_mapping").GetProperty("email").GetString());
        Assert.Equal(1, dry.GetProperty("created").GetInt32());
        Assert.Equal(1, done.GetProperty("created").GetInt32());
        Assert.Equal(1, done.GetProperty("skipped").GetInt32());
        Assert.Equal(1, done.GetProperty("failed").GetInt32());
        Assert.Equal(0, again.GetProperty("created").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noMapping.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mappedPreview.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Contains("Alpha SA", await stored.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    /// <summary>The feed needs a key with the scope and shows only the tenant of the key.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Feed_UsesApiKeyOfOneTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("ExpFeed");
        _ = await factory.SeedExportDataAsync(world.Tenant, "MINE");
        _ = await factory.SeedExportDataAsync(world.Foreign, "THEIRS");
        factory.Keys.Add("ffk_good", world.Tenant, "reporting.read");
        factory.Keys.Add("ffk_scopeless", world.Tenant);
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var none = await client.GetAtAsync($"{Feed}/invoices");
        using var scopeless = await SendAsync(client, $"{Feed}/invoices", "ffk_scopeless");
        using var first = await SendAsync(client, $"{Feed}/invoices?$top=1", "ffk_good");
        client.DefaultRequestHeaders.Add("X-Api-Key", "ffk_good");
        using var second = await client.GetAtAsync($"{Feed}/invoices?$top=1&$skip=1");
        var page = await first.ReadJsonAsync();
        var last = await second.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, none.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, scopeless.StatusCode);
        Assert.Equal(2, page.GetProperty("@odata.count").GetInt32());
        Assert.StartsWith("MINE", page.GetProperty("value")[0].GetProperty("invoice_number").GetString(), StringComparison.Ordinal);
        Assert.Contains("$skip=1", page.GetProperty("@odata.nextLink").GetString(), StringComparison.Ordinal);
        Assert.False(last.TryGetProperty("@odata.nextLink", out _));
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, string path, string token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(path, UriKind.Relative));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await client.SendAsync(request);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var json = await response.ReadJsonAsync();
        Assert.True(expected == response.StatusCode, json.ToString());
        return json.GetProperty("data").Clone();
    }

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, string path, string file, Dictionary<string, string> fields)
    {
        using var form = new MultipartFormDataContent();
        using var dataset = new StringContent("contacts");
        using var content = new ByteArrayContent(Encoding.UTF8.GetBytes(file));
        form.Add(dataset, "dataset");
        form.Add(content, "file", "contacts.csv");
        foreach (var (key, value) in fields)
        {
            form.Add(new StringContent(value), key);
        }

        return await client.PostAsync(new Uri($"{Root}/{path}", UriKind.Relative), form);
    }
}
