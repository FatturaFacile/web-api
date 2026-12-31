// <copyright file="DmsDocumentLifecycleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The life of a document over HTTP: approval requests, the audit trail and the check-out.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsDocumentLifecycleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsDocumentTestSupport.Documents;

    /// <summary>A request starts on the current version, at the first step of the route, and only one can wait at a time.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task RequestApproval_StartsTheRoute()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsLifeApproval");
        var template = await factory.SeedTemplateAsync(world.Tenant, "Two steps", true, (DmsApproverTypes.Role, null, "admin"), (DmsApproverTypes.Role, null, "admin"));
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var id = await member.UploadedAsync("Contract", "approval-one");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);

        using var created = await member.PostAsJsonAsync($"{Route}/{id}/approval-requests", new { template_id = template, note = "Please check" });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        using var second = await member.PostAsJsonAsync($"{Route}/{id}/approval-requests", new { template_id = template });
        var versionId = (await factory.StoredVersionsAsync(id))[0].Id;
        var stored = await factory.RequestAsync(data.GetProperty("id").GetGuid());

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("pending", data.GetProperty("status").GetString());
        Assert.Equal(1, data.GetProperty("current_step").GetInt32());
        Assert.Equal(2, data.GetProperty("total_steps").GetInt32());
        Assert.Equal("Two steps", data.GetProperty("template_name").GetString());
        Assert.Equal("Contract", data.GetProperty("document_title").GetString());
        Assert.Equal("Please check", data.GetProperty("note").GetString());
        Assert.Equal(versionId, data.GetProperty("document_version_id").GetGuid());
        Assert.Equal(0, data.GetProperty("decisions").GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        Assert.Equal(memberId, stored.RequestedBy);
    }

    /// <summary>A request needs a usable template, a document with a file and a document the role may see.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task RequestApproval_ChecksTheTemplateAndTheDocument()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsLifeApprovalRules");
        var good = await factory.SeedTemplateAsync(world.Tenant, "Good", true, (DmsApproverTypes.Role, null, "admin"));
        var off = await factory.SeedTemplateAsync(world.Tenant, "Off", false, (DmsApproverTypes.Role, null, "admin"));
        var empty = await factory.SeedTemplateAsync(world.Tenant, "No steps", true);
        var typed = await factory.SeedTemplateAsync(world.Tenant, "Typed", true, (DmsApproverTypes.Role, null, "admin"));
        await factory.InGlobalScopeAsync(async db =>
        {
            var template = await db.Set<DmsApprovalTemplate>().IgnoreQueryFilters().FirstAsync(t => t.Id == typed);
            template.DocumentType = "invoice";
            _ = await db.SaveChangesAsync();
            return 0;
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await owner.UploadedAsync("Contract", "approval-rules");
        var withoutFile = await factory.SeedDocumentAsync(world.Tenant, "Empty");
        var hidden = await factory.SeedDocumentAsync(world.Tenant, "Hidden", confidential: true);

        using var inactive = await owner.PostAsJsonAsync($"{Route}/{id}/approval-requests", new { template_id = off });
        using var noSteps = await owner.PostAsJsonAsync($"{Route}/{id}/approval-requests", new { template_id = empty });
        using var wrongType = await owner.PostAsJsonAsync($"{Route}/{id}/approval-requests", new { template_id = typed });
        using var unknown = await owner.PostAsJsonAsync($"{Route}/{id}/approval-requests", new { template_id = Guid.NewGuid() });
        using var noTemplate = await owner.PostAsJsonAsync($"{Route}/{id}/approval-requests", new { note = new string('n', 501) });
        using var badId = await owner.PostAsJsonAsync($"{Route}/{id}/approval-requests", new { template_id = "x" });
        using var nothing = await owner.PostAsJsonAsync($"{Route}/{withoutFile}/approval-requests", new { template_id = good });
        using var invisible = await member.PostAsJsonAsync($"{Route}/{hidden}/approval-requests", new { template_id = good });
        using var missing = await owner.PostAsJsonAsync($"{Route}/{Guid.NewGuid()}/approval-requests", new { template_id = good });
        using var readOnly = await reader.PostAsJsonAsync($"{Route}/{id}/approval-requests", new { template_id = good });
        await factory.ChangeDocumentAsync(id, d => d.DocumentType = "invoice");
        using var matching = await owner.PostAsJsonAsync($"{Route}/{id}/approval-requests", new { template_id = typed });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactive.StatusCode);
        Assert.True((await inactive.ReadJsonAsync()).HasError("template_id"));
        Assert.True((await noSteps.ReadJsonAsync()).HasError("template_id"));
        Assert.True((await wrongType.ReadJsonAsync()).HasError("template_id"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("template_id"));
        var errors = await noTemplate.ReadJsonAsync();
        Assert.True(errors.HasError("template_id"));
        Assert.True(errors.HasError("note"));
        Assert.True((await badId.ReadJsonAsync()).HasError("template_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, invisible.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Created, matching.StatusCode);
    }

    /// <summary>The audit trail lists what happened to the document, for managers and the author only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AuditTrail_ListsTheEvents()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsLifeAudit");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var own = await member.UploadedAsync("By member", "audit-member");
        var other = await owner.UploadedAsync("By owner", "audit-owner");
        using var rename = await owner.PutAsJsonAsync($"{Route}/{own}", new { title = "Renamed", status = "archived", is_confidential = false });
        using var checkOut = await member.PostAsync(new Uri($"{Route}/{own}/check-out", UriKind.Relative), content: null);

        using var byAuthor = await member.GetAsync($"{Route}/{own}/audit-trail");
        using var byManager = await owner.GetAsync($"{Route}/{own}/audit-trail");
        using var byStranger = await member.GetAsync($"{Route}/{other}/audit-trail");
        using var byReader = await reader.GetAsync($"{Route}/{own}/audit-trail");
        using var missing = await owner.GetAsync($"{Route}/{Guid.NewGuid()}/audit-trail");
        var actions = (await byManager.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(e => e.GetProperty("action").GetString()).ToList();

        Assert.Equal(HttpStatusCode.OK, rename.StatusCode);
        Assert.Equal(HttpStatusCode.OK, byAuthor.StatusCode);
        Assert.Equal(HttpStatusCode.OK, byManager.StatusCode);
        Assert.Equal(["DMS_DOCUMENT_CHECKED_OUT", "DMS_DOCUMENT_UPDATED", "DMS_DOCUMENT_CREATED"], actions);
        Assert.Equal(HttpStatusCode.Forbidden, byStranger.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>Checking out locks the document; another user cannot take the lock until it expires.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CheckOut_LocksTheDocument()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsLifeCheckOut");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await owner.UploadedAsync("Editable", "checkout-one");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var route = $"{Route}/{id}/check-out";

        using var locked = await owner.PostAsJsonAsync(route, new { note = "Editing the totals", expires_in_minutes = 30 });
        var data = (await locked.ReadJsonAsync()).GetProperty("data");
        using var other = await member.PostAsJsonAsync(route, new { });
        using var again = await owner.PostAsync(new Uri(route, UriKind.Relative), content: null);
        using var tooShort = await owner.PostAsJsonAsync(route, new { expires_in_minutes = 4 });
        using var tooLong = await owner.PostAsJsonAsync(route, new { expires_in_minutes = 10081 });
        using var longNote = await owner.PostAsJsonAsync(route, new { note = new string('n', 501) });
        using var badMinutes = await owner.PostAsJsonAsync(route, new { expires_in_minutes = "soon" });
        using var readOnly = await reader.PostAsJsonAsync(route, new { });
        using var missing = await owner.PostAsJsonAsync($"{Route}/{Guid.NewGuid()}/check-out", new { });
        await factory.ChangeDocumentAsync(id, d => d.LockExpiresAt = DateTime.UtcNow.AddMinutes(-1));
        using var afterExpiry = await member.PostAsJsonAsync(route, new { note = "Mine now" });
        var taken = (await afterExpiry.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, locked.StatusCode);
        Assert.True(data.GetProperty("is_checked_out").GetBoolean());
        Assert.Equal(world.Owner, data.GetProperty("checked_out_by").GetGuid());
        Assert.Equal("Editing the totals", data.GetProperty("checkout_note").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, other.StatusCode);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.True((await tooShort.ReadJsonAsync()).HasError("expires_in_minutes"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("expires_in_minutes"));
        Assert.True((await longNote.ReadJsonAsync()).HasError("note"));
        Assert.True((await badMinutes.ReadJsonAsync()).HasError("expires_in_minutes"));
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, afterExpiry.StatusCode);
        Assert.Equal(memberId, taken.GetProperty("checked_out_by").GetGuid());
        Assert.Equal("Mine now", taken.GetProperty("checkout_note").GetString());
    }

    /// <summary>Cancelling a check-out releases the lock for its holder and for managers only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CancelCheckOut_ReleasesTheLock()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsLifeCancel");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await member.UploadedAsync("Lockable", "cancel-one");
        var route = $"{Route}/{id}/check-out";

        using var notLocked = await member.DeleteAsync(route);
        using var locked = await member.PostAsJsonAsync(route, new { });
        using var readOnly = await reader.DeleteAsync(route);
        using var byManager = await owner.DeleteAsync(route);
        var released = (await byManager.ReadJsonAsync()).GetProperty("data");
        using var ownLock = await owner.PostAsJsonAsync(route, new { });
        using var stranger = await member.DeleteAsync(route);
        using var holder = await owner.DeleteAsync(route);
        using var missing = await owner.DeleteAsync($"{Route}/{Guid.NewGuid()}/check-out");
        var stored = await factory.StoredDocumentAsync(id);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notLocked.StatusCode);
        Assert.Equal(HttpStatusCode.OK, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, byManager.StatusCode);
        Assert.False(released.GetProperty("is_checked_out").GetBoolean());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, released.GetProperty("checked_out_by").ValueKind);
        Assert.Equal(HttpStatusCode.OK, ownLock.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.OK, holder.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Null(stored.CheckedOutBy);
        Assert.Null(stored.LockExpiresAt);
    }

    /// <summary>Checking in stores the edited file as the next version and releases the lock.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CheckIn_StoresTheNextVersion()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsLifeCheckIn");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.UploadedAsync("Editable", "checkin-one");
        using var locked = await owner.PostAsJsonAsync($"{Route}/{id}/check-out", new { });
        using var form = DmsDocumentTestSupport.Form("checkin-two.pdf", DmsDocumentTestSupport.Pdf("checkin-two"), ("comment", "Fixed totals"));

        using var response = await owner.PostAsync(new Uri($"{Route}/{id}/check-in", UriKind.Relative), form);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var versions = await factory.StoredVersionsAsync(id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, data.GetProperty("current_version").GetInt32());
        Assert.False(data.GetProperty("is_checked_out").GetBoolean());
        Assert.Equal(2, data.GetProperty("versions").GetArrayLength());
        Assert.Equal(2, data.GetProperty("versions")[0].GetProperty("version_number").GetInt32());
        Assert.Equal("Fixed totals", data.GetProperty("latest_version").GetProperty("comment").GetString());
        Assert.Equal(2, versions.Count);
        Assert.NotEqual(versions[0].BlobId, versions[1].BlobId);
        Assert.Equal(2, (await factory.StoredBlobsAsync(world.Tenant)).Count);
    }

    /// <summary>Checking in without a file only releases the lock.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CheckIn_WithoutAFileOnlyReleases()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsLifeCheckInEmpty");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.UploadedAsync("Editable", "checkin-empty");
        using var locked = await owner.PostAsJsonAsync($"{Route}/{id}/check-out", new { });

        using var response = await owner.PostAsync(new Uri($"{Route}/{id}/check-in", UriKind.Relative), new MultipartFormDataContent().Readable());
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, data.GetProperty("current_version").GetInt32());
        Assert.False(data.GetProperty("is_checked_out").GetBoolean());
        Assert.Single(await factory.StoredVersionsAsync(id));
    }

    /// <summary>A check-in is refused when nobody holds the lock, when another user does, when the file is the same, when it is invalid or when a legal hold freezes the document.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CheckIn_IsRefusedWhenItDoesNotApply()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsLifeCheckInRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await member.UploadedAsync("Editable", "checkin-rules");
        var checkIn = new Uri($"{Route}/{id}/check-in", UriKind.Relative);

        using var notLocked = await member.PostAsync(checkIn, DmsDocumentTestSupport.Form("a.pdf", DmsDocumentTestSupport.Pdf("not-locked")));
        using var locked = await member.PostAsJsonAsync($"{Route}/{id}/check-out", new { });
        using var readOnly = await reader.PostAsync(checkIn, new MultipartFormDataContent().Readable());
        using var sameFile = await member.PostAsync(checkIn, DmsDocumentTestSupport.Form("checkin-rules.pdf", DmsDocumentTestSupport.Pdf("checkin-rules")));
        using var invalid = await member.PostAsync(checkIn, DmsDocumentTestSupport.Form("a.exe", DmsDocumentTestSupport.Pdf("exe"), ("comment", new string('c', 501))));
        await factory.ChangeDocumentAsync(id, d => d.LegalHold = true);
        using var held = await member.PostAsync(checkIn, DmsDocumentTestSupport.Form("a.pdf", DmsDocumentTestSupport.Pdf("held")));
        await factory.ChangeDocumentAsync(id, d => d.LegalHold = false);
        var other = await owner.UploadedAsync("Other", "checkin-other");
        using var otherLocked = await owner.PostAsJsonAsync($"{Route}/{other}/check-out", new { });
        using var stranger = await member.PostAsync(new Uri($"{Route}/{other}/check-in", UriKind.Relative), new MultipartFormDataContent().Readable());
        using var missing = await owner.PostAsync(new Uri($"{Route}/{Guid.NewGuid()}/check-in", UriKind.Relative), new MultipartFormDataContent().Readable());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notLocked.StatusCode);
        Assert.Equal(HttpStatusCode.OK, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, sameFile.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("file"));
        Assert.True(errors.HasError("comment"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, held.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Single(await factory.StoredVersionsAsync(id));
        Assert.Equal(2, (await factory.StoredBlobsAsync(world.Tenant)).Count);
    }
}
