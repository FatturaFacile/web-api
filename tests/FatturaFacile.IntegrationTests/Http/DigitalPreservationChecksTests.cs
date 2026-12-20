// <copyright file="DigitalPreservationChecksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.DigitalPreservationTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Checking, exporting and reporting on the sealed digital preservation batches over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DigitalPreservationChecksTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>A check passes while the files and the Merkle root are intact, and fails and says what changed when they are not.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Verify_ReportsWhatChanged()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresVerify");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var batch = await SealedBatchAsync(owner, "pres-verify", 2);
        var draft = await OpenBatchAsync(owner);
        var foreign = await factory.SeedBatchAsync(world.Foreign, PreservationBatchStatuses.Sealed);
        var stored = await factory.StoredBatchAsync(batch);
        var items = await factory.StoredItemsAsync(stored.PackageId);

        using var intact = await owner.PostAtAsync($"{Batches}/{batch}/verify");
        using var notSealed = await owner.PostAtAsync($"{Batches}/{draft}/verify");
        using var other = await owner.PostAtAsync($"{Batches}/{foreign}/verify");
        using var readOnly = await reader.PostAtAsync($"{Batches}/{batch}/verify");
        using var denied = await member.PostAtAsync($"{Batches}/{batch}/verify");
        await factory.ChangeBatchAsync(batch, b => b.MerkleRootSha256 = new string('0', 64));
        using var merkle = await owner.PostAtAsync($"{Batches}/{batch}/verify");
        await factory.ChangeItemAsync(items[0].Id, i => i.StoragePath = "missing/" + Guid.NewGuid().ToString("N"));
        using var missing = await owner.PostAtAsync($"{Batches}/{batch}/verify");
        var passed = (await intact.ReadJsonAsync()).GetProperty("data");
        var merkleBody = (await merkle.ReadJsonAsync()).GetProperty("data");
        var missingBody = (await missing.ReadJsonAsync()).GetProperty("data");
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);
        var verifications = await factory.StoredVerificationsAsync(stored.PackageId);

        Assert.Equal(HttpStatusCode.OK, intact.StatusCode);
        Assert.Equal("passed", passed.GetProperty("result").GetString());
        Assert.True(passed.GetProperty("manifest_ok").GetBoolean());
        Assert.True(passed.GetProperty("merkle_ok").GetBoolean());
        Assert.Equal(2, passed.GetProperty("checked_items").GetInt32());
        Assert.Equal(0, passed.GetProperty("failed_items").GetInt32());
        Assert.Equal(batch, passed.GetProperty("batch_id").GetGuid());
        Assert.Equal(HttpStatusCode.Conflict, notSealed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("failed", merkleBody.GetProperty("result").GetString());
        Assert.False(merkleBody.GetProperty("merkle_ok").GetBoolean());
        Assert.True(merkleBody.GetProperty("manifest_ok").GetBoolean());
        Assert.Equal("failed", missingBody.GetProperty("result").GetString());
        Assert.Equal(1, missingBody.GetProperty("failed_items").GetInt32());
        Assert.Equal("missing", Assert.Single(missingBody.GetProperty("failures").EnumerateArray()).GetProperty("reason").GetString());
        Assert.Equal(3, verifications.Count);
        Assert.Contains(logs, l => string.Equals(l.Action, "verify", StringComparison.Ordinal) && l.PackageId == stored.PackageId);
    }

    /// <summary>The export is the distribution package of a sealed batch, named after it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_DownloadsTheDistributionPackage()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresExport");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var batch = await SealedBatchAsync(owner, "pres-export", 2);
        var draft = await OpenBatchAsync(owner);
        var foreign = await factory.SeedBatchAsync(world.Foreign, PreservationBatchStatuses.Sealed);
        var stored = await factory.StoredBatchAsync(batch);

        using var response = await reader.GetAtAsync($"{Batches}/{batch}/export-pdd");
        using var notSealed = await reader.GetAtAsync($"{Batches}/{draft}/export-pdd");
        using var other = await reader.GetAtAsync($"{Batches}/{foreign}/export-pdd");
        using var denied = await member.GetAtAsync($"{Batches}/{batch}/export-pdd");
        var bytes = await response.Content.ReadAsByteArrayAsync();
        await using var zip = new ZipArchive(new MemoryStream(bytes), ZipArchiveMode.Read);
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);
        await factory.ChangeBatchAsync(batch, b => b.Status = PreservationBatchStatuses.Dispatched);
        var items = await factory.StoredItemsAsync(stored.PackageId);
        await factory.ChangeItemAsync(items[0].Id, i => i.Sha256 = new string('f', 64));
        using var broken = await reader.GetAtAsync($"{Batches}/{batch}/export-pdd");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/zip", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains(stored.BatchNumber, response.Content.Headers.ContentDisposition?.FileNameStar ?? response.Content.Headers.ContentDisposition?.FileName, StringComparison.Ordinal);
        Assert.Equal(4, zip.Entries.Count);
        Assert.NotNull(zip.GetEntry("manifest.json"));
        Assert.Equal(HttpStatusCode.Conflict, notSealed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Contains(logs, l => string.Equals(l.Action, "export", StringComparison.Ordinal) && l.PackageId == stored.PackageId);
        Assert.Equal(HttpStatusCode.Conflict, broken.StatusCode);
        Assert.Equal("preservation_package_integrity", (await broken.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>Running a check keeps its outcome, and the list shows the checks newest first.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PeriodicChecks_AreRunAndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresChecks");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var accountant = await factory.CreateBearerClientAsync(await factory.AddAccountantAsync(world.Tenant, "PresChecks"));
        var batch = await SealedBatchAsync(owner, "pres-checks", 2);
        var draft = await OpenBatchAsync(owner);
        var foreign = await factory.SeedBatchAsync(world.Foreign, PreservationBatchStatuses.Sealed);
        var stored = await factory.StoredBatchAsync(batch);
        var items = await factory.StoredItemsAsync(stored.PackageId);

        using var empty = await reader.GetAtAsync($"{Batches}/{batch}/periodic-checks");
        using var first = await owner.PostAtAsync($"{Batches}/{batch}/periodic-checks");
        await factory.ChangeItemAsync(items[1].Id, i => i.Sha256 = new string('0', 64));
        using var second = await owner.PostAtAsync($"{Batches}/{batch}/periodic-checks");
        using var listed = await reader.GetAtAsync($"{Batches}/{batch}/periodic-checks");
        using var notSealed = await owner.PostAtAsync($"{Batches}/{draft}/periodic-checks");
        using var other = await owner.PostAtAsync($"{Batches}/{foreign}/periodic-checks");
        using var otherList = await reader.GetAtAsync($"{Batches}/{foreign}/periodic-checks");
        using var byAccountant = await accountant.PostAtAsync($"{Batches}/{batch}/periodic-checks");
        using var readOnly = await reader.PostAtAsync($"{Batches}/{batch}/periodic-checks");
        using var denied = await member.GetAtAsync($"{Batches}/{batch}/periodic-checks");
        var passed = (await first.ReadJsonAsync()).GetProperty("data");
        var failed = (await second.ReadJsonAsync()).GetProperty("data");
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var checks = await factory.StoredChecksAsync(batch);
        var verifications = await factory.StoredVerificationsAsync(stored.PackageId);

        Assert.Equal(0, (await empty.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.True(passed.GetProperty("passed").GetBoolean());
        Assert.Equal("integrity", passed.GetProperty("check_type").GetString());
        Assert.Equal(2, passed.GetProperty("files_checked").GetInt32());
        Assert.Equal(0, passed.GetProperty("files_failed").GetInt32());
        Assert.True(passed.GetProperty("details").GetProperty("merkle_ok").GetBoolean());
        Assert.Equal(batch, passed.GetProperty("batch_id").GetGuid());
        Assert.NotEqual(Guid.Empty, passed.GetProperty("performed_by").GetGuid());
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.False(failed.GetProperty("passed").GetBoolean());
        Assert.Equal(1, failed.GetProperty("files_failed").GetInt32());
        Assert.False(failed.GetProperty("details").GetProperty("merkle_ok").GetBoolean());
        Assert.Equal(2, rows.Count);
        Assert.Equal(failed.GetProperty("id").GetGuid(), rows[0].GetProperty("id").GetGuid());
        Assert.Equal(2, checks.Count);
        Assert.Equal(2, verifications.Count(v => string.Equals(v.Trigger, "periodic", StringComparison.Ordinal)));
        Assert.Equal(HttpStatusCode.Conflict, notSealed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byAccountant.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    /// <summary>The GeBueV manifest lists the documents and the protection of a sealed Swiss batch, and refuses other regimes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Manifest_DescribesASwissBatch()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresManifest");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var swiss = await SealedBatchAsync(owner, "pres-manifest", 2, "ch");
        var italian = await OpenBatchAsync(owner, "it");
        using var sealedItalian = await owner.PostAtAsync($"{Batches}/{italian}/seal");
        var draft = await OpenBatchAsync(owner, "ch");
        var foreign = await factory.SeedBatchAsync(world.Foreign, PreservationBatchStatuses.Sealed);
        using var run = await owner.PostAtAsync($"{Batches}/{swiss}/periodic-checks");
        var stored = await factory.StoredBatchAsync(swiss);

        using var response = await reader.GetAtAsync($"{Batches}/{swiss}/gebuev-manifest");
        using var notSwiss = await reader.GetAtAsync($"{Batches}/{italian}/gebuev-manifest");
        using var notSealed = await reader.GetAtAsync($"{Batches}/{draft}/gebuev-manifest");
        using var other = await reader.GetAtAsync($"{Batches}/{foreign}/gebuev-manifest");
        using var denied = await member.GetAtAsync($"{Batches}/{swiss}/gebuev-manifest");
        var body = (await response.ReadJsonAsync()).GetProperty("data");
        var documents = body.GetProperty("documents").EnumerateArray().ToList();
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(stored.BatchNumber, body.GetProperty("batch_number").GetString());
        Assert.Contains("GeBueV", body.GetProperty("regulation").GetString(), StringComparison.Ordinal);
        Assert.Equal("sealed", body.GetProperty("status").GetString());
        Assert.Equal(2, body.GetProperty("item_count").GetInt32());
        Assert.Equal(stored.MerkleRootSha256, body.GetProperty("merkle_root_sha256").GetString());
        Assert.Equal(stored.PdaSha256, body.GetProperty("pda_sha256").GetString());
        Assert.Equal(1, body.GetProperty("periodic_checks").GetInt32());
        Assert.Equal(1, body.GetProperty("periodic_checks_passed").GetInt32());
        Assert.Equal(JsonValueKind.String, body.GetProperty("last_check_at").ValueKind);
        Assert.Equal(2, documents.Count);
        Assert.Equal(1, documents[0].GetProperty("sequence").GetInt32());
        Assert.Equal(64, documents[0].GetProperty("sha256").GetString()!.Length);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notSwiss.StatusCode);
        Assert.Equal("preservation_batch_not_swiss", (await notSwiss.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, notSealed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sealedItalian.StatusCode);
        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        Assert.Contains(logs, l => string.Equals(l.Action, "batch_manifest", StringComparison.Ordinal) && l.PackageId == stored.PackageId);
    }

    /// <summary>The audit report compares the sealed hashes and the chain, counts the checks and notices a changed hash.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AuditReport_ComparesTheSealedHashes()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresReport");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var first = await SealedBatchAsync(owner, "pres-report", 2);
        var chained = await OpenBatchAsync(owner);
        using var sealedChained = await owner.PostAtAsync($"{Batches}/{chained}/seal");
        var draft = await OpenBatchAsync(owner);
        var foreign = await factory.SeedBatchAsync(world.Foreign, PreservationBatchStatuses.Sealed);
        using var passedCheck = await owner.PostAtAsync($"{Batches}/{first}/periodic-checks");
        var stored = await factory.StoredBatchAsync(first);

        using var report = await reader.GetAtAsync($"{Batches}/{first}/integrity-audit-report");
        using var chainedReport = await reader.GetAtAsync($"{Batches}/{chained}/integrity-audit-report");
        using var notSealed = await reader.GetAtAsync($"{Batches}/{draft}/integrity-audit-report");
        using var other = await reader.GetAtAsync($"{Batches}/{foreign}/integrity-audit-report");
        using var denied = await member.GetAtAsync($"{Batches}/{first}/integrity-audit-report");
        await factory.ChangeBatchAsync(chained, b => b.PreviousBatchSha256 = new string('1', 64));
        using var brokenChain = await reader.GetAtAsync($"{Batches}/{chained}/integrity-audit-report");
        var items = await factory.StoredItemsAsync(stored.PackageId);
        await factory.ChangeItemAsync(items[0].Id, i => i.Sha256 = new string('0', 64));
        using var brokenRoot = await reader.GetAtAsync($"{Batches}/{first}/integrity-audit-report");
        var body = (await report.ReadJsonAsync()).GetProperty("data");
        var linked = (await chainedReport.ReadJsonAsync()).GetProperty("data");
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, report.StatusCode);
        Assert.Equal(stored.BatchNumber, body.GetProperty("batch_number").GetString());
        Assert.Equal("sealed", body.GetProperty("status").GetString());
        Assert.Equal(2, body.GetProperty("item_count").GetInt32());
        Assert.True(body.GetProperty("merkle_valid").GetBoolean());
        Assert.True(body.GetProperty("chain_valid").GetBoolean());
        Assert.False(body.GetProperty("timestamped").GetBoolean());
        Assert.Equal(1, body.GetProperty("checks_total").GetInt32());
        Assert.Equal(1, body.GetProperty("checks_passed").GetInt32());
        Assert.Equal(0, body.GetProperty("checks_failed").GetInt32());
        Assert.True(body.GetProperty("last_check_passed").GetBoolean());
        Assert.True(body.GetProperty("accesses").GetInt32() >= 1);
        Assert.True(linked.GetProperty("chain_valid").GetBoolean());
        Assert.Equal(JsonValueKind.Null, linked.GetProperty("last_check_passed").ValueKind);
        Assert.False((await brokenChain.ReadJsonAsync()).GetProperty("data").GetProperty("chain_valid").GetBoolean());
        Assert.False((await brokenRoot.ReadJsonAsync()).GetProperty("data").GetProperty("merkle_valid").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, notSealed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sealedChained.StatusCode);
        Assert.Equal(HttpStatusCode.Created, passedCheck.StatusCode);
        Assert.Contains(logs, l => string.Equals(l.Action, "batch_audit_report", StringComparison.Ordinal) && l.PackageId == stored.PackageId);
    }

    private static async Task<Guid> SealedBatchAsync(HttpClient owner, string seed, int documents, string jurisdiction = "ch")
    {
        await UploadDocumentsAsync(owner, seed, documents);
        var batch = await OpenBatchAsync(owner, jurisdiction);
        using var sealedBatch = await owner.PostAtAsync($"{Batches}/{batch}/seal");
        Assert.Equal(HttpStatusCode.OK, sealedBatch.StatusCode);
        return batch;
    }
}
