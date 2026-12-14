// <copyright file="AuditLedgerExportEndpointTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AuditLedgerExportEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AuditLedgerTestSupport.Root;

    [Fact]
    public async Task Export_BuildsASignedPackageThatCanBeReadAndDownloaded()
    {
        var world = await factory.SeedAuditWorldAsync("Export");
        await factory.SeedAuditEntriesAsync(world.Tenant, 3);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root + "/exports", Window());
        var export = (await created.ReadJsonAsync()).GetProperty("data");
        var id = export.GetProperty("id").GetString()!;
        using var shown = await client.GetAtAsync(Root + "/exports/" + id);
        using var download = await client.GetAtAsync(Root + "/exports/" + id + "/download");
        var package = await download.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.Accepted, created.StatusCode);
        Assert.Equal("completed", export.GetProperty("status").GetString());
        Assert.Equal(3, export.GetProperty("entries_count").GetInt32());
        Assert.Equal(1, export.GetProperty("from_sequence").GetInt32());
        Assert.Equal(3, export.GetProperty("to_sequence").GetInt32());
        Assert.Equal("valid", export.GetProperty("verification_outcome").GetString());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, export.GetProperty("error").ValueKind);
        Assert.Equal($"/api/v1/settings/audit-logs/exports/{id}/download", export.GetProperty("download_url").GetString());
        Assert.StartsWith("v1:", export.GetProperty("signature").GetString(), StringComparison.Ordinal);
        Assert.False((await created.ReadJsonAsync()).GetProperty("meta").GetProperty("idempotent_replay").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(id, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("application/zip", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal(export.GetProperty("sha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(package)));
        Assert.Equal(export.GetProperty("sha256").GetString(), download.Headers.GetValues("X-Audit-Package-SHA256").Single());
        Assert.Equal(export.GetProperty("signature").GetString(), download.Headers.GetValues("X-Audit-Package-Signature").Single());
        await using var zip = new ZipArchive(new MemoryStream(package), ZipArchiveMode.Read);
        Assert.Equal(["entries.csv", "entries.json", "manifest.json"], zip.Entries.Select(e => e.FullName));
    }

    [Fact]
    public async Task Export_RecordsTheRequestAndTheDownloadInTheLedger()
    {
        var world = await factory.SeedAuditWorldAsync("ExportAudit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root + "/exports", Window());
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var download = await client.GetAtAsync(Root + "/exports/" + id + "/download");
        using var requested = await client.GetAtAsync(Root + "?action=AUDIT_EXPORT_REQUESTED");
        using var downloaded = await client.GetAtAsync(Root + "?action=AUDIT_EXPORT_DOWNLOADED");

        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        var request = (await requested.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(id, request.GetProperty("resource_id").GetString());
        Assert.Equal("access", request.GetProperty("category").GetString());
        Assert.Equal(id, (await downloaded.ReadJsonAsync()).GetProperty("data")[0].GetProperty("resource_id").GetString());
    }

    [Fact]
    public async Task Export_ReturnsTheFirstExportOfARepeatedIdempotencyKey()
    {
        var world = await factory.SeedAuditWorldAsync("ExportIdempotent");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.PostIdempotentAsync(Root + "/exports", Window(), "audit-key-1");
        using var replay = await client.PostIdempotentAsync(Root + "/exports", Window(), "audit-key-1");

        Assert.Equal(HttpStatusCode.Accepted, first.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, replay.StatusCode);
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString(),
            (await replay.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString());
    }

    [Fact]
    public async Task Export_FlagsAReplayOfTheKeyOfTheBody()
    {
        var world = await factory.SeedAuditWorldAsync("ExportBodyKey");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var from = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        using var first = await client.PostAsJsonAsync(Root + "/exports", new { from, to = from, idempotency_key = "body-key" });
        using var again = await client.PostAsJsonAsync(Root + "/exports", new { from, to = from, idempotency_key = "body-key", actor = "someone" });

        Assert.False((await first.ReadJsonAsync()).GetProperty("meta").GetProperty("idempotent_replay").GetBoolean());
        var replay = await again.ReadJsonAsync();
        Assert.True(replay.GetProperty("meta").GetProperty("idempotent_replay").GetBoolean());
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString(),
            replay.GetProperty("data").GetProperty("id").GetString());
    }

    [Fact]
    public async Task Export_AppliesTheFiltersOfTheBody()
    {
        var world = await factory.SeedAuditWorldAsync("ExportFilters");
        await factory.SeedAuditEntriesAsync(world.Tenant, 2, "Invoice", "inv-1");
        await factory.SeedAuditEntriesAsync(world.Tenant, 1, "Contact", "c-1");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var day = DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        using var contacts = await client.PostAsJsonAsync(Root + "/exports", new { from = day, to = day, resource_type = "Contact", channel = "api" });
        using var otherAddress = await client.PostAsJsonAsync(Root + "/exports", new { from = day, to = day, ip = "203.0.113.4" });

        var export = (await contacts.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Accepted, contacts.StatusCode);
        Assert.Equal("Contact", export.GetProperty("filters").GetProperty("resource_type").GetString());
        Assert.Equal("api", export.GetProperty("filters").GetProperty("channel").GetString());
        Assert.Equal(1, export.GetProperty("entries_count").GetInt32());
        Assert.Equal(0, (await otherAddress.ReadJsonAsync()).GetProperty("data").GetProperty("entries_count").GetInt32());
    }

    [Theory]
    [InlineData("{}")]
    [InlineData(/*lang=json,strict*/ "{\"from\":\"2026-01-01\"}")]
    [InlineData(/*lang=json,strict*/ "{\"from\":\"01/01/2026\",\"to\":\"2026-01-02\"}")]
    [InlineData(/*lang=json,strict*/ "{\"from\":\"2026-02-01\",\"to\":\"2026-01-01\"}")]
    [InlineData(/*lang=json,strict*/ "{\"from\":\"2025-01-01\",\"to\":\"2026-06-01\"}")]
    [InlineData(/*lang=json,strict*/ "{\"from\":\"2026-01-01\",\"to\":\"2026-01-02\",\"channel\":\"fax\"}")]
    [InlineData(/*lang=json,strict*/ "{\"from\":\"2026-01-01\",\"to\":\"2026-01-02\",\"idempotency_key\":\"kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk\"}")]
    public async Task Export_RefusesAnInvalidWindow(string json)
    {
        var world = await factory.SeedAuditWorldAsync("ExportInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        using var response = await client.PostAsync(new Uri(Root + "/exports", UriKind.Relative), content);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Export_IsRestrictedToMembersWhoMayExport()
    {
        var world = await factory.SeedAuditWorldAsync("ExportRoles");
        using var exporter = await factory.CreateBearerClientAsync(world.ExporterEmail);
        using var auditor = await factory.CreateBearerClientAsync(world.AuditorEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var allowed = await exporter.PostAsJsonAsync(Root + "/exports", Window());
        using var denied = await member.PostAsJsonAsync(Root + "/exports", Window());
        using var auditorDenied = await auditor.PostAsJsonAsync(Root + "/exports", Window());
        var id = (await allowed.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var deniedShow = await member.GetAtAsync(Root + "/exports/" + id);
        using var deniedDownload = await member.GetAtAsync(Root + "/exports/" + id + "/download");
        using var ownerShow = await owner.GetAtAsync(Root + "/exports/" + id);

        Assert.Equal(HttpStatusCode.Accepted, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, auditorDenied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedDownload.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ownerShow.StatusCode);
    }

    [Fact]
    public async Task Export_IsNotFoundForUnknownIdsAndOtherCompanies()
    {
        var world = await factory.SeedAuditWorldAsync("ExportForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        using var created = await owner.PostAsJsonAsync(Root + "/exports", Window());
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();

        using var unknown = await owner.GetAtAsync(Root + "/exports/" + Guid.CreateVersion7());
        using var malformed = await owner.GetAtAsync(Root + "/exports/not-a-uuid");
        using var foreignShow = await foreign.GetAtAsync(Root + "/exports/" + id);
        using var foreignDownload = await foreign.GetAtAsync(Root + "/exports/" + id + "/download");
        using var unknownDownload = await owner.GetAtAsync(Root + "/exports/" + Guid.CreateVersion7() + "/download");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("audit_export_not_found", (await unknown.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, malformed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDownload.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownDownload.StatusCode);
        Assert.Equal("audit_export_unavailable", (await unknownDownload.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Theory]
    [InlineData("PUT", "/{entry}")]
    [InlineData("PATCH", "/{entry}")]
    [InlineData("POST", "/{entry}")]
    [InlineData("DELETE", "/{entry}")]
    [InlineData("PUT", "|history")]
    [InlineData("PATCH", "|history")]
    [InlineData("POST", "|history")]
    [InlineData("DELETE", "|history")]
    public async Task TheLedgerIsAppendOnly_EveryMutationIsRefusedWith405(string method, string target)
    {
        var world = await factory.SeedAuditWorldAsync("Immutable");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = string.Equals(target, "|history", StringComparison.Ordinal)
            ? AuditLedgerTestSupport.History + "/Invoice/" + Guid.NewGuid()
            : Root + "/" + Guid.NewGuid();
        using var request = new HttpRequestMessage(new HttpMethod(method), new Uri(path, UriKind.Relative));

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
        Assert.Contains("GET", response.Content.Headers.Allow);
        Assert.Equal("audit_ledger_immutable", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task TheMessagesAreServedInTheLanguageOfTheRequest()
    {
        var world = await factory.SeedAuditWorldAsync("Language");
        using var german = await factory.CreateBearerClientAsync(world.OwnerEmail);
        german.DefaultRequestHeaders.Add("X-Language-Code", "de");

        using var list = await german.GetAtAsync(Root);
        using var refusal = await german.PutAsJsonAsync(Root + "/" + Guid.NewGuid(), new { });

        Assert.Equal("Einträge des Audit-Registers abgerufen.", (await list.ReadJsonAsync()).GetProperty("message").GetString());
        Assert.StartsWith("Einträge des Audit-Registers sind unveränderlich", (await refusal.ReadJsonAsync()).GetProperty("detail").GetString(), StringComparison.Ordinal);
    }

    private static object Window(string? from = null, string? to = null) =>
        new { from = from ?? DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), to = to ?? DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) };
}
