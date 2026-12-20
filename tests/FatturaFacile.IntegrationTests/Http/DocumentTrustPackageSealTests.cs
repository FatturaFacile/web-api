// <copyright file="DocumentTrustPackageSealTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Closing, checking and exporting the preservation packages over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DocumentTrustPackageSealTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DocumentTrustTestSupport.Root + "/preservation-packages";

    /// <summary>Closing writes the manifest, seals it with its hash and starts the retention; a closed package no longer changes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Close_SealsThePackage()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustClose");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var (package, documents) = await FilledPackageAsync(owner, "trust-close", period: ("2020-01-01", "2020-12-31"));
        var empty = await factory.SeedPackageAsync(world.Tenant, "Empty", retentionUntil: null, PreservationPackageStatuses.Open);
        var foreign = await factory.SeedPackageAsync(world.Foreign, "Foreign", retentionUntil: null, PreservationPackageStatuses.Open);

        using var noItems = await owner.PostAsync(new Uri($"{Route}/{empty}/close", UriKind.Relative), content: null);
        using var readOnly = await reader.PostAsync(new Uri($"{Route}/{package}/close", UriKind.Relative), content: null);
        using var other = await owner.PostAsync(new Uri($"{Route}/{foreign}/close", UriKind.Relative), content: null);
        using var closed = await owner.PostAsync(new Uri($"{Route}/{package}/close", UriKind.Relative), content: null);
        using var again = await owner.PostAsync(new Uri($"{Route}/{package}/close", UriKind.Relative), content: null);
        using var add = await owner.PostAsJsonAsync($"{Route}/{package}/items", new { source_id = documents[0] });
        using var remove = await owner.DeleteAtAsync($"{Route}/{package}/items/{(await factory.StoredItemsAsync(package))[0].Id}");
        using var delete = await owner.DeleteAtAsync($"{Route}/{package}");
        var body = (await closed.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.StoredPackageAsync(package);
        var items = await factory.StoredItemsAsync(package);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noItems.StatusCode);
        Assert.Equal("preservation_package_empty", (await noItems.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal("closed", body.GetProperty("status").GetString());
        Assert.Equal(2, body.GetProperty("items_count").GetInt32());
        Assert.Equal(items.Sum(i => i.SizeBytes), body.GetProperty("total_bytes").GetInt64());
        Assert.Equal(10, body.GetProperty("retention_years").GetInt32());
        Assert.Equal("default", body.GetProperty("retention_source").GetString());
        Assert.Equal("2030-12-31", body.GetProperty("retention_until").GetString());
        Assert.Equal(JsonValueKind.String, body.GetProperty("closed_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("timestamp_provider").ValueKind);
        Assert.False(body.GetProperty("timestamp_qualified").GetBoolean());
        Assert.Equal(64, body.GetProperty("package_hash").GetString()!.Length);
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(stored.ManifestJson!))), stored.PackageHash);
        Assert.NotNull(stored.ClosedBy);
        Assert.Contains("\"sha256\":\"" + items[0].Sha256 + "\"", stored.ManifestJson, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, add.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, remove.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
    }

    /// <summary>Without a period the retention counts from the day the package is closed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Close_CountsTheRetentionFromTodayWithoutAPeriod()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustCloseToday");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (package, _) = await FilledPackageAsync(owner, "trust-close-today", period: null);

        using var closed = await owner.PostAsync(new Uri($"{Route}/{package}/close", UriKind.Relative), content: null);
        var until = (await closed.ReadJsonAsync()).GetProperty("data").GetProperty("retention_until").GetString();

        Assert.Equal(DocumentTrustTestSupport.Today.AddYears(10).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), until);
    }

    /// <summary>A check passes while the sealed files are intact, and is kept as the latest check of the package.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Verify_PassesAnIntactPackage()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustVerify");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var (package, _) = await FilledPackageAsync(owner, "trust-verify", period: null);
        var open = await factory.SeedPackageAsync(world.Tenant, "Open", retentionUntil: null, PreservationPackageStatuses.Open);
        var disposed = await factory.SeedPackageAsync(world.Tenant, "Disposed", DocumentTrustTestSupport.Today, PreservationPackageStatuses.Disposed);
        var foreign = await factory.SeedPackageAsync(world.Foreign, "Foreign", DocumentTrustTestSupport.Today);
        using var closed = await owner.PostAsync(new Uri($"{Route}/{package}/close", UriKind.Relative), content: null);

        using var verified = await owner.PostAsync(new Uri($"{Route}/{package}/verify", UriKind.Relative), content: null);
        using var notClosed = await owner.PostAsync(new Uri($"{Route}/{open}/verify", UriKind.Relative), content: null);
        using var isDisposed = await owner.PostAsync(new Uri($"{Route}/{disposed}/verify", UriKind.Relative), content: null);
        using var other = await owner.PostAsync(new Uri($"{Route}/{foreign}/verify", UriKind.Relative), content: null);
        using var readOnly = await reader.PostAsync(new Uri($"{Route}/{package}/verify", UriKind.Relative), content: null);
        using var denied = await member.PostAsync(new Uri($"{Route}/{package}/verify", UriKind.Relative), content: null);
        var result = (await verified.ReadJsonAsync()).GetProperty("data");
        var latest = (await (await reader.GetAtAsync($"{Route}/{package}")).ReadJsonAsync()).GetProperty("data").GetProperty("last_verification");
        var stored = await factory.StoredVerificationsAsync(package);
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, verified.StatusCode);
        Assert.Equal("passed", result.GetProperty("result").GetString());
        Assert.Equal("manual", result.GetProperty("trigger").GetString());
        Assert.True(result.GetProperty("manifest_ok").GetBoolean());
        Assert.Equal(2, result.GetProperty("checked_items").GetInt32());
        Assert.Equal(0, result.GetProperty("failed_items").GetInt32());
        Assert.Empty(result.GetProperty("failures").EnumerateArray());
        Assert.Equal(package, result.GetProperty("package_id").GetGuid());
        Assert.Equal(JsonValueKind.String, result.GetProperty("verified_at").ValueKind);
        Assert.Equal(result.GetProperty("id").GetGuid(), latest.GetProperty("id").GetGuid());
        Assert.Single(stored);
        Assert.Equal(HttpStatusCode.Conflict, notClosed.StatusCode);
        Assert.Equal("preservation_package_not_closed", (await notClosed.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, isDisposed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Contains(logs, l => string.Equals(l.Action, "verify", StringComparison.Ordinal) && l.PackageId == package);
    }

    /// <summary>A changed hash, a missing file and a changed manifest are each reported, and the failed check is a 200.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Verify_ReportsWhatChanged()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustVerifyFails");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (package, _) = await FilledPackageAsync(owner, "trust-verify-fails", period: null);
        using var closed = await owner.PostAsync(new Uri($"{Route}/{package}/close", UriKind.Relative), content: null);
        var items = await factory.StoredItemsAsync(package);

        await factory.ChangeItemAsync(items[0].Id, i => i.StoragePath = "missing/" + Guid.NewGuid().ToString("N"));
        using var missing = await owner.PostAsync(new Uri($"{Route}/{package}/verify", UriKind.Relative), content: null);
        var missingBody = (await missing.ReadJsonAsync()).GetProperty("data");

        await factory.ChangeItemAsync(items[1].Id, i => i.Sha256 = new string('0', 64));
        using var changed = await owner.PostAsync(new Uri($"{Route}/{package}/verify", UriKind.Relative), content: null);
        var changedBody = (await changed.ReadJsonAsync()).GetProperty("data");
        var failures = changedBody.GetProperty("failures").EnumerateArray().Select(f => f.GetProperty("reason").GetString()).ToList();

        Assert.Equal(HttpStatusCode.OK, missing.StatusCode);
        Assert.Equal("failed", missingBody.GetProperty("result").GetString());
        Assert.True(missingBody.GetProperty("manifest_ok").GetBoolean());
        Assert.Equal(1, missingBody.GetProperty("failed_items").GetInt32());
        var failure = Assert.Single(missingBody.GetProperty("failures").EnumerateArray());
        Assert.Equal("missing", failure.GetProperty("reason").GetString());
        Assert.Equal(1, failure.GetProperty("sequence").GetInt32());
        Assert.Equal(items[0].FileName, failure.GetProperty("file_name").GetString());
        Assert.Equal("failed", changedBody.GetProperty("result").GetString());
        Assert.False(changedBody.GetProperty("manifest_ok").GetBoolean());
        Assert.Equal(2, changedBody.GetProperty("failed_items").GetInt32());
        Assert.Contains("manifest_mismatch", failures);
        Assert.Contains("hash_mismatch", failures);
        Assert.Contains("missing", failures);

        await factory.ChangePackageAsync(package, p => p.ManifestJson = "{}");
        using var manifest = await owner.PostAsync(new Uri($"{Route}/{package}/verify", UriKind.Relative), content: null);
        Assert.False((await manifest.ReadJsonAsync()).GetProperty("data").GetProperty("manifest_ok").GetBoolean());
        Assert.Equal(3, (await factory.StoredVerificationsAsync(package)).Count);
    }

    /// <summary>The export is a ZIP archive of the manifest, its hash and the files, and is written in the access log.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_DownloadsTheArchive()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustExport");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var (package, _) = await FilledPackageAsync(owner, "trust-export", period: null);
        var open = await factory.SeedPackageAsync(world.Tenant, "Open", retentionUntil: null, PreservationPackageStatuses.Open);
        var foreign = await factory.SeedPackageAsync(world.Foreign, "Foreign", DocumentTrustTestSupport.Today);
        using var closed = await owner.PostAsync(new Uri($"{Route}/{package}/close", UriKind.Relative), content: null);

        using var response = await reader.GetAtAsync($"{Route}/{package}/export");
        using var notClosed = await reader.GetAtAsync($"{Route}/{open}/export");
        using var other = await reader.GetAtAsync($"{Route}/{foreign}/export");
        using var denied = await member.GetAtAsync($"{Route}/{package}/export");
        var bytes = await response.Content.ReadAsByteArrayAsync();
        await using var zip = new ZipArchive(new MemoryStream(bytes), ZipArchiveMode.Read);
        var stored = await factory.StoredPackageAsync(package);
        var verifications = await factory.StoredVerificationsAsync(package);
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/zip", response.Content.Headers.ContentType?.MediaType);
        Assert.NotNull(response.Content.Headers.ContentDisposition);
        Assert.Equal(4, zip.Entries.Count);
        Assert.Equal(stored.ManifestJson, await ReadEntryAsync(zip, "manifest.json"));
        Assert.Equal(stored.PackageHash, await ReadEntryAsync(zip, "package.sha256"));
        var files = zip.Entries.Where(e => e.FullName.StartsWith("files/", StringComparison.Ordinal)).Select(e => e.FullName).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(2, files.Count);
        Assert.StartsWith("files/0001-", files[0], StringComparison.Ordinal);
        Assert.StartsWith("files/0002-", files[1], StringComparison.Ordinal);
        Assert.Equal(DmsDocumentTestSupport.Pdf("trust-export-0").Length, zip.GetEntry(files[0])!.Length);
        Assert.Equal(HttpStatusCode.Conflict, notClosed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        var export = Assert.Single(verifications);
        Assert.Equal("export", export.Trigger);
        Assert.Equal("passed", export.Result);
        Assert.Contains(logs, l => string.Equals(l.Action, "export", StringComparison.Ordinal) && l.PackageId == package);
    }

    /// <summary>A package that is no longer intact is not exported.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_RefusesAPackageThatIsNotIntact()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustExportBroken");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (package, _) = await FilledPackageAsync(owner, "trust-export-broken", period: null);
        using var closed = await owner.PostAsync(new Uri($"{Route}/{package}/close", UriKind.Relative), content: null);
        var items = await factory.StoredItemsAsync(package);
        await factory.ChangeItemAsync(items[0].Id, i => i.Sha256 = new string('f', 64));

        using var response = await owner.GetAtAsync($"{Route}/{package}/export");
        var verifications = await factory.StoredVerificationsAsync(package);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("preservation_package_integrity", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        var kept = Assert.Single(verifications);
        Assert.Equal("failed", kept.Result);
        Assert.Equal("export", kept.Trigger);
    }

    private static async Task<string> ReadEntryAsync(ZipArchive zip, string name)
    {
        await using var stream = await zip.GetEntry(name)!.OpenAsync();
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return await reader.ReadToEndAsync();
    }

    private static async Task<(Guid Package, IReadOnlyList<Guid> Documents)> FilledPackageAsync(HttpClient owner, string seed, (string From, string To)? period)
    {
        object body = period is { } p
            ? new { document_class = "dms_document", name = "Filled " + seed, period_from = p.From, period_to = p.To }
            : new { document_class = "dms_document", name = "Filled " + seed };
        using var created = await owner.PostAsJsonAsync(Route, body);
        var package = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
        var documents = new List<Guid>();
        for (var index = 0; index < 2; index++)
        {
            var document = await owner.UploadedAsync(string.Create(CultureInfo.InvariantCulture, $"Document {index}"), string.Create(CultureInfo.InvariantCulture, $"{seed}-{index}"));
            using var added = await owner.PostAsJsonAsync($"{Route}/{package}/items", new { source_id = document });
            Assert.Equal(HttpStatusCode.Created, added.StatusCode);
            documents.Add(document);
        }

        return (package, documents);
    }
}
