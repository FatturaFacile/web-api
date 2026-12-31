// <copyright file="DmsDocumentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The documents of the document manager over HTTP: uploads, scans, imports, the list and the single document.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsDocumentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsDocumentTestSupport.Documents;

    /// <summary>An upload becomes a document with a first version kept in the encrypted vault.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_KeepsTheFileInTheVault()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocStore");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var content = DmsDocumentTestSupport.Pdf("store-one");

        using var response = await owner.UploadDocumentAsync("  Supplier contract  ", "store-one", ("comment", "First upload"));
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var id = data.GetProperty("id").GetGuid();
        var version = data.GetProperty("versions")[0];
        var stored = await factory.StoredDocumentAsync(id);
        var versions = await factory.StoredVersionsAsync(id);
        var blobs = await factory.StoredBlobsAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Supplier contract", data.GetProperty("title").GetString());
        Assert.Equal(1, data.GetProperty("current_version").GetInt32());
        Assert.Equal("web", data.GetProperty("source").GetString());
        Assert.Equal("active", data.GetProperty("status").GetString());
        Assert.False(data.GetProperty("is_confidential").GetBoolean());
        Assert.False(data.GetProperty("is_checked_out").GetBoolean());
        Assert.Equal(0, data.GetProperty("tags").GetArrayLength());
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(content)), version.GetProperty("sha256").GetString());
        Assert.Equal("application/pdf", version.GetProperty("mime_type").GetString());
        Assert.Equal(content.Length, version.GetProperty("size_bytes").GetInt32());
        Assert.True(version.GetProperty("in_vault").GetBoolean());
        Assert.False(version.GetProperty("is_attachment_reference").GetBoolean());
        Assert.Equal("First upload", version.GetProperty("comment").GetString());
        Assert.Equal(world.Owner, version.GetProperty("uploaded_by").GetGuid());
        Assert.Equal(data.GetProperty("latest_version").GetProperty("id").GetGuid(), version.GetProperty("id").GetGuid());
        Assert.Equal(1, stored.CurrentVersion);
        Assert.Contains("supplier contract", stored.SearchText, StringComparison.Ordinal);
        var row = Assert.Single(versions);
        var blob = Assert.Single(blobs);
        Assert.Equal(blob.Id, row.BlobId);
        Assert.Equal(DmsBlob.AesGcm, blob.Algorithm);
        Assert.True(blob.EncryptedSizeBytes > content.Length);
    }

    /// <summary>The upload checks the title, the file and the roles; a duplicate needs the explicit flag.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_ChecksTheRequestAndRefusesDuplicates()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocStoreRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var first = await owner.UploadDocumentAsync("Original", "dup-source");

        using var duplicate = await owner.UploadDocumentAsync("Copy", "dup-source");
        using var allowed = await owner.UploadDocumentAsync("Copy", "dup-source", ("allow_duplicate", "true"));
        using var noFile = await owner.PostAsync(new Uri(Route, UriKind.Relative), DmsDocumentTestSupport.Form("x.pdf", null, ("title", "No file")));
        using var noTitle = await owner.PostAsync(new Uri(Route, UriKind.Relative), DmsDocumentTestSupport.Form("a.pdf", DmsDocumentTestSupport.Pdf("no-title")));
        using var wrongType = await owner.PostAsync(new Uri(Route, UriKind.Relative), DmsDocumentTestSupport.Form("a.exe", DmsDocumentTestSupport.Pdf("exe"), ("title", "Exe")));
        using var wrongContent = await owner.PostAsync(new Uri(Route, UriKind.Relative), DmsDocumentTestSupport.Form("a.pdf", [1, 2, 3], ("title", "Fake pdf")));
        using var longTitle = await owner.UploadDocumentAsync(new string('t', 256), "long-title", ("comment", new string('c', 501)));
        using var badFlag = await owner.UploadDocumentAsync("Flag", "bad-flag", ("allow_duplicate", "maybe"));
        using var readOnly = await reader.UploadDocumentAsync("Reader", "reader-upload");
        using var unauthorized = await anonymous.PostAsync(new Uri(Route, UriKind.Relative), DmsDocumentTestSupport.Form("a.pdf", DmsDocumentTestSupport.Pdf("anon"), ("title", "Anon")));
        using var classify = await member.UploadDocumentAsync("Secret", "member-classify", ("is_confidential", "true"));
        using var plain = await member.UploadDocumentAsync("Plain", "member-plain");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFile.StatusCode);
        Assert.True((await noFile.ReadJsonAsync()).HasError("file"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTitle.StatusCode);
        Assert.True((await noTitle.ReadJsonAsync()).HasError("title"));
        Assert.True((await wrongType.ReadJsonAsync()).HasError("file"));
        Assert.True((await wrongContent.ReadJsonAsync()).HasError("file"));
        var longErrors = await longTitle.ReadJsonAsync();
        Assert.True(longErrors.HasError("title"));
        Assert.True(longErrors.HasError("comment"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFlag.StatusCode);
        Assert.True((await badFlag.ReadJsonAsync()).HasError("allow_duplicate"));
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, classify.StatusCode);
        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        Assert.Equal(3, (await factory.StoredBlobsAsync(world.Tenant)).Count);
    }

    /// <summary>The storage quota stops an upload that would not fit and counts the files already stored.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_StopsAtTheQuota()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocQuota");
        await factory.SetQuotaAsync(world.Tenant, DmsDocumentTestSupport.Pdf("quota-one").Length + 10);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var fits = await owner.UploadDocumentAsync("Fits", "quota-one");
        using var full = await owner.UploadDocumentAsync("Full", "quota-two");

        Assert.Equal(HttpStatusCode.Created, fits.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, full.StatusCode);
        Assert.True((await full.ReadJsonAsync()).HasError("file"));
        Assert.Single(await factory.StoredBlobsAsync(world.Tenant));
    }

    /// <summary>Only a role that sees confidential documents classifies them, and the others cannot see them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_Classifies_ForTheRolesThatMay()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocConfidential");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var secret = await owner.UploadDocumentAsync("Payroll", "secret-one", ("is_confidential", "true"));
        var id = (await secret.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
        using var memberShow = await member.GetAsync($"{Route}/{id}");
        using var memberList = await member.GetAsync(Route);
        using var ownerShow = await owner.GetAsync($"{Route}/{id}");

        Assert.Equal(HttpStatusCode.Created, secret.StatusCode);
        Assert.True((await factory.StoredDocumentAsync(id)).IsConfidential);
        Assert.Equal(HttpStatusCode.NotFound, memberShow.StatusCode);
        Assert.DoesNotContain(id, (await memberList.ReadJsonAsync()).DmsIds());
        Assert.Equal(HttpStatusCode.OK, ownerShow.StatusCode);
    }

    /// <summary>A scan becomes a document with the corrections of the device.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Capture_KeepsTheCorrections()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocCapture");
        var folder = await factory.SeedFolderAsync(world.Tenant, "Scans");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var annex = await factory.SeedDocumentAsync(world.Tenant, "Annex");
        var tag = await factory.SeedTagAsync(world.Tenant, "Receipts");
        using var form = DmsDocumentTestSupport.Form(
            "page.png",
            DmsDocumentTestSupport.Png("capture-one"),
            ("title", "Receipt"),
            ("document_type", "receipt"),
            ("folder_id", folder.ToString()),
            ("capture[rotation]", "90"),
            ("capture[deskew_angle]", "-2.5"),
            ("capture[auto_enhance]", "true"),
            ("capture[client_corrected]", "false"),
            ("capture[device]", "Pixel 9"),
            ("capture[app_version]", "1.4.0"),
            ("capture[captured_at]", "2026-12-01T10:00:00Z"),
            ("capture[corners][0][x]", "0"),
            ("capture[corners][0][y]", "0"),
            ("capture[corners][1][x]", "100"),
            ("capture[corners][1][y]", "0"),
            ("capture[corners][2][x]", "100"),
            ("capture[corners][2][y]", "150"),
            ("capture[corners][3][x]", "0"),
            ("capture[corners][3][y]", "150"),
            ("tag_ids[]", tag.ToString()),
            ("linkable_type", "document"),
            ("linkable_id", annex.ToString()));

        using var response = await owner.PostAsync(new Uri(Route + "/capture", UriKind.Relative), form);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var version = data.GetProperty("versions")[0];
        var metadata = version.GetProperty("capture_metadata");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("capture", data.GetProperty("source").GetString());
        Assert.Equal("receipt", data.GetProperty("document_type").GetString());
        Assert.Equal(["Receipts"], data.GetProperty("tags").EnumerateArray().Select(t => t.GetProperty("name").GetString()));
        Assert.Equal("Scans", data.GetProperty("folder_name").GetString());
        Assert.Equal("image/png", version.GetProperty("mime_type").GetString());
        Assert.Equal("capture", version.GetProperty("source").GetString());
        Assert.Equal(90, metadata.GetProperty("rotation").GetInt32());
        Assert.Equal(-2.5m, metadata.GetProperty("deskew_angle").GetDecimal());
        Assert.True(metadata.GetProperty("auto_enhance").GetBoolean());
        Assert.False(metadata.GetProperty("client_corrected").GetBoolean());
        Assert.Equal("Pixel 9", metadata.GetProperty("device").GetString());
        Assert.Equal(4, metadata.GetProperty("corners").GetArrayLength());
        Assert.Equal(150, metadata.GetProperty("corners")[2].GetProperty("y").GetInt32());
    }

    /// <summary>A scan without details is named after the time and may be confidential; the device settings are checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Capture_ChecksTheRequest()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocCaptureRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var capture = new Uri(Route + "/capture", UriKind.Relative);
        using var plain = await owner.PostAsync(capture, DmsDocumentTestSupport.Form("a.png", DmsDocumentTestSupport.Png("plain")));
        using var again = await owner.PostAsync(capture, DmsDocumentTestSupport.Form("a.png", DmsDocumentTestSupport.Png("plain")));
        using var allowed = await owner.PostAsync(capture, DmsDocumentTestSupport.Form("a.png", DmsDocumentTestSupport.Png("plain"), ("allow_duplicate", "1")));
        using var secret = await owner.PostAsync(capture, DmsDocumentTestSupport.Form("a.png", DmsDocumentTestSupport.Png("secret"), ("is_confidential", "true")));
        using var memberSecret = await member.PostAsync(capture, DmsDocumentTestSupport.Form("a.png", DmsDocumentTestSupport.Png("member-secret"), ("is_confidential", "false")));
        using var noFile = await owner.PostAsync(capture, DmsDocumentTestSupport.Form("a.png", null));
        using var pdf = await owner.PostAsync(capture, DmsDocumentTestSupport.Form("a.pdf", DmsDocumentTestSupport.Pdf("pdf")));
        using var badFolder = await owner.PostAsync(capture, DmsDocumentTestSupport.Form("a.png", DmsDocumentTestSupport.Png("folder"), ("folder_id", Guid.NewGuid().ToString())));
        using var badSettings = await owner.PostAsync(
            capture,
            DmsDocumentTestSupport.Form(
                "a.png",
                DmsDocumentTestSupport.Png("settings"),
                ("capture[rotation]", "45"),
                ("capture[deskew_angle]", "60"),
                ("capture[corners][0][x]", "-1"),
                ("capture[corners][0][y]", "1"),
                ("capture[device]", new string('d', 121)),
                ("capture[app_version]", new string('v', 41)),
                ("title", new string('t', 256)),
                ("document_type", new string('k', 101)),
                ("tag_ids[]", "not-a-uuid"),
                ("linkable_type", "invoice")));
        using var linkId = await owner.PostAsync(capture, DmsDocumentTestSupport.Form("a.png", DmsDocumentTestSupport.Png("link"), ("linkable_id", Guid.NewGuid().ToString())));
        using var cornerCount = await owner.PostAsync(capture, DmsDocumentTestSupport.Form("a.png", DmsDocumentTestSupport.Png("corners"), ("capture[corners][0][x]", "1"), ("capture[corners][0][y]", "1")));
        using var missingY = await owner.PostAsync(
            capture,
            DmsDocumentTestSupport.Form(
                "a.png",
                DmsDocumentTestSupport.Png("missing-y"),
                ("capture[corners][0][x]", "1"),
                ("capture[corners][1][x]", "1"),
                ("capture[corners][2][x]", "1"),
                ("capture[corners][3][x]", "1")));
        using var emptyCapture = await owner.PostAsync(capture, DmsDocumentTestSupport.Form("a.png", DmsDocumentTestSupport.Png("empty-capture"), ("capture", "text")));

        var title = (await plain.ReadJsonAsync()).GetProperty("data").GetProperty("title").GetString();
        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        Assert.StartsWith("Scan 20", title, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Created, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.Created, secret.StatusCode);
        Assert.True((await secret.ReadJsonAsync()).GetProperty("data").GetProperty("is_confidential").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, memberSecret.StatusCode);
        Assert.True((await noFile.ReadJsonAsync()).HasError("file"));
        Assert.True((await pdf.ReadJsonAsync()).HasError("file"));
        Assert.True((await badFolder.ReadJsonAsync()).HasError("folder_id"));
        var errors = await badSettings.ReadJsonAsync();
        foreach (var key in new[] { "capture.rotation", "capture.deskew_angle", "capture.corners", "capture.corners.0.x", "capture.device", "capture.app_version", "title", "document_type", "tag_ids.0", "linkable_id" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.True((await linkId.ReadJsonAsync()).HasError("linkable_type"));
        Assert.True((await cornerCount.ReadJsonAsync()).HasError("capture.corners"));
        Assert.True((await missingY.ReadJsonAsync()).HasError("capture.corners.0.y"));
        Assert.True((await emptyCapture.ReadJsonAsync()).HasError("capture"));
    }

    /// <summary>A folder closed to the role cannot receive a scan.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Capture_RefusesAFolderClosedToTheRole()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocCaptureFolder");
        var closed = await factory.SeedFolderAsync(world.Tenant, "HR only", parent: null, "hr");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var capture = new Uri(Route + "/capture", UriKind.Relative);

        using var refused = await member.PostAsync(capture, DmsDocumentTestSupport.Form("a.png", DmsDocumentTestSupport.Png("closed"), ("folder_id", closed.ToString())));
        using var manager = await owner.PostAsync(capture, DmsDocumentTestSupport.Form("a.png", DmsDocumentTestSupport.Png("closed-owner"), ("folder_id", closed.ToString())));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.True((await refused.ReadJsonAsync()).HasError("folder_id"));
        Assert.Equal(HttpStatusCode.Created, manager.StatusCode);
    }

    /// <summary>Documents with the same current content are grouped, and each role only sees the groups of its own documents.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Duplicates_GroupTheSameContent()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocDuplicates");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var first = await owner.UploadedAsync("First", "same-content");
        using var second = await owner.UploadDocumentAsync("Second", "same-content", ("allow_duplicate", "true"));
        using var third = await owner.UploadDocumentAsync("Third", "same-content", ("allow_duplicate", "true"), ("is_confidential", "true"));
        _ = await owner.UploadedAsync("Unique", "other-content");

        using var ownerResponse = await owner.GetAsync(Route + "/duplicates");
        using var memberResponse = await member.GetAsync(Route + "/duplicates");
        var group = Assert.Single((await ownerResponse.ReadJsonAsync()).GetProperty("data").EnumerateArray());

        Assert.Equal(3, group.GetProperty("count").GetInt32());
        Assert.Equal(first, group.GetProperty("documents")[0].GetProperty("id").GetGuid());
        Assert.Equal(2, Assert.Single((await memberResponse.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("count").GetInt32());
    }

    /// <summary>Importing an attachment that does not exist fails, and the id is checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ImportAttachment_ChecksTheAttachment()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocImport");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        const string route = Route + "/import-attachment";

        using var missing = await owner.PostAsJsonAsync(route, new { attachment_id = Guid.NewGuid() });
        using var noId = await owner.PostAsJsonAsync(route, new { folder_id = Guid.NewGuid() });
        using var badType = await owner.PostAsJsonAsync(route, new { attachment_id = 12 });
        using var emptyFolder = await owner.PostAsJsonAsync(route, new { attachment_id = Guid.NewGuid(), folder_id = Guid.Empty });
        using var readOnly = await reader.PostAsJsonAsync(route, new { attachment_id = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noId.StatusCode);
        Assert.True((await noId.ReadJsonAsync()).HasError("attachment_id"));
        Assert.True((await badType.ReadJsonAsync()).HasError("attachment_id"));
        Assert.True((await emptyFolder.ReadJsonAsync()).HasError("folder_id"));
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    /// <summary>The list is filtered, paged and limited to the documents the role may see.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Index_FiltersAndPages()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocIndex");
        var folder = await factory.SeedFolderAsync(world.Tenant, "Invoices");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var alpha = await owner.UploadedAsync("Alpha report", "index-alpha");
        var beta = await owner.UploadedAsync("Beta invoice", "index-beta");
        var gamma = await owner.UploadedAsync("Gamma memo", "index-gamma");
        var secret = await owner.UploadedAsync("Delta secret", "index-delta");
        await factory.ChangeDocumentAsync(beta, d =>
        {
            d.FolderId = folder;
            d.DocumentType = "invoice";
            d.MetadataJson = /*lang=json,strict*/ "{\"client\":\"acme\",\"year\":\"2026\"}";
        });
        await factory.ChangeDocumentAsync(gamma, d =>
        {
            d.Status = "archived";
            d.CheckedOutBy = world.Owner;
            d.CheckedOutAt = DateTime.UtcNow;
            d.LockExpiresAt = DateTime.UtcNow.AddHours(1);
        });
        await factory.ChangeDocumentAsync(secret, d => d.IsConfidential = true);

        static async Task<IReadOnlyList<Guid>> Ids(HttpClient client, string query)
        {
            using var response = await client.GetAsync(Route + query);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).DmsIds();
        }

        var all = await Ids(owner, string.Empty);
        var byText = await Ids(owner, "?q=INVOICE");
        var byFile = await Ids(owner, "?q=index-alpha");
        var byFolder = await Ids(owner, $"?folder_id={folder}");
        var byType = await Ids(owner, "?document_type=invoice");
        var byStatus = await Ids(owner, "?status=archived");
        var checkedOut = await Ids(owner, "?checked_out=true");
        var notCheckedOut = await Ids(owner, "?checked_out=0");
        var byKey = await Ids(owner, "?metadata_key=client");
        var byValue = await Ids(owner, "?metadata_key=client&metadata_value=acme");
        var otherValue = await Ids(owner, "?metadata_key=client&metadata_value=zeta");
        var memberAll = await Ids(member, string.Empty);
        using var paged = await owner.GetAsync(Route + "?per_page=2&page=2&sort_by=title&sort_dir=asc");
        var pagedBody = await paged.ReadJsonAsync();

        Assert.Equal(4, all.Count);
        Assert.Equal([beta], byText);
        Assert.Equal([alpha], byFile);
        Assert.Equal([beta], byFolder);
        Assert.Equal([beta], byType);
        Assert.Equal([gamma], byStatus);
        Assert.Equal([gamma], checkedOut);
        Assert.Equal(3, notCheckedOut.Count);
        Assert.DoesNotContain(gamma, notCheckedOut);
        Assert.Equal([beta], byKey);
        Assert.Equal([beta], byValue);
        Assert.Empty(otherValue);
        Assert.Equal(3, memberAll.Count);
        Assert.DoesNotContain(secret, memberAll);
        Assert.Equal(2, pagedBody.GetProperty("data").GetArrayLength());
        Assert.Equal("Delta secret", pagedBody.GetProperty("data")[0].GetProperty("title").GetString());
        Assert.Equal("Invoices", (await (await owner.GetAsync(Route + $"?folder_id={folder}")).ReadJsonAsync()).GetProperty("data")[0].GetProperty("folder_name").GetString());
    }

    /// <summary>An expired lock does not count as checked out in the list.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Index_IgnoresExpiredLocks()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocIndexLocks");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.UploadedAsync("Locked once", "index-locks");
        await factory.ChangeDocumentAsync(id, d =>
        {
            d.CheckedOutBy = world.Owner;
            d.LockExpiresAt = DateTime.UtcNow.AddMinutes(-5);
        });

        using var open = await owner.GetAsync(Route + "?checked_out=false");
        using var locked = await owner.GetAsync(Route + "?checked_out=true");
        using var show = await owner.GetAsync($"{Route}/{id}");

        Assert.Contains(id, (await open.ReadJsonAsync()).DmsIds());
        Assert.Empty((await locked.ReadJsonAsync()).DmsIds());
        Assert.False((await show.ReadJsonAsync()).GetProperty("data").GetProperty("is_checked_out").GetBoolean());
    }

    /// <summary>The list checks its filters.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Index_ChecksTheFilters()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocIndexRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await owner.GetAsync(Route + $"?status=bogus&checked_out=maybe&folder_id={Guid.Empty}&metadata_value=x");
        using var unauthorized = await anonymous.GetAsync(Route);
        var errors = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var key in new[] { "status", "checked_out", "folder_id", "metadata_key" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The single document lists its versions and hides what the role cannot see.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_ReturnsTheDocument()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocShow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var id = await owner.UploadedAsync("Shown", "show-one");
        var hidden = await factory.SeedDocumentAsync(world.Tenant, "Admins only", confidential: false, folder: null, "admin");
        var empty = await factory.SeedDocumentAsync(world.Tenant, "Without file");
        await factory.ChangeDocumentAsync(id, d => d.MetadataJson = "not json");

        using var shown = await member.GetAsync($"{Route}/{id}");
        using var hiddenResponse = await member.GetAsync($"{Route}/{hidden}");
        using var missing = await owner.GetAsync($"{Route}/{Guid.NewGuid()}");
        using var withoutFile = await owner.GetAsync($"{Route}/{empty}");
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        var noFile = (await withoutFile.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Single(data.GetProperty("versions").EnumerateArray());
        Assert.Empty(data.GetProperty("metadata").EnumerateObject());
        Assert.Equal(HttpStatusCode.NotFound, hiddenResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, noFile.GetProperty("latest_version").ValueKind);
        Assert.Equal(0, noFile.GetProperty("current_version").GetInt32());
    }

    /// <summary>The title, the status and the classification can change; nothing else does.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_ChangesTheSentFields()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocUpdate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await owner.UploadedAsync("Old title", "update-one");
        var route = $"{Route}/{id}";

        using var title = await owner.PutAsJsonAsync(route, new { title = "  New title " });
        using var status = await owner.PutAsJsonAsync(route, new { status = "archived" });
        using var classify = await owner.PutAsJsonAsync(route, new { is_confidential = true });
        using var nothing = await owner.PutAsJsonAsync(route, new { });
        using var memberClassify = await member.PutAsJsonAsync(route, new { is_confidential = false });
        using var badStatus = await owner.PutAsJsonAsync(route, new { status = "deleted" });
        using var nullStatus = await owner.PutAsJsonAsync(route, new { status = (string?)null });
        using var blankTitle = await owner.PutAsJsonAsync(route, new { title = " " });
        using var longTitle = await owner.PutAsJsonAsync(route, new { title = new string('t', 256) });
        using var badFlag = await owner.PutAsJsonAsync(route, new { is_confidential = "maybe" });
        using var readOnly = await reader.PutAsJsonAsync(route, new { title = "x" });
        using var missing = await owner.PutAsJsonAsync($"{Route}/{Guid.NewGuid()}", new { title = "x" });
        var stored = await factory.StoredDocumentAsync(id);

        Assert.Equal("New title", (await title.ReadJsonAsync()).GetProperty("data").GetProperty("title").GetString());
        Assert.Equal("archived", (await status.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.True((await classify.ReadJsonAsync()).GetProperty("data").GetProperty("is_confidential").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, nothing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, memberClassify.StatusCode);
        Assert.True((await badStatus.ReadJsonAsync()).HasError("status"));
        Assert.True((await nullStatus.ReadJsonAsync()).HasError("status"));
        Assert.True((await blankTitle.ReadJsonAsync()).HasError("title"));
        Assert.True((await longTitle.ReadJsonAsync()).HasError("title"));
        Assert.True((await badFlag.ReadJsonAsync()).HasError("is_confidential"));
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("New title", stored.Title);
        Assert.StartsWith("new title ", stored.SearchText, StringComparison.Ordinal);
        Assert.Contains("update-one.pdf", stored.SearchText, StringComparison.Ordinal);
    }

    /// <summary>A role that may classify documents can open a confidential document again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_LetsAClassifierDeclassify()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocDeclassify");
        var (_, accountantEmail) = await factory.AddMemberAsync(world.Tenant, "acc", TenantRoles.Accountant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var accountant = await factory.CreateBearerClientAsync(accountantEmail);
        var id = await owner.UploadedAsync("Private", "declassify-one");
        await factory.ChangeDocumentAsync(id, d => d.IsConfidential = true);

        using var response = await accountant.PutAsJsonAsync($"{Route}/{id}", new { is_confidential = false });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False((await factory.StoredDocumentAsync(id)).IsConfidential);
    }

    /// <summary>A document is deleted with its versions unless a legal hold, a retention period or another user's lock prevents it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Destroy_DeletesUnlessProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDocDestroy");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var plain = await owner.UploadedAsync("Plain", "destroy-plain");
        var held = await owner.UploadedAsync("Held", "destroy-held");
        var retained = await owner.UploadedAsync("Retained", "destroy-retained");
        var locked = await owner.UploadedAsync("Locked", "destroy-locked");
        var expired = await owner.UploadedAsync("Expired", "destroy-expired");
        await factory.ChangeDocumentAsync(held, d => d.LegalHold = true);
        await factory.ChangeDocumentAsync(retained, d => d.RetentionUntil = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)));
        await factory.ChangeDocumentAsync(locked, d =>
        {
            d.CheckedOutBy = world.Owner;
            d.LockExpiresAt = DateTime.UtcNow.AddHours(1);
        });
        await factory.ChangeDocumentAsync(expired, d =>
        {
            d.CheckedOutBy = world.Owner;
            d.LockExpiresAt = DateTime.UtcNow.AddHours(-1);
            d.RetentionUntil = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1));
        });

        using var readOnly = await reader.DeleteAsync($"{Route}/{plain}");
        using var deleted = await owner.DeleteAsync($"{Route}/{plain}");
        using var again = await owner.GetAsync($"{Route}/{plain}");
        using var legalHold = await owner.DeleteAsync($"{Route}/{held}");
        using var retention = await owner.DeleteAsync($"{Route}/{retained}");
        using var byMember = await member.DeleteAsync($"{Route}/{locked}");
        using var byManager = await owner.DeleteAsync($"{Route}/{locked}");
        using var afterExpiry = await member.DeleteAsync($"{Route}/{expired}");
        using var missing = await owner.DeleteAsync($"{Route}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Empty(await factory.StoredVersionsAsync(plain));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, legalHold.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, retention.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.OK, byManager.StatusCode);
        Assert.Equal(HttpStatusCode.OK, afterExpiry.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Single(await factory.StoredVersionsAsync(held));
    }
}
