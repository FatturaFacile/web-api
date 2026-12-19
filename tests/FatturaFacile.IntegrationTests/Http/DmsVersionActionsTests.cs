// <copyright file="DmsVersionActionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Restoring a version and checking its file over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsVersionActionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsDocumentTestSupport.Documents;

    /// <summary>An earlier version comes back as a new version that keeps the history and says where it came from.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Restore_StoresTheOldFileAsTheNextVersion()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsRestore");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await member.UploadedAsync("Contract", "restore-one");
        using var second = await member.PostVersionAsync(id, "two.pdf", DmsDocumentTestSupport.Pdf("restore-two"));
        var first = (await factory.StoredVersionsAsync(id))[0];

        using var response = await member.PostAsJsonAsync($"{Route}/{id}/versions/{first.Id}/restore", new { comment = "Back to the first file" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var empty = await member.PostAsync(new Uri($"{Route}/{id}/versions/{(await factory.StoredVersionsAsync(id))[1].Id}/restore", UriKind.Relative), content: null);
        var stored = await factory.StoredDocumentAsync(id);
        var versions = await factory.StoredVersionsAsync(id);
        var actions = await owner.AuditActionsAsync(id);

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(3, data.GetProperty("version_number").GetInt32());
        Assert.Equal(1, data.GetProperty("restored_from_version").GetInt32());
        Assert.Equal("restore", data.GetProperty("source").GetString());
        Assert.Equal("Back to the first file", data.GetProperty("comment").GetString());
        Assert.Equal(first.Sha256, data.GetProperty("sha256").GetString());
        Assert.True(data.GetProperty("in_vault").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, empty.StatusCode);
        Assert.Equal(4, stored.CurrentVersion);
        Assert.Equal(4, versions.Count);
        Assert.Equal(2, versions[3].RestoredFromVersion);
        Assert.NotEqual(first.BlobId, versions[2].BlobId);
        Assert.Contains("DMS_VERSION_RESTORED", actions);
    }

    /// <summary>The rules of a restore: the current version, a frozen or locked document, a missing file and the rights.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Restore_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsRestoreRules");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await member.UploadedAsync("Contract", "restore-rules-one");
        using var second = await member.PostVersionAsync(id, "two.pdf", DmsDocumentTestSupport.Pdf("restore-rules-two"));
        var versions = await factory.StoredVersionsAsync(id);
        var hidden = await factory.SeedDocumentAsync(world.Tenant, "Hidden", confidential: true);
        var tooLongComment = new string('c', 501);

        using var current = await member.PostAsync(new Uri($"{Route}/{id}/versions/{versions[1].Id}/restore", UriKind.Relative), content: null);
        using var unknown = await member.PostAsync(new Uri($"{Route}/{id}/versions/{Guid.NewGuid()}/restore", UriKind.Relative), content: null);
        using var otherDocument = await member.PostAsync(new Uri($"{Route}/{hidden}/versions/{versions[0].Id}/restore", UriKind.Relative), content: null);
        using var readOnly = await reader.PostAsync(new Uri($"{Route}/{id}/versions/{versions[0].Id}/restore", UriKind.Relative), content: null);
        using var tooLong = await member.PostAsJsonAsync($"{Route}/{id}/versions/{versions[0].Id}/restore", new { comment = tooLongComment });
        using var wrongType = await member.PostAsJsonAsync($"{Route}/{id}/versions/{versions[0].Id}/restore", new { comment = 5 });
        await factory.ChangeDocumentAsync(id, d => d.CheckedOutBy = Guid.NewGuid());
        using var locked = await member.PostAsync(new Uri($"{Route}/{id}/versions/{versions[0].Id}/restore", UriKind.Relative), content: null);
        await factory.ChangeDocumentAsync(id, d =>
        {
            d.CheckedOutBy = null;
            d.LegalHold = true;
        });
        using var frozen = await member.PostAsync(new Uri($"{Route}/{id}/versions/{versions[0].Id}/restore", UriKind.Relative), content: null);
        await factory.ChangeDocumentAsync(id, d => d.LegalHold = false);
        await factory.DetachBlobAsync(versions[0].Id);
        using var gone = await member.PostAsync(new Uri($"{Route}/{id}/versions/{versions[0].Id}/restore", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, current.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherDocument.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozen.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>The storage quota stops a restore that would not fit.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Restore_RespectsTheQuota()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsRestoreQuota");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var id = await member.UploadedAsync("Contract", "restore-quota-one");
        using var second = await member.PostVersionAsync(id, "two.pdf", DmsDocumentTestSupport.Pdf("restore-quota-two"));
        var versions = await factory.StoredVersionsAsync(id);
        await factory.SetQuotaAsync(world.Tenant, 1);

        using var response = await member.PostAsync(new Uri($"{Route}/{id}/versions/{versions[0].Id}/restore", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(2, (await factory.StoredVersionsAsync(id)).Count);
    }

    /// <summary>A file in the vault is intact; a changed record, a missing file and a damaged file are not.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Verify_ComparesTheHashes()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsVerify");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var intact = await member.UploadedAsync("Intact", "verify-intact");
        var changed = await member.UploadedAsync("Changed", "verify-changed");
        var purged = await member.UploadedAsync("Purged", "verify-purged");
        var damaged = await member.UploadedAsync("Damaged", "verify-damaged");
        var hidden = await factory.SeedDocumentAsync(world.Tenant, "Hidden", confidential: true);
        var intactVersion = (await factory.StoredVersionsAsync(intact))[0];
        var changedVersion = (await factory.StoredVersionsAsync(changed))[0];
        var purgedVersion = (await factory.StoredVersionsAsync(purged))[0];
        var damagedVersion = (await factory.StoredVersionsAsync(damaged))[0];
        await factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<DmsDocumentVersion>().IgnoreQueryFilters().FirstAsync(v => v.Id == changedVersion.Id);
            row.Sha256 = new string('0', 64);
            _ = await db.SaveChangesAsync();
            return 0;
        });
        await factory.DetachBlobAsync(purgedVersion.Id);
        await DmsVaultTestSupport.DamageAsync(factory, damagedVersion.BlobId!.Value);

        using var okResponse = await reader.GetAsync($"{Route}/{intact}/versions/{intactVersion.Id}/verify");
        using var changedResponse = await member.GetAsync($"{Route}/{changed}/versions/{changedVersion.Id}/verify");
        using var purgedResponse = await member.GetAsync($"{Route}/{purged}/versions/{purgedVersion.Id}/verify");
        using var damagedResponse = await member.GetAsync($"{Route}/{damaged}/versions/{damagedVersion.Id}/verify");
        using var unknown = await member.GetAsync($"{Route}/{intact}/versions/{Guid.NewGuid()}/verify");
        using var invisible = await member.GetAsync($"{Route}/{hidden}/versions/{intactVersion.Id}/verify");
        var ok = (await okResponse.ReadJsonAsync()).GetProperty("data");
        var different = (await changedResponse.ReadJsonAsync()).GetProperty("data");
        var missing = (await purgedResponse.ReadJsonAsync()).GetProperty("data");
        var broken = (await damagedResponse.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, okResponse.StatusCode);
        Assert.True(ok.GetProperty("is_intact").GetBoolean());
        Assert.Equal(intactVersion.Sha256, ok.GetProperty("recorded_sha256").GetString());
        Assert.Equal(intactVersion.Sha256, ok.GetProperty("current_sha256").GetString());
        Assert.False(different.GetProperty("is_intact").GetBoolean());
        Assert.Equal(new string('0', 64), different.GetProperty("recorded_sha256").GetString());
        Assert.Equal(changedVersion.Sha256, different.GetProperty("current_sha256").GetString());
        Assert.False(missing.GetProperty("is_intact").GetBoolean());
        Assert.Equal(JsonValueKind.Null, missing.GetProperty("current_sha256").ValueKind);
        Assert.False(broken.GetProperty("is_intact").GetBoolean());
        Assert.Equal(JsonValueKind.Null, broken.GetProperty("current_sha256").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, invisible.StatusCode);
    }
}
