// <copyright file="DmsDocumentGovernanceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The legal hold of a document and its links over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsDocumentGovernanceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsDocumentTestSupport.Documents;

    /// <summary>A legal hold freezes the document until it is released.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task LegalHold_FreezesTheDocument()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsGovHold");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.UploadedAsync("Evidence", "hold-one");

        using var placed = await owner.PostAsJsonAsync($"{Route}/{id}/legal-hold", new { reason = " Court order 17 " });
        var data = (await placed.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.StoredDocumentAsync(id);
        using var delete = await owner.DeleteAsync($"{Route}/{id}");
        using var version = await owner.PostVersionAsync(id, "next.pdf", DmsDocumentTestSupport.Pdf("hold-two"));
        using var replaced = await owner.PostAsJsonAsync($"{Route}/{id}/legal-hold", new { reason = "Appeal" });
        using var released = await owner.DeleteAsync($"{Route}/{id}/legal-hold");
        var freed = (await released.ReadJsonAsync()).GetProperty("data");
        using var releasedAgain = await owner.DeleteAsync($"{Route}/{id}/legal-hold");
        var after = await factory.StoredDocumentAsync(id);
        var actions = await owner.AuditActionsAsync(id);

        Assert.Equal(HttpStatusCode.OK, placed.StatusCode);
        Assert.True(data.GetProperty("legal_hold").GetBoolean());
        Assert.Equal("Court order 17", data.GetProperty("legal_hold_reason").GetString());
        Assert.Equal(world.Owner, stored.LegalHoldBy);
        Assert.NotNull(stored.LegalHoldAt);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, delete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, version.StatusCode);
        Assert.Equal("Appeal", (await replaced.ReadJsonAsync()).GetProperty("data").GetProperty("legal_hold_reason").GetString());
        Assert.False(freed.GetProperty("legal_hold").GetBoolean());
        Assert.Equal(JsonValueKind.Null, freed.GetProperty("legal_hold_reason").ValueKind);
        Assert.Equal(HttpStatusCode.OK, releasedAgain.StatusCode);
        Assert.False(after.LegalHold);
        Assert.Null(after.LegalHoldBy);
        Assert.Contains("DMS_LEGAL_HOLD_PLACED", actions);
        Assert.Contains("DMS_LEGAL_HOLD_RELEASED", actions);
    }

    /// <summary>Only managers place and release a hold, and the reason is required.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task LegalHold_IsForManagers()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsGovHoldRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await owner.UploadedAsync("Evidence", "hold-rules");
        using var placed = await owner.PostAsJsonAsync($"{Route}/{id}/legal-hold", new { reason = "Order" });

        using var byMember = await member.PostAsJsonAsync($"{Route}/{id}/legal-hold", new { reason = "Mine" });
        using var byReader = await reader.PostAsJsonAsync($"{Route}/{id}/legal-hold", new { reason = "Mine" });
        using var releaseByMember = await member.DeleteAsync($"{Route}/{id}/legal-hold");
        using var noReason = await owner.PostAsJsonAsync($"{Route}/{id}/legal-hold", new { });
        using var blank = await owner.PostAsJsonAsync($"{Route}/{id}/legal-hold", new { reason = "  " });
        using var tooLong = await owner.PostAsJsonAsync($"{Route}/{id}/legal-hold", new { reason = new string('r', 501) });
        using var number = await owner.PostAsJsonAsync($"{Route}/{id}/legal-hold", new { reason = 5 });
        using var missing = await owner.PostAsJsonAsync($"{Route}/{Guid.NewGuid()}/legal-hold", new { reason = "x" });
        using var releaseMissing = await owner.DeleteAsync($"{Route}/{Guid.NewGuid()}/legal-hold");

        Assert.Equal(HttpStatusCode.OK, placed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, releaseByMember.StatusCode);
        Assert.True((await noReason.ReadJsonAsync()).HasError("reason"));
        Assert.True((await blank.ReadJsonAsync()).HasError("reason"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("reason"));
        Assert.True((await number.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, releaseMissing.StatusCode);
    }

    /// <summary>A document is linked to another record once, the links are listed with their names and can be removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Links_AreAddedListedAndRemoved()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsGovLinks");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await member.UploadedAsync("Contract", "links-one");
        var target = await member.UploadedAsync("Annex", "links-two");

        using var linked = await member.PostAsJsonAsync($"{Route}/{id}/links", new { linkable_type = "document", linkable_id = target });
        var data = (await linked.ReadJsonAsync()).GetProperty("data");
        using var again = await member.PostAsJsonAsync($"{Route}/{id}/links", new { linkable_type = "document", linkable_id = target });
        using var listed = await reader.GetAsync($"{Route}/{id}/links");
        var rows = (await listed.ReadJsonAsync()).GetProperty("data");
        using var shown = await reader.GetAsync($"{Route}/{id}");
        var document = (await shown.ReadJsonAsync()).GetProperty("data");
        var linkId = rows[0].GetProperty("id").GetGuid();
        using var unlink = await member.DeleteAsync($"{Route}/{id}/links/{linkId}");
        using var unlinkAgain = await member.DeleteAsync($"{Route}/{id}/links/{linkId}");
        using var empty = await reader.GetAsync($"{Route}/{id}/links");

        Assert.Equal(HttpStatusCode.Created, linked.StatusCode);
        Assert.Equal(1, data.GetProperty("links").GetArrayLength());
        Assert.Equal("document", data.GetProperty("links")[0].GetProperty("linkable_type").GetString());
        Assert.Equal(target.ToString(), data.GetProperty("links")[0].GetProperty("linkable_id").GetString());
        Assert.Equal("Annex", data.GetProperty("link_labels")[0].GetString());
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
        Assert.Equal(1, rows.GetArrayLength());
        Assert.Equal("Annex", rows[0].GetProperty("label").GetString());
        Assert.True(rows[0].GetProperty("exists").GetBoolean());
        Assert.Equal(1, document.GetProperty("links").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, unlink.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unlinkAgain.StatusCode);
        Assert.Equal(0, (await empty.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    /// <summary>A link needs a known type and an existing record, and respects the rights of the caller.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Links_ApplyTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsGovLinkRules");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await member.UploadedAsync("Contract", "link-rules");
        var hidden = await factory.SeedDocumentAsync(world.Tenant, "Hidden", confidential: true);
        var route = $"{Route}/{id}/links";

        using var badType = await member.PostAsJsonAsync(route, new { linkable_type = "spaceship", linkable_id = id });
        using var unknownRecord = await member.PostAsJsonAsync(route, new { linkable_type = "contact", linkable_id = Guid.NewGuid() });
        using var invoice = await member.PostAsJsonAsync(route, new { linkable_type = "invoice", linkable_id = Guid.NewGuid() });
        using var rfq = await member.PostAsJsonAsync(route, new { linkable_type = "rfq", linkable_id = Guid.NewGuid() });
        using var empty = await member.PostAsJsonAsync(route, new { });
        using var notUuid = await member.PostAsJsonAsync(route, new { linkable_type = "document", linkable_id = "x" });
        using var longType = await member.PostAsJsonAsync(route, new { linkable_type = new string('t', 101), linkable_id = id });
        using var readOnly = await reader.PostAsJsonAsync(route, new { linkable_type = "document", linkable_id = id });
        using var invisible = await member.PostAsJsonAsync($"{Route}/{hidden}/links", new { linkable_type = "document", linkable_id = id });
        using var missing = await member.GetAsync($"{Route}/{Guid.NewGuid()}/links");
        using var removeInvisible = await member.DeleteAsync($"{Route}/{hidden}/links/{Guid.NewGuid()}");

        Assert.True((await badType.ReadJsonAsync()).HasError("linkable_type"));
        Assert.True((await unknownRecord.ReadJsonAsync()).HasError("linkable_id"));
        Assert.True((await invoice.ReadJsonAsync()).HasError("linkable_id"));
        Assert.True((await rfq.ReadJsonAsync()).HasError("linkable_id"));
        var errors = await empty.ReadJsonAsync();
        Assert.True(errors.HasError("linkable_type"));
        Assert.True(errors.HasError("linkable_id"));
        Assert.True((await notUuid.ReadJsonAsync()).HasError("linkable_id"));
        Assert.True((await longType.ReadJsonAsync()).HasError("linkable_type"));
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, invisible.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removeInvisible.StatusCode);
    }

    /// <summary>A scan keeps the record it names, and deleting a document removes its links, OCR jobs and extractions.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Links_FollowTheLifeOfTheDocument()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsGovLife");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var target = await owner.UploadedAsync("Annex", "life-target");
        var before = await factory.CountRowsAsync<DmsDocumentLink>();

        using var form = DmsDocumentTestSupport.Form("scan.png", DmsDocumentTestSupport.Png("life-scan"), ("linkable_type", "document"), ("linkable_id", target.ToString()));
        using var captured = await owner.PostAsync(new Uri(Route + "/capture", UriKind.Relative), form);
        var data = (await captured.ReadJsonAsync()).GetProperty("data");
        var id = data.GetProperty("id").GetGuid();
        using var badForm = DmsDocumentTestSupport.Form("scan.png", DmsDocumentTestSupport.Png("life-bad"), ("linkable_type", "spaceship"), ("linkable_id", target.ToString()));
        using var refused = await owner.PostAsync(new Uri(Route + "/capture", UriKind.Relative), badForm);
        using var ocr = await owner.PostAsync(new Uri($"{Route}/{id}/ocr", UriKind.Relative), content: null);
        using var extraction = await owner.PostAsync(new Uri($"{Route}/{id}/extractions", UriKind.Relative), content: null);
        var linked = await factory.CountRowsAsync<DmsDocumentLink>();
        using var deleted = await owner.DeleteAsync($"{Route}/{id}");
        var after = await factory.CountRowsAsync<DmsDocumentLink>();

        Assert.Equal(HttpStatusCode.Created, captured.StatusCode);
        Assert.Equal(1, data.GetProperty("links").GetArrayLength());
        Assert.Equal("Annex", data.GetProperty("link_labels")[0].GetString());
        Assert.True((await refused.ReadJsonAsync()).HasError("linkable_type"));
        Assert.Equal(HttpStatusCode.OK, ocr.StatusCode);
        Assert.Equal(HttpStatusCode.Created, extraction.StatusCode);
        Assert.Equal(before + 1, linked);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(before, after);
        Assert.Equal(0, await factory.InGlobalScopeAsync(db => db.Set<DmsOcrJob>().IgnoreQueryFilters([QueryFilterNames.Tenant]).CountAsync(j => j.DocumentId == id)));
        Assert.Equal(0, await factory.InGlobalScopeAsync(db => db.Set<DmsExtraction>().IgnoreQueryFilters([QueryFilterNames.Tenant]).CountAsync(e => e.DocumentId == id)));
    }
}
