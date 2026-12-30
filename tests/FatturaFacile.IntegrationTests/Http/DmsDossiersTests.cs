// <copyright file="DmsDossiersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The dossiers of the document manager over HTTP: the types, the documents, the uploads and the summary.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsDossiersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsDossierTestSupport.Dossiers;

    /// <summary>The dossier types are the types of record a document can be linked to.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Types_ListTheLinkTargets()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDossierTypes");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var response = await reader.GetAsync(Route);
        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["contact", "document", "invoice", "rfq"], rows.Select(r => r.GetProperty("type").GetString()));
        Assert.Equal("dms.dossier_type.contact", rows[0].GetProperty("label_key").GetString());
    }

    /// <summary>Files are linked to the record, repeated files are reported, and the list and the summary follow what the caller may see.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Upload_FilesTheDocumentsInTheDossier()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDossierUpload");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var contact = await factory.SeedContactAsync(world.Tenant, "Dossier Customer");
        var folder = await factory.SeedFolderAsync(world.Tenant, "Dossier folder");
        var invoice = DmsDocumentTestSupport.Pdf("dossier-invoice");
        var note = Encoding.UTF8.GetBytes("dossier note");
        (string Name, byte[] Content)[] files = [("invoice.pdf", invoice), ("note.txt", note)];

        using var first = await member.PostDossierAsync("contact", contact, files, ("document_type", "invoice"), ("folder_id", folder.ToString("D")), ("comment", "first"));
        using var again = await member.PostDossierAsync("contact", contact, files);
        using var forced = await member.PostDossierAsync("contact", contact, files, ("allow_duplicate", "true"));
        using var secret = await owner.PostDossierAsync("contact", contact, [("secret.txt", Encoding.UTF8.GetBytes("dossier secret"))], ("is_confidential", "true"));
        var created = (await first.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var repeated = (await again.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var yesterday = today.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var tomorrow = today.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(["invoice", "note"], created.Select(c => c.GetProperty("document").GetProperty("title").GetString()));
        Assert.All(created, c => Assert.Equal("created", c.GetProperty("status").GetString()));
        var document = created[0].GetProperty("document");
        Assert.Equal("invoice", document.GetProperty("document_type").GetString());
        Assert.Equal(folder, document.GetProperty("folder_id").GetGuid());
        Assert.Equal("contact", document.GetProperty("links")[0].GetProperty("linkable_type").GetString());
        Assert.Equal("Dossier Customer", document.GetProperty("link_labels")[0].GetString());
        Assert.Equal("first", document.GetProperty("versions")[0].GetProperty("comment").GetString());
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
        Assert.All(repeated, r => Assert.Equal("duplicate", r.GetProperty("status").GetString()));
        Assert.All(repeated, r => Assert.Equal(JsonValueKind.Null, r.GetProperty("document").ValueKind));
        Assert.Equal(HttpStatusCode.Created, forced.StatusCode);
        Assert.Equal(HttpStatusCode.Created, secret.StatusCode);

        var memberList = await ListAsync(member, $"{Route}/contact/{contact}/documents");
        var ownerList = await ListAsync(owner, $"{Route}/contact/{contact}/documents");
        Assert.Equal(4, memberList.Count);
        Assert.Equal(5, ownerList.Count);
        // The read-only accountant does not see confidential documents
        Assert.Equal(4, (await ListAsync(reader, $"{Route}/contact/{contact}/documents")).Count);
        Assert.Equal(3, (await ListAsync(owner, $"{Route}/contact/{contact}/documents?q=invoice")).Count);
        Assert.Equal(5, (await ListAsync(owner, $"{Route}/contact/{contact}/documents?source=web")).Count);
        Assert.Empty(await ListAsync(owner, $"{Route}/contact/{contact}/documents?source=capture"));
        Assert.Equal(2, (await ListAsync(owner, $"{Route}/contact/{contact}/documents?document_type=invoice")).Count);
        Assert.Equal(2, (await ListAsync(owner, $"{Route}/contact/{contact}/documents?folder_id={folder}")).Count);
        Assert.Single(await ListAsync(owner, $"{Route}/contact/{contact}/documents?confidential=true"));
        Assert.Equal(4, (await ListAsync(owner, $"{Route}/contact/{contact}/documents?confidential=false")).Count);
        Assert.Equal(5, (await ListAsync(owner, $"{Route}/contact/{contact}/documents?date_from={yesterday}&date_to={tomorrow}")).Count);
        Assert.Empty(await ListAsync(owner, $"{Route}/contact/{contact}/documents?date_from={tomorrow}"));
        Assert.Empty(await ListAsync(owner, $"{Route}/contact/{contact}/documents?date_to={yesterday}"));

        using var memberSummary = await member.GetAsync($"{Route}/contact/{contact}/summary");
        using var ownerSummary = await owner.GetAsync($"{Route}/contact/{contact}/summary");
        var seen = (await memberSummary.ReadJsonAsync()).GetProperty("data");
        var all = (await ownerSummary.ReadJsonAsync()).GetProperty("data");
        var invoiceSize = invoice.Length;
        var noteSize = note.Length;

        Assert.Equal("contact", seen.GetProperty("type").GetString());
        Assert.Equal(contact, seen.GetProperty("id").GetGuid());
        Assert.Equal("Dossier Customer", seen.GetProperty("label").GetString());
        Assert.Equal(4, seen.GetProperty("document_count").GetInt32());
        Assert.Equal(0, seen.GetProperty("confidential_count").GetInt32());
        Assert.Equal(2 * (invoiceSize + noteSize), seen.GetProperty("total_size_bytes").GetInt64());
        Assert.NotEqual(JsonValueKind.Null, seen.GetProperty("last_document_at").ValueKind);
        var byType = seen.GetProperty("by_type").EnumerateArray().ToList();
        Assert.Equal(2, byType.Count);
        Assert.Equal(JsonValueKind.Null, byType[0].GetProperty("document_type").ValueKind);
        Assert.Equal(2, byType[0].GetProperty("count").GetInt32());
        Assert.Equal("invoice", byType[1].GetProperty("document_type").GetString());
        Assert.Equal(5, all.GetProperty("document_count").GetInt32());
        Assert.Equal(1, all.GetProperty("confidential_count").GetInt32());
    }

    /// <summary>An empty dossier is counted as empty.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Summary_OfAnEmptyDossierIsEmpty()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDossierEmpty");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var contact = await factory.SeedContactAsync(world.Tenant, "Empty Customer");

        using var response = await reader.GetAsync($"{Route}/contact/{contact}/summary");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, data.GetProperty("document_count").GetInt32());
        Assert.Equal(0, data.GetProperty("total_size_bytes").GetInt64());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("last_document_at").ValueKind);
        Assert.Empty(data.GetProperty("by_type").EnumerateArray());
    }

    /// <summary>The rules of the dossier routes: the record must exist, the rights are checked, and the files and filters are validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dossiers_ApplyTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDossierRules");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var contact = await factory.SeedContactAsync(world.Tenant, "Rules Customer");
        var foreign = await factory.SeedContactAsync(world.Foreign, "Foreign Customer");
        var pdf = DmsDocumentTestSupport.Pdf("dossier-rules");
        var unknown = Guid.NewGuid();

        using var badType = await member.GetAsync($"{Route}/banana/{contact}/documents");
        using var badTypeSummary = await member.GetAsync($"{Route}/banana/{contact}/summary");
        using var badTypeUpload = await member.PostDossierAsync("banana", contact, [("a.pdf", pdf)]);
        using var missing = await member.GetAsync($"{Route}/contact/{unknown}/documents");
        using var missingSummary = await member.GetAsync($"{Route}/contact/{unknown}/summary");
        using var missingUpload = await member.PostDossierAsync("contact", unknown, [("a.pdf", pdf)]);
        using var foreignList = await member.GetAsync($"{Route}/contact/{foreign}/documents");
        using var readOnly = await reader.PostDossierAsync("contact", contact, [("a.pdf", pdf)]);
        using var noFiles = await member.PostDossierAsync("contact", contact, []);
        using var tooMany = await member.PostDossierAsync("contact", contact, Enumerable.Range(0, 21).Select(i => ("f" + i.ToString(CultureInfo.InvariantCulture) + ".pdf", DmsDocumentTestSupport.Pdf("many-" + i.ToString(CultureInfo.InvariantCulture)))));
        using var badFile = await member.PostDossierAsync("contact", contact, [("a.exe", pdf)]);
        using var classified = await member.PostDossierAsync("contact", contact, [("a.pdf", pdf)], ("is_confidential", "true"));
        using var badFolder = await member.PostDossierAsync("contact", contact, [("a.pdf", pdf)], ("folder_id", Guid.NewGuid().ToString("D")));
        using var badSource = await member.GetAsync($"{Route}/contact/{contact}/documents?source=bogus");
        using var badFlag = await member.GetAsync($"{Route}/contact/{contact}/documents?confidential=maybe");
        using var badPeriod = await member.GetAsync($"{Route}/contact/{contact}/documents?date_from=2026-02-01&date_to=2026-01-01");
        using var badDate = await member.GetAsync($"{Route}/contact/{contact}/documents?date_from=yesterday");
        using var badId = await member.GetAsync($"{Route}/contact/{contact}/documents?folder_id=nope");

        Assert.Equal(HttpStatusCode.NotFound, badType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, badTypeSummary.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, badTypeUpload.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingSummary.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingUpload.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFiles.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFile.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, classified.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFolder.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSource.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFlag.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPeriod.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badId.StatusCode);
    }

    /// <summary>A full storage quota stops the whole upload before anything is stored.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Upload_RespectsTheQuota()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDossierQuota");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var contact = await factory.SeedContactAsync(world.Tenant, "Quota Customer");
        await factory.SetQuotaAsync(world.Tenant, 1);

        using var response = await member.PostDossierAsync("contact", contact, [("a.pdf", DmsDocumentTestSupport.Pdf("dossier-quota"))]);
        using var summary = await member.GetAsync($"{Route}/contact/{contact}/summary");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(0, (await summary.ReadJsonAsync()).GetProperty("data").GetProperty("document_count").GetInt32());
    }

    private static async Task<List<JsonElement>> ListAsync(HttpClient client, string url)
    {
        using var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray()];
    }
}
