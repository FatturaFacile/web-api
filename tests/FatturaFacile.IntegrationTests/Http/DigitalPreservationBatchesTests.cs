// <copyright file="DigitalPreservationBatchesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.DigitalPreservationTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Opening, listing and reading the digital preservation batches over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DigitalPreservationBatchesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>A batch collects the documents of the period into a new package, numbers itself and starts as a draft.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Create_CollectsTheDocumentsOfThePeriod()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresCreate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await UploadDocumentsAsync(owner, "pres-create", 2);

        using var created = await owner.PostAsJsonAsync(Batches, new { document_category = "dms_document", period_from = PeriodFrom, period_to = PeriodTo, jurisdiction = "ch" });
        using var second = await owner.PostAsJsonAsync(Batches, new { document_category = "dms_document", period_from = PeriodFrom, period_to = PeriodTo });
        var body = (await created.ReadJsonAsync()).GetProperty("data");
        var other = (await second.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.StoredBatchAsync(body.GetProperty("id").GetGuid());
        var package = await factory.StoredPackageAsync(stored.PackageId);
        var items = await factory.StoredItemsAsync(stored.PackageId);
        var country = await factory.TenantCountryAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(BatchNumber(1), body.GetProperty("batch_number").GetString());
        Assert.Equal("draft", body.GetProperty("status").GetString());
        Assert.Equal("ch", body.GetProperty("jurisdiction").GetString());
        Assert.Equal("dms_document", body.GetProperty("document_category").GetString());
        Assert.Equal(PeriodFrom, body.GetProperty("period_from").GetString());
        Assert.Equal(2, body.GetProperty("item_count").GetInt32());
        Assert.Equal(items.Sum(i => i.SizeBytes), body.GetProperty("total_size_bytes").GetInt64());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("pda_sha256").ValueKind);
        Assert.False(body.GetProperty("has_timestamp").GetBoolean());
        Assert.False(body.GetProperty("has_rdv").GetBoolean());
        Assert.Equal(PreservationBatchStatuses.Draft, stored.Status);
        Assert.Equal(PreservationPackageStatuses.Open, package.Status);
        Assert.Equal(2, items.Count);
        Assert.All(items, i => Assert.True(i.Sha256.Length == 64 && string.Equals(i.SourceType, PreservationSourceTypes.Document, StringComparison.Ordinal)));
        Assert.True(await factory.VaultFileExistsAsync(world.Tenant, items[0].StoragePath));
        Assert.Equal(BatchNumber(2), other.GetProperty("batch_number").GetString());
        Assert.Equal(string.Equals(country, "CH", StringComparison.Ordinal) ? "ch" : "it", other.GetProperty("jurisdiction").GetString());
    }

    /// <summary>A batch needs a class the document manager can fill, a period with documents and a user who may write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Create_RefusesWhatCannotBeCollected()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresCreateRefused");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        await UploadDocumentsAsync(owner, "pres-create-refused", 1);
        var valid = new { document_category = "dms_document", period_from = PeriodFrom, period_to = PeriodTo };

        using var empty = await owner.PostAsJsonAsync(Batches, new { document_category = "dms_document", period_from = "2001-01-01", period_to = "2001-12-31" });
        using var unsupported = await owner.PostAsJsonAsync(Batches, new { document_category = "sales_invoice", period_from = PeriodFrom, period_to = PeriodTo });
        using var unknown = await owner.PostAsJsonAsync(Batches, new { document_category = "letters", period_from = PeriodFrom, period_to = PeriodTo });
        using var reversed = await owner.PostAsJsonAsync(Batches, new { document_category = "dms_document", period_from = PeriodTo, period_to = PeriodFrom });
        using var regime = await owner.PostAsJsonAsync(Batches, new { document_category = "dms_document", period_from = PeriodFrom, period_to = PeriodTo, jurisdiction = "de" });
        using var missing = await owner.PostAsJsonAsync(Batches, new { });
        using var typed = await owner.PostAsJsonAsync(Batches, new { document_category = 5, period_from = PeriodFrom, period_to = PeriodTo });
        using var readOnly = await reader.PostAsJsonAsync(Batches, valid);
        using var denied = await member.PostAsJsonAsync(Batches, valid);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal("preservation_batch_nothing", (await empty.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unsupported.StatusCode);
        Assert.Equal("preservation_batch_category_unsupported", (await unsupported.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, regime.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    /// <summary>The list is narrowed by state, regime, class and number, and keeps the batches of other companies out.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Index_FiltersTheBatches()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresIndex");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        await UploadDocumentsAsync(owner, "pres-index", 1);
        var swiss = await OpenBatchAsync(owner, "ch");
        var italian = await OpenBatchAsync(owner, "it");
        _ = await factory.SeedBatchAsync(world.Foreign);
        await factory.ChangeBatchAsync(italian, b => b.Status = PreservationBatchStatuses.Sealed);

        using var all = await reader.GetAtAsync(Batches);
        using var sealedOnly = await reader.GetAtAsync(Batches + "?status=sealed");
        using var ch = await reader.GetAtAsync(Batches + "?jurisdiction=ch");
        using var category = await reader.GetAtAsync(Batches + "?document_category=dms_document");
        using var search = await reader.GetAtAsync(Batches + "?search=00002");
        using var badStatus = await reader.GetAtAsync(Batches + "?status=open");
        using var badRegime = await reader.GetAtAsync(Batches + "?jurisdiction=de");
        using var badCategory = await reader.GetAtAsync(Batches + "?document_category=letters");
        using var badPage = await reader.GetAtAsync(Batches + "?per_page=101");
        using var denied = await member.GetAtAsync(Batches);
        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(2, rows.Count);
        Assert.Equal(italian, rows[0].GetProperty("id").GetGuid());
        Assert.Equal(1, rows[0].GetProperty("item_count").GetInt32());
        Assert.Equal(italian, Assert.Single((await sealedOnly.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList()).GetProperty("id").GetGuid());
        Assert.Equal(swiss, Assert.Single((await ch.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList()).GetProperty("id").GetGuid());
        Assert.Equal(2, (await category.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(italian, Assert.Single((await search.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList()).GetProperty("id").GetGuid());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRegime.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCategory.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPage.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    /// <summary>Reading a batch returns its documents and is written in the access log; another company sees nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_ReturnsTheDocumentsAndLogsTheReading()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresShow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        await UploadDocumentsAsync(owner, "pres-show", 2);
        var batch = await OpenBatchAsync(owner);
        var foreign = await factory.SeedBatchAsync(world.Foreign);

        using var response = await reader.GetAtAsync($"{Batches}/{batch}");
        using var other = await reader.GetAtAsync($"{Batches}/{foreign}");
        using var unknown = await reader.GetAtAsync($"{Batches}/{Guid.NewGuid()}");
        using var denied = await member.GetAtAsync($"{Batches}/{batch}");
        var body = (await response.ReadJsonAsync()).GetProperty("data");
        var items = body.GetProperty("items").EnumerateArray().ToList();
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);
        var stored = await factory.StoredBatchAsync(batch);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(batch, body.GetProperty("id").GetGuid());
        Assert.Equal(stored.PackageId, body.GetProperty("package_id").GetGuid());
        Assert.Equal(2, items.Count);
        Assert.Equal(1, items[0].GetProperty("sequence").GetInt32());
        Assert.Equal(64, items[0].GetProperty("sha256").GetString()!.Length);
        Assert.Equal("open", items[0].GetProperty("package_status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal("preservation_batch_not_found", (await other.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Contains(logs, l => string.Equals(l.Action, "view", StringComparison.Ordinal) && l.PackageId == stored.PackageId);
    }

    /// <summary>The audit log is the access log of the archive, narrowed by action and batch.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AuditLogs_ListTheAccessesOfABatch()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresAudit");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        await UploadDocumentsAsync(owner, "pres-audit", 1);
        var first = await OpenBatchAsync(owner);
        var second = await OpenBatchAsync(owner);
        using var viewedFirst = await reader.GetAtAsync($"{Batches}/{first}");
        using var viewedSecond = await reader.GetAtAsync($"{Batches}/{second}");
        using var viewedAgain = await reader.GetAtAsync($"{Batches}/{second}");

        using var everything = await reader.GetAtAsync($"{Root}/audit-logs");
        using var ofSecond = await reader.GetAtAsync($"{Root}/audit-logs?batch_id={second}");
        using var views = await reader.GetAtAsync($"{Root}/audit-logs?action=view&batch_id={first}");
        using var none = await reader.GetAtAsync($"{Root}/audit-logs?action=search");
        using var unknown = await reader.GetAtAsync($"{Root}/audit-logs?batch_id={Guid.NewGuid()}");
        using var empty = await reader.GetAtAsync($"{Root}/audit-logs?batch_id={Guid.Empty}");
        using var longAction = await reader.GetAtAsync($"{Root}/audit-logs?action={new string('a', 31)}");
        using var badPage = await reader.GetAtAsync($"{Root}/audit-logs?per_page=101");
        using var denied = await member.GetAtAsync($"{Root}/audit-logs");
        var all = (await everything.ReadJsonAsync()).GetProperty("data").GetArrayLength();

        Assert.Equal(HttpStatusCode.OK, everything.StatusCode);
        Assert.True(all >= 3);
        Assert.Equal(2, (await ofSecond.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await views.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longAction.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPage.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, viewedFirst.StatusCode);
        Assert.Equal(HttpStatusCode.OK, viewedSecond.StatusCode);
        Assert.Equal(HttpStatusCode.OK, viewedAgain.StatusCode);
    }
}
