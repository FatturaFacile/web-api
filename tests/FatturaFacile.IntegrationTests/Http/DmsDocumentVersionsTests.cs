// <copyright file="DmsDocumentVersionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The versions of a document over HTTP: the list, new versions, the comparison, the download and the preview.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsDocumentVersionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsDocumentTestSupport.Documents;

    /// <summary>A new file becomes the current version and the list shows every version, newest first.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_AddsTheNextVersion()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsVerStore");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var id = await member.UploadedAsync("Contract", "version-one");

        using var created = await member.PostVersionAsync(id, "second.pdf", DmsDocumentTestSupport.Pdf("version-two"), ("comment", "Fixed the totals"));
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        using var listed = await member.GetAsync($"{Route}/{id}/versions");
        var rows = (await listed.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.StoredDocumentAsync(id);
        var blobs = await factory.StoredBlobsAsync(world.Tenant);
        var actions = await owner.AuditActionsAsync(id);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(2, data.GetProperty("version_number").GetInt32());
        Assert.Equal("second.pdf", data.GetProperty("original_name").GetString());
        Assert.Equal("Fixed the totals", data.GetProperty("comment").GetString());
        Assert.Equal("application/pdf", data.GetProperty("mime_type").GetString());
        Assert.True(data.GetProperty("in_vault").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Equal([2, 1], rows.EnumerateArray().Select(r => r.GetProperty("version_number").GetInt32()));
        Assert.Equal(2, stored.CurrentVersion);
        Assert.True(blobs.Count >= 2);
        Assert.Contains("DMS_VERSION_ADDED", actions);
    }

    /// <summary>A new version is refused when it is the current file, when the document is frozen or locked by someone else, and for bad files.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsVerRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await member.UploadedAsync("Contract", "rules-one");
        var hidden = await factory.SeedDocumentAsync(world.Tenant, "Hidden", confidential: true);

        using var same = await member.PostVersionAsync(id, "again.pdf", DmsDocumentTestSupport.Pdf("rules-one"));
        using var noFile = await member.PostVersionAsync(id, "x.pdf", content: null);
        using var badType = await member.PostVersionAsync(id, "x.exe", [1, 2, 3]);
        using var longComment = await member.PostVersionAsync(id, "x.pdf", DmsDocumentTestSupport.Pdf("rules-two"), ("comment", new string('c', 501)));
        using var readOnly = await reader.PostVersionAsync(id, "x.pdf", DmsDocumentTestSupport.Pdf("rules-three"));
        using var invisible = await member.PostVersionAsync(hidden, "x.pdf", DmsDocumentTestSupport.Pdf("rules-four"));
        using var missing = await member.PostVersionAsync(Guid.NewGuid(), "x.pdf", DmsDocumentTestSupport.Pdf("rules-five"));
        using var lockedByOwner = await owner.PostAsync(new Uri($"{Route}/{id}/check-out", UriKind.Relative), content: null);
        using var blocked = await member.PostVersionAsync(id, "x.pdf", DmsDocumentTestSupport.Pdf("rules-six"));
        using var byManager = await owner.PostVersionAsync(id, "x.pdf", DmsDocumentTestSupport.Pdf("rules-seven"));
        using var hold = await owner.PostAsJsonAsync($"{Route}/{id}/legal-hold", new { reason = "Dispute" });
        using var frozen = await owner.PostVersionAsync(id, "x.pdf", DmsDocumentTestSupport.Pdf("rules-eight"));

        Assert.Equal(HttpStatusCode.Conflict, same.StatusCode);
        Assert.True((await noFile.ReadJsonAsync()).HasError("file"));
        Assert.True((await badType.ReadJsonAsync()).HasError("file"));
        Assert.True((await longComment.ReadJsonAsync()).HasError("comment"));
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, invisible.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, lockedByOwner.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.Created, byManager.StatusCode);
        Assert.Equal(HttpStatusCode.OK, hold.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozen.StatusCode);
    }

    /// <summary>The list and the comparison use the numbers of the versions.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Compare_SetsTwoVersionsSideBySide()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsVerCompare");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await member.UploadedAsync("Contract", "compare-one");
        using var second = await member.PostVersionAsync(id, "bigger.pdf", DmsDocumentTestSupport.Pdf("compare-two-with-more-text"));

        using var different = await reader.GetAsync($"{Route}/{id}/versions/compare?from=1&to=2");
        var data = (await different.ReadJsonAsync()).GetProperty("data");
        using var identical = await reader.GetAsync($"{Route}/{id}/versions/compare?from=1&to=1");
        var same = (await identical.ReadJsonAsync()).GetProperty("data");
        using var missingNumbers = await reader.GetAsync($"{Route}/{id}/versions/compare");
        using var zero = await reader.GetAsync($"{Route}/{id}/versions/compare?from=0&to=1");
        using var text = await reader.GetAsync($"{Route}/{id}/versions/compare?from=x&to=1");
        using var unknown = await reader.GetAsync($"{Route}/{id}/versions/compare?from=1&to=9");
        using var noDocument = await reader.GetAsync($"{Route}/{Guid.NewGuid()}/versions/compare?from=1&to=2");

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.OK, different.StatusCode);
        Assert.False(data.GetProperty("same_content").GetBoolean());
        Assert.False(data.GetProperty("same_name").GetBoolean());
        Assert.True(data.GetProperty("same_type").GetBoolean());
        Assert.True(data.GetProperty("size_delta").GetInt64() > 0);
        Assert.Equal(1, data.GetProperty("from").GetProperty("version_number").GetInt32());
        Assert.Equal(2, data.GetProperty("to").GetProperty("version_number").GetInt32());
        Assert.True(same.GetProperty("same_content").GetBoolean());
        Assert.True(same.GetProperty("same_name").GetBoolean());
        Assert.Equal(0, same.GetProperty("size_delta").GetInt64());
        var errors = await missingNumbers.ReadJsonAsync();
        Assert.True(errors.HasError("from"));
        Assert.True(errors.HasError("to"));
        Assert.True((await zero.ReadJsonAsync()).HasError("from"));
        Assert.True((await text.ReadJsonAsync()).HasError("from"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noDocument.StatusCode);
    }

    /// <summary>A download returns the decrypted file and is written to the audit ledger; other documents and purged files answer 404.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Download_ReturnsTheDecryptedFile()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsVerDownload");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await member.UploadedAsync("Contract", "download-one");
        var other = await member.UploadedAsync("Other", "download-two");
        var hidden = await factory.SeedDocumentAsync(world.Tenant, "Hidden", confidential: true);
        var version = (await factory.StoredVersionsAsync(id))[0];
        var otherVersion = (await factory.StoredVersionsAsync(other))[0];

        using var download = await reader.GetAsync($"{Route}/{id}/versions/{version.Id}/download");
        var bytes = await download.Content.ReadAsByteArrayAsync();
        using var crossed = await reader.GetAsync($"{Route}/{id}/versions/{otherVersion.Id}/download");
        using var unknown = await reader.GetAsync($"{Route}/{id}/versions/{Guid.NewGuid()}/download");
        using var invisible = await member.GetAsync($"{Route}/{hidden}/versions/{version.Id}/download");
        var actions = await owner.AuditActionsAsync(id);
        await factory.DetachBlobAsync(version.Id);
        using var purged = await reader.GetAsync($"{Route}/{id}/versions/{version.Id}/download");

        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal(DmsDocumentTestSupport.Pdf("download-one"), bytes);
        Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal("download-one.pdf", (download.Content.Headers.ContentDisposition?.FileNameStar ?? download.Content.Headers.ContentDisposition?.FileName)?.Trim('"'));
        Assert.Contains("DMS_VERSION_DOWNLOADED", actions);
        Assert.Equal(HttpStatusCode.NotFound, crossed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, invisible.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, purged.StatusCode);
    }

    /// <summary>A preview is shown inline for safe types only, with headers that stop the browser from running it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Preview_ShowsSafeTypesInline()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsVerPreview");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var pdf = await member.UploadedAsync("Contract", "preview-one");
        var xml = await member.UploadFileAsync("Feed", "feed.xml", Encoding.UTF8.GetBytes("<a/>"));
        var pdfVersion = (await factory.StoredVersionsAsync(pdf))[0];
        var xmlVersion = (await factory.StoredVersionsAsync(xml))[0];

        using var inline = await member.GetAsync($"{Route}/{pdf}/versions/{pdfVersion.Id}/preview");
        using var unsafeType = await member.GetAsync($"{Route}/{xml}/versions/{xmlVersion.Id}/preview");
        using var unknown = await member.GetAsync($"{Route}/{pdf}/versions/{Guid.NewGuid()}/preview");
        var actions = await owner.AuditActionsAsync(pdf);

        Assert.Equal(HttpStatusCode.OK, inline.StatusCode);
        Assert.Equal(DmsDocumentTestSupport.Pdf("preview-one"), await inline.Content.ReadAsByteArrayAsync());
        Assert.StartsWith("inline", inline.Content.Headers.ContentDisposition?.ToString(), StringComparison.Ordinal);
        Assert.Contains("nosniff", inline.Headers.GetValues("X-Content-Type-Options"));
        Assert.Contains("sandbox", inline.Headers.GetValues("Content-Security-Policy").First(), StringComparison.Ordinal);
        Assert.Contains("DMS_VERSION_PREVIEWED", actions);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unsafeType.StatusCode);
        Assert.True((await unsafeType.ReadJsonAsync()).HasError("version_id"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
