// <copyright file="DigitalPreservationItemsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Net;
using System.Text.Json;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.DigitalPreservationAdminTestSupport;
using static FatturaFacile.IntegrationTests.Support.DigitalPreservationTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The documents kept in the digital preservation batches over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DigitalPreservationItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>The list shows the documents of the batches of the company, narrowed by batch and search, and writes the search in the access log.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Index_ListsTheDocumentsOfTheBatches()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresItemsIndex");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        await UploadDocumentsAsync(owner, "pres-items-index", 3);
        var first = await OpenBatchAsync(owner);
        var second = await OpenBatchAsync(owner);
        var foreignBatch = await factory.SeedBatchAsync(world.Foreign);
        var foreignPackage = (await factory.StoredBatchAsync(foreignBatch)).PackageId;
        _ = await factory.SeedItemAsync(world.Foreign, foreignPackage, 1, "foreign-file.xml");
        var firstPackage = (await factory.StoredBatchAsync(first)).PackageId;
        var stored = await factory.StoredItemsAsync(firstPackage);
        var plainPackage = await factory.SeedPackageAsync(world.Tenant, "Plain", DocumentTrustTestSupport.Today.AddYears(1));
        _ = await factory.SeedItemAsync(world.Tenant, plainPackage, 1, "plain-file.xml");
        await factory.ChangeItemAsync(stored[0].Id, i => i.FileName = "Quarterly-report.pdf");
        await factory.ChangeItemAsync(stored[1].Id, i => (i.DocumentNumber, i.CounterpartName) = ("INV-777", "Acme Corporation"));

        using var all = await reader.GetAtAsync(Items);
        using var byBatch = await reader.GetAtAsync($"{Items}?batch_id={second}");
        using var paged = await reader.GetAtAsync($"{Items}?batch_id={first}&per_page=2&page=2");
        using var byName = await reader.GetAtAsync($"{Items}?search=QUARTERLY-report");
        using var byNumber = await reader.GetAtAsync($"{Items}?search=inv-777");
        using var byCounterpart = await reader.GetAtAsync($"{Items}?search=acme");
        using var none = await reader.GetAtAsync($"{Items}?search=no-such-document");
        using var unknownBatch = await reader.GetAtAsync($"{Items}?batch_id={Guid.NewGuid()}");
        using var badSearch = await reader.GetAtAsync($"{Items}?search={new string('s', 101)}");
        using var badPage = await reader.GetAtAsync(Items + "?per_page=101");
        using var denied = await member.GetAtAsync(Items);
        using var unauthorized = await anonymous.GetAtAsync(Items);
        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(6, rows.Count);
        Assert.DoesNotContain(rows, r => string.Equals(r.GetProperty("file_name").GetString(), "foreign-file.xml", StringComparison.Ordinal));
        Assert.DoesNotContain(rows, r => string.Equals(r.GetProperty("file_name").GetString(), "plain-file.xml", StringComparison.Ordinal));
        Assert.All(rows, r => Assert.Equal("draft", r.GetProperty("batch_status").GetString()));
        Assert.Contains(rows, r => r.GetProperty("batch_id").GetGuid() == first && string.Equals(r.GetProperty("batch_number").GetString(), BatchNumber(1), StringComparison.Ordinal));
        var row = rows[0];
        Assert.Equal(64, row.GetProperty("sha256").GetString()!.Length);
        Assert.True(row.GetProperty("size").GetInt64() > 0);
        Assert.Equal(1, row.GetProperty("sequence").GetInt32());
        Assert.Equal(3, (await byBatch.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await paged.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.NotEmpty((await byName.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(stored[1].Id, Assert.Single((await byNumber.ReadJsonAsync()).GetProperty("data").EnumerateArray(), r => r.GetProperty("batch_id").GetGuid() == first).GetProperty("id").GetGuid());
        Assert.NotEmpty((await byCounterpart.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await unknownBatch.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSearch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPage.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Contains(logs, l => string.Equals(l.Action, "search", StringComparison.Ordinal) && l.DetailsJson.Contains("no-such-document", StringComparison.Ordinal));
    }

    /// <summary>The proof folds the sealed hash of each file into the sealed root, and only a sealed batch has one.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MerkleProof_FoldsEachFileIntoTheSealedRoot()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresItemsProof");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var (batch, items) = await SealedItemsAsync(owner, "pres-items-proof", 3);
        var draft = await OpenBatchAsync(owner);
        var draftItem = (await factory.StoredItemsAsync((await factory.StoredBatchAsync(draft)).PackageId))[0];
        var foreignBatch = await factory.SeedBatchAsync(world.Foreign, PreservationBatchStatuses.Sealed);
        var foreignItem = await factory.SeedItemAsync(world.Foreign, (await factory.StoredBatchAsync(foreignBatch)).PackageId, 1, "foreign.xml");
        var plainPackage = await factory.SeedPackageAsync(world.Tenant, "Plain", DocumentTrustTestSupport.Today.AddYears(1));
        var plainItem = await factory.SeedItemAsync(world.Tenant, plainPackage, 1, "plain.xml");
        var stored = await factory.StoredBatchAsync(batch);

        foreach (var (item, index) in items.Select((item, index) => (item, index)))
        {
            using var response = await reader.GetAtAsync($"{Items}/{item.Id}/merkle-proof");
            var body = (await response.ReadJsonAsync()).GetProperty("data");
            var steps = body.GetProperty("proof").EnumerateArray().Select(s => new PreservationMerkleStep(s.GetProperty("hash").GetString()!, s.GetProperty("position").GetString()!)).ToList();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(item.Id, body.GetProperty("item_id").GetGuid());
            Assert.Equal(batch, body.GetProperty("batch_id").GetGuid());
            Assert.Equal(stored.BatchNumber, body.GetProperty("batch_number").GetString());
            Assert.Equal(item.Sha256, body.GetProperty("sha256").GetString());
            Assert.Equal(index, body.GetProperty("leaf_index").GetInt32());
            Assert.Equal(3, body.GetProperty("leaf_count").GetInt32());
            Assert.Equal(stored.MerkleRootSha256, body.GetProperty("merkle_root").GetString());
            Assert.Equal(2, steps.Count);
            Assert.True(body.GetProperty("valid").GetBoolean());
            Assert.True(PreservationMerkleTree.VerifyProof(item.Sha256, steps, stored.MerkleRootSha256));
        }

        using var notSealed = await reader.GetAtAsync($"{Items}/{draftItem.Id}/merkle-proof");
        using var other = await reader.GetAtAsync($"{Items}/{foreignItem}/merkle-proof");
        using var unbatched = await reader.GetAtAsync($"{Items}/{plainItem}/merkle-proof");
        using var unknown = await reader.GetAtAsync($"{Items}/{Guid.NewGuid()}/merkle-proof");
        using var denied = await member.GetAtAsync($"{Items}/{items[0].Id}/merkle-proof");
        using var unauthorized = await anonymous.GetAtAsync($"{Items}/{items[0].Id}/merkle-proof");
        await factory.ChangeBatchAsync(batch, b => b.MerkleRootSha256 = new string('0', 64));
        using var broken = await reader.GetAtAsync($"{Items}/{items[0].Id}/merkle-proof");

        Assert.Equal(HttpStatusCode.Conflict, notSealed.StatusCode);
        Assert.Equal("preservation_batch_not_sealed", (await notSealed.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unbatched.StatusCode);
        Assert.Equal("preservation_item_not_found", (await unbatched.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.False((await broken.ReadJsonAsync()).GetProperty("data").GetProperty("valid").GetBoolean());
    }

    /// <summary>A single document of a sealed batch is checked against its file and its place in the tree; a failure is a result.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Verify_ChecksTheFileAndTheTree()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresItemsVerify");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var (batch, items) = await SealedItemsAsync(owner, "pres-items-verify", 2);
        var draft = await OpenBatchAsync(owner);
        var draftItem = (await factory.StoredItemsAsync((await factory.StoredBatchAsync(draft)).PackageId))[0];
        var foreignBatch = await factory.SeedBatchAsync(world.Foreign, PreservationBatchStatuses.Sealed);
        var foreignItem = await factory.SeedItemAsync(world.Foreign, (await factory.StoredBatchAsync(foreignBatch)).PackageId, 1, "foreign.xml");

        using var intact = await owner.PostAtAsync($"{Items}/{items[0].Id}/verify");
        using var notSealed = await owner.PostAtAsync($"{Items}/{draftItem.Id}/verify");
        using var other = await owner.PostAtAsync($"{Items}/{foreignItem}/verify");
        using var unknown = await owner.PostAtAsync($"{Items}/{Guid.NewGuid()}/verify");
        using var readOnly = await reader.PostAtAsync($"{Items}/{items[0].Id}/verify");
        using var denied = await member.PostAtAsync($"{Items}/{items[0].Id}/verify");
        using var unauthorized = await anonymous.PostAtAsync($"{Items}/{items[0].Id}/verify");
        await factory.ChangeItemAsync(items[0].Id, i => i.StoragePath = "missing/" + Guid.NewGuid().ToString("N"));
        using var missing = await owner.PostAtAsync($"{Items}/{items[0].Id}/verify");
        await factory.ChangeItemAsync(items[1].Id, i => i.Sha256 = new string('f', 64));
        using var changed = await owner.PostAtAsync($"{Items}/{items[1].Id}/verify");
        var passed = (await intact.ReadJsonAsync()).GetProperty("data");
        var missingBody = (await missing.ReadJsonAsync()).GetProperty("data");
        var changedBody = (await changed.ReadJsonAsync()).GetProperty("data");
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, intact.StatusCode);
        Assert.Equal("passed", passed.GetProperty("result").GetString());
        Assert.True(passed.GetProperty("file_ok").GetBoolean());
        Assert.True(passed.GetProperty("merkle_ok").GetBoolean());
        Assert.Equal(JsonValueKind.Null, passed.GetProperty("failure").ValueKind);
        Assert.Equal(items[0].Id, passed.GetProperty("item_id").GetGuid());
        Assert.Equal(batch, passed.GetProperty("batch_id").GetGuid());
        Assert.Equal(JsonValueKind.String, passed.GetProperty("verified_at").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, notSealed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.OK, missing.StatusCode);
        Assert.Equal("failed", missingBody.GetProperty("result").GetString());
        Assert.False(missingBody.GetProperty("file_ok").GetBoolean());
        Assert.True(missingBody.GetProperty("merkle_ok").GetBoolean());
        Assert.Equal("missing", missingBody.GetProperty("failure").GetString());
        Assert.Equal("failed", changedBody.GetProperty("result").GetString());
        Assert.False(changedBody.GetProperty("file_ok").GetBoolean());
        Assert.False(changedBody.GetProperty("merkle_ok").GetBoolean());
        Assert.Equal("hash_mismatch", changedBody.GetProperty("failure").GetString());
        Assert.Equal(3, logs.Count(l => string.Equals(l.Action, "verify", StringComparison.Ordinal)));
    }

    /// <summary>The export of a document is a package with the file, its description and its proof, after the file was read back.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ExportPdd_DownloadsTheDocumentPackage()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresItemsExport");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var (batch, items) = await SealedItemsAsync(owner, "pres-items-export", 2);
        var draft = await OpenBatchAsync(owner);
        var draftItem = (await factory.StoredItemsAsync((await factory.StoredBatchAsync(draft)).PackageId))[0];
        var foreignBatch = await factory.SeedBatchAsync(world.Foreign, PreservationBatchStatuses.Sealed);
        var foreignItem = await factory.SeedItemAsync(world.Foreign, (await factory.StoredBatchAsync(foreignBatch)).PackageId, 1, "foreign.xml");
        var stored = await factory.StoredBatchAsync(batch);

        using var response = await reader.GetAtAsync($"{Items}/{items[1].Id}/export-pdd");
        var bytes = await response.Content.ReadAsByteArrayAsync();
        await using var zip = new ZipArchive(new MemoryStream(bytes), ZipArchiveMode.Read);
        using var notSealed = await reader.GetAtAsync($"{Items}/{draftItem.Id}/export-pdd");
        using var other = await reader.GetAtAsync($"{Items}/{foreignItem}/export-pdd");
        using var unknown = await reader.GetAtAsync($"{Items}/{Guid.NewGuid()}/export-pdd");
        using var denied = await member.GetAtAsync($"{Items}/{items[1].Id}/export-pdd");
        using var unauthorized = await anonymous.GetAtAsync($"{Items}/{items[1].Id}/export-pdd");
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);
        using var description = JsonDocument.Parse(await ReadEntryAsync(zip, "item.json"));
        await factory.ChangeItemAsync(items[1].Id, i => i.Sha256 = new string('f', 64));
        using var broken = await reader.GetAtAsync($"{Items}/{items[1].Id}/export-pdd");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/zip", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains($"{stored.BatchNumber}-0002", response.Content.Headers.ContentDisposition?.FileNameStar ?? response.Content.Headers.ContentDisposition?.FileName, StringComparison.Ordinal);
        Assert.Equal(3, zip.Entries.Count);
        Assert.Equal(items[1].Sha256, await ReadEntryAsync(zip, "item.sha256"));
        Assert.Single(zip.Entries, e => e.FullName.StartsWith("files/", StringComparison.Ordinal));
        Assert.Equal(stored.MerkleRootSha256, description.RootElement.GetProperty("merkle_root").GetString());
        Assert.Equal(1, description.RootElement.GetProperty("leaf_index").GetInt32());
        Assert.Equal(stored.BatchNumber, description.RootElement.GetProperty("batch_number").GetString());
        Assert.Equal(HttpStatusCode.Conflict, notSealed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Contains(logs, l => string.Equals(l.Action, "export", StringComparison.Ordinal) && l.PackageId == stored.PackageId);
        Assert.Equal(HttpStatusCode.Conflict, broken.StatusCode);
        Assert.Equal("preservation_package_integrity", (await broken.ReadJsonAsync()).GetProperty("code").GetString());
    }

    private static async Task<string> ReadEntryAsync(ZipArchive zip, string name)
    {
        var entry = zip.GetEntry(name) ?? throw new InvalidOperationException("The archive has no " + name);
        await using var stream = await entry.OpenAsync();
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync();
    }

    private async Task<(Guid Batch, IReadOnlyList<FatturaFacile.Domain.DocumentTrust.PreservationItem> Items)> SealedItemsAsync(HttpClient owner, string seed, int documents)
    {
        await UploadDocumentsAsync(owner, seed, documents);
        var batch = await OpenBatchAsync(owner);
        using var sealedBatch = await owner.PostAtAsync($"{Batches}/{batch}/seal");
        Assert.Equal(HttpStatusCode.OK, sealedBatch.StatusCode);
        var stored = await factory.StoredBatchAsync(batch);
        return (batch, await factory.StoredItemsAsync(stored.PackageId));
    }
}
