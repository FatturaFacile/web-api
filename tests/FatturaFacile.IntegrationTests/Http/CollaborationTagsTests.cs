// <copyright file="CollaborationTagsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The tag routes of collaboration.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CollaborationTagsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/collaboration";

    /// <summary>Tags are created, renamed and listed; names are unique and colours checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Tags_AreManagedWithUniqueNames()
    {
        var world = await factory.SeedCatalogWorldAsync("CollabTags");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await owner.PostIdempotentAsync(Root + "/tags", new { name = " Late payer ", color = "#ff0000" }, "collab-tag-000001");
        using var repeated = await owner.PostIdempotentAsync(Root + "/tags", new { name = " Late payer ", color = "#ff0000" }, "collab-tag-000001");
        var tag = await created.DataAsync(HttpStatusCode.Created);
        var path = $"{Root}/tags/{tag.Id()}";
        using var duplicate = await owner.PostJsonAsync(Root + "/tags", new { name = "Late payer" });
        using var badColor = await owner.PostJsonAsync(Root + "/tags", new { name = "Bad", color = "red" });
        using var blank = await owner.PostJsonAsync(Root + "/tags", new { name = "  " });
        using var tooLong = await owner.PostJsonAsync(Root + "/tags", new { name = new string('a', 61) });
        using var sameName = await owner.PutAsJsonAsync(new Uri(path, UriKind.Relative), new { name = "Late payer" });
        using var renamed = await owner.PutAsJsonAsync(new Uri(path, UriKind.Relative), new { name = "Renamed" });
        var kept = await factory.InGlobalScopeAsync(ctx => ctx.CollabTags.IgnoreQueryFilters().SingleAsync(t => t.Id == Guid.Parse(tag.Id())));
        using var cleared = await owner.PutAsJsonAsync(new Uri(path, UriKind.Relative), new { color = (string?)null });
        using var nullName = await owner.PutAsJsonAsync(new Uri(path, UriKind.Relative), new { name = (string?)null });
        using var unknown = await owner.PutAsJsonAsync(new Uri($"{Root}/tags/{Guid.NewGuid()}", UriKind.Relative), new { name = "x" });
        using var listed = await owner.GetAtAsync(Root + "/tags?q=NAM");
        using var missed = await owner.GetAtAsync(Root + "/tags?q=%25");
        using var longTerm = await owner.GetAtAsync($"{Root}/tags?q={new string('a', 61)}");
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.CollabTags.IgnoreQueryFilters().SingleAsync(t => t.Id == Guid.Parse(tag.Id())));

        Assert.Equal("Late payer", tag.GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.Created, repeated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badColor.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sameName.StatusCode);
        Assert.Equal("Renamed", (await renamed.DataAsync()).GetProperty("name").GetString());
        Assert.Equal("#ff0000", kept.Color);
        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullName.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await missed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longTerm.StatusCode);
        Assert.Null(stored.Color);
        Assert.Equal("Renamed", stored.Name);
        Assert.Equal(world.Tenant, stored.TenantId);
    }

    /// <summary>A tag attaches once by name or identifier, lists its records, detaches and is removed with its links.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task RecordTags_AttachListAndDetach()
    {
        var world = await factory.SeedCatalogWorldAsync("CollabTagLinks");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var records = await SeedRecordsAsync(world.Tenant, "Tagged");
        var contactTags = $"{Root}/records/contact/{records.Contact}/tags";
        var invoiceTags = $"{Root}/records/invoice/{records.Invoice}/tags";

        using var byName = await owner.PostJsonAsync(contactTags, new { name = "VIP" });
        var tagId = (await byName.DataAsync()).EnumerateArray().Single().Id();
        using var again = await owner.PostJsonAsync(contactTags, new { name = " vip " });
        using var byId = await owner.PostJsonAsync(invoiceTags, new { tag_id = tagId });
        using var listed = await owner.GetAtAsync(contactTags);
        using var index = await owner.GetAtAsync(Root + "/tags");
        using var all = await owner.GetAtAsync($"{Root}/tags/{tagId}/records");
        using var invoices = await owner.GetAtAsync($"{Root}/tags/{tagId}/records?type=invoice");
        using var nothing = await owner.GetAtAsync($"{Root}/tags/{tagId}/records?type=nope");
        using var restricted = await denied.GetAtAsync($"{Root}/tags/{tagId}/records");
        using var unreadable = await denied.GetAtAsync(invoiceTags);
        using var detached = await owner.DeleteAtAsync($"{contactTags}/{tagId}");
        using var detachedAgain = await owner.DeleteAtAsync($"{contactTags}/{tagId}");
        using var empty = await owner.GetAtAsync(contactTags);
        using var reattached = await owner.PostJsonAsync(contactTags, new { tag_id = tagId });
        using var deleted = await owner.DeleteAtAsync($"{Root}/tags/{tagId}");
        using var gone = await owner.GetAtAsync($"{Root}/tags/{tagId}/records");
        using var after = await owner.GetAtAsync(invoiceTags);
        using var recreated = await owner.PostJsonAsync(Root + "/tags", new { name = "VIP" });
        var live = await factory.InGlobalScopeAsync(ctx => ctx.CollabTaggables.IgnoreQueryFilters().CountAsync(l => l.TagId == Guid.Parse(tagId) && l.DeletedAt == null));

        Assert.Equal(1, (await again.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, byId.StatusCode);
        Assert.Equal("VIP", (await listed.DataAsync()).EnumerateArray().Single().GetProperty("name").GetString());
        Assert.Equal(2, (await index.DataAsync()).EnumerateArray().Single().GetProperty("usage_count").GetInt32());
        Assert.Equal(["contact", "invoice"], (await all.DataAsync()).EnumerateArray().Select(h => h.GetProperty("type").GetString()));
        Assert.Equal(records.Invoice.ToString(), (await invoices.DataAsync()).EnumerateArray().Single().Id());
        Assert.Equal(0, (await nothing.DataAsync()).GetArrayLength());
        Assert.DoesNotContain((await restricted.DataAsync()).EnumerateArray(), h => string.Equals(h.GetProperty("type").GetString(), "invoice", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.Forbidden, unreadable.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, detached.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, detachedAgain.StatusCode);
        Assert.Equal(0, (await empty.DataAsync()).GetArrayLength());
        Assert.Equal(1, (await reattached.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(0, (await after.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, recreated.StatusCode);
        Assert.Equal(0, live);
    }

    /// <summary>Another company's tags and records, unknown types and bad bodies are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Tags_AreGuarded()
    {
        var world = await factory.SeedCatalogWorldAsync("CollabTagGuard");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var records = await SeedRecordsAsync(world.Tenant, "Guarded");
        var foreignRecords = await SeedRecordsAsync(world.Foreign, "Guarded");
        var foreign = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tag = new FatturaFacile.Domain.Collaboration.CollabTag { Name = "Foreign" };
            tag.AssignTenant(world.Foreign);
            _ = ctx.Add(tag);
            _ = await ctx.SaveChangesAsync();
            return tag.Id;
        });
        var tags = $"{Root}/records/contact/{records.Contact}/tags";

        using var listed = await owner.GetAtAsync(Root + "/tags");
        using var foreignAttach = await owner.PostJsonAsync(tags, new { tag_id = foreign });
        using var foreignList = await owner.GetAtAsync($"{Root}/tags/{foreign}/records");
        using var foreignDelete = await owner.DeleteAtAsync($"{Root}/tags/{foreign}");
        using var foreignDetach = await owner.DeleteAtAsync($"{tags}/{foreign}");
        using var foreignRecord = await owner.PostJsonAsync($"{Root}/records/contact/{foreignRecords.Contact}/tags", new { name = "x" });
        using var unknownType = await owner.GetAtAsync($"{Root}/records/secret_table/{records.Contact}/tags");
        using var neither = await owner.PostJsonAsync(tags, new { });
        using var tooLong = await owner.PostJsonAsync(tags, new { name = new string('a', 61) });
        using var anonymousClient = factory.CreateHttpsClient(handleCookies: false);
        using var anonymous = await anonymousClient.GetAtAsync(Root + "/tags");

        Assert.Equal(0, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignAttach.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDetach.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignRecord.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, neither.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
    }

    private Task<(Guid Contact, Guid Invoice)> SeedRecordsAsync(Guid tenant, string name) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(legalType: null, name + " AG", firstName: null, lastName: null);
            contact.AssignTenant(tenant);
            _ = ctx.Add(contact);
            var invoice = new Invoice(contact.Id, $"{name}-{Guid.NewGuid().ToString("N")[..8]}", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "CHF");
            invoice.AssignTenant(tenant);
            _ = ctx.Add(invoice);
            _ = await ctx.SaveChangesAsync();
            return (contact.Id, invoice.Id);
        });
}
