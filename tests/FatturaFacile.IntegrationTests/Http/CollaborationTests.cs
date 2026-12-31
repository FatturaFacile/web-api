// <copyright file="CollaborationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The comment, search and activity routes of collaboration.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CollaborationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/collaboration";

    /// <summary>The search finds several types inside the company, honouring module access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Search_FindsReadableRecordsOfTheCompany()
    {
        var world = await factory.SeedCatalogWorldAsync("CollabSearch");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var records = await SeedRecordsAsync(world.Tenant, "Zorbaflex");
        _ = await SeedRecordsAsync(world.Foreign, "Zorbaflex");

        using var all = await owner.GetAtAsync(Root + "/search?q=ZORBA");
        using var invoices = await owner.GetAtAsync(Root + "/search?q=zorba&types[]=invoice&limit=1");
        using var restricted = await denied.GetAtAsync(Root + "/search?q=zorba");
        using var wildcard = await owner.GetAtAsync(Root + "/search?q=%25%25");
        using var tooShort = await owner.GetAtAsync(Root + "/search?q=z");
        using var unknownType = await owner.GetAtAsync(Root + "/search?q=zorba&types[]=nope");
        using var badLimit = await owner.GetAtAsync(Root + "/search?q=zorba&limit=11");
        using var types = await denied.GetAtAsync(Root + "/record-types");

        var hits = (await all.DataAsync()).EnumerateArray().ToList();
        Assert.Equal(["contact", "invoice", "product", "supplier"], hits.Select(h => h.GetProperty("type").GetString()));
        Assert.Equal(records.Contact.ToString(), hits[0].GetProperty("id").GetString());
        var invoice = Assert.Single((await invoices.DataAsync()).EnumerateArray());
        Assert.Equal(records.Invoice.ToString(), invoice.GetProperty("id").GetString());
        Assert.DoesNotContain((await restricted.DataAsync()).EnumerateArray(), h => string.Equals(h.GetProperty("type").GetString(), "invoice", StringComparison.Ordinal));
        Assert.Equal(0, (await wildcard.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooShort.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLimit.StatusCode);
        var keys = (await types.DataAsync()).EnumerateArray().Select(t => t.GetProperty("key").GetString()).ToList();
        Assert.Contains("contact", keys);
        Assert.DoesNotContain("invoice", keys);
    }

    /// <summary>Members are filtered by name or e-mail and never come from another company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MentionableUsers_AreTheMembers()
    {
        var world = await factory.SeedCatalogWorldAsync("CollabUsers");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await owner.GetAtAsync(Root + "/mentionable-users");
        using var filtered = await owner.GetAtAsync($"{Root}/mentionable-users?q={Uri.EscapeDataString(world.ReaderEmail.ToUpperInvariant())}");
        using var tooLong = await owner.GetAtAsync($"{Root}/mentionable-users?q={new string('a', 101)}");
        using var anonymousClient = factory.CreateHttpsClient(handleCookies: false);
        using var anonymous = await anonymousClient.GetAtAsync(Root + "/mentionable-users");

        Assert.Equal(3, (await all.DataAsync()).GetArrayLength());
        Assert.Equal(world.ReaderEmail, Assert.Single((await filtered.DataAsync()).EnumerateArray()).GetProperty("email").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
    }

    /// <summary>Comments are written once, edited by their author only and deleted by the author or a manager.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Comments_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("CollabComments");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, authorEmail) = await factory.AddMemberAsync(world.Tenant, "commenter", TenantRoles.Member);
        using var author = await factory.CreateBearerClientAsync(authorEmail);
        var records = await SeedRecordsAsync(world.Tenant, "Comment");
        var comments = $"{Root}/records/contact/{records.Contact}/comments";

        using var mentionable = await owner.GetAtAsync($"{Root}/mentionable-users?q={Uri.EscapeDataString(authorEmail)}");
        var colleague = (await mentionable.DataAsync()).EnumerateArray().Single().GetProperty("id").GetGuid();
        using var created = await author.PostIdempotentAsync(comments, new { body = "Please check", mentions = new[] { world.Owner, colleague } }, "collab-comment-0001");
        using var repeated = await author.PostIdempotentAsync(comments, new { body = "Please check", mentions = new[] { world.Owner, colleague } }, "collab-comment-0001");
        var comment = await created.DataAsync(HttpStatusCode.Created);
        var id = comment.Id();
        using var listed = await owner.GetAtAsync(comments);
        using var hijack = await owner.PutAsJsonAsync(new Uri($"{Root}/comments/{id}", UriKind.Relative), new { body = "Hijack" });
        using var edited = await author.PutAsJsonAsync(new Uri($"{Root}/comments/{id}", UriKind.Relative), new { body = "Edited" });
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.CollabComments.IgnoreQueryFilters().SingleAsync(c => c.Id == Guid.Parse(id)));
        using var ownerComment = await owner.PostJsonAsync(comments, new { body = "Mine" });
        var ownerId = (await ownerComment.DataAsync(HttpStatusCode.Created)).Id();
        using var notAllowed = await author.DeleteAtAsync($"{Root}/comments/{ownerId}");
        using var moderated = await owner.DeleteAtAsync($"{Root}/comments/{id}");
        using var gone = await owner.DeleteAtAsync($"{Root}/comments/{id}");
        using var after = await owner.GetAtAsync(comments);
        var deleted = await factory.InGlobalScopeAsync(ctx => ctx.CollabComments.IgnoreQueryFilters().SingleAsync(c => c.Id == Guid.Parse(id)));

        Assert.Equal("contact", comment.GetProperty("record_type").GetString());
        Assert.True(comment.GetProperty("can_edit").GetBoolean());
        Assert.Equal(1, comment.GetProperty("mentions").GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, repeated.StatusCode);
        var row = Assert.Single((await listed.DataAsync()).EnumerateArray());
        Assert.False(row.GetProperty("can_edit").GetBoolean());
        Assert.True(row.GetProperty("can_delete").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, hijack.StatusCode);
        Assert.Equal("Edited", (await edited.DataAsync()).GetProperty("body").GetString());
        Assert.Equal("Edited", stored.Body);
        Assert.Equal(world.Tenant, stored.TenantId);
        Assert.NotNull(stored.EditedAt);
        Assert.Empty(stored.MentionedUserIds);
        Assert.Equal(HttpStatusCode.Forbidden, notAllowed.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, moderated.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(1, (await after.DataAsync()).GetArrayLength());
        Assert.NotNull(deleted.DeletedAt);
    }

    /// <summary>Unknown types, foreign records, unreadable modules and bad content are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Comments_AreGuarded()
    {
        var world = await factory.SeedCatalogWorldAsync("CollabGuard");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var records = await SeedRecordsAsync(world.Tenant, "Guard");
        var foreign = await SeedRecordsAsync(world.Foreign, "Guard");
        var comments = $"{Root}/records/contact/{records.Contact}/comments";

        using var unknownType = await owner.GetAtAsync($"{Root}/records/secret_table/{records.Contact}/comments");
        using var unknownRecord = await owner.PostJsonAsync($"{Root}/records/contact/{Guid.NewGuid()}/comments", new { body = "Hi" });
        using var foreignRecord = await owner.PostJsonAsync($"{Root}/records/contact/{foreign.Contact}/comments", new { body = "Hi" });
        using var unreadable = await denied.PostJsonAsync($"{Root}/records/invoice/{records.Invoice}/comments", new { body = "Hi" });
        using var unreadableTimeline = await denied.GetAtAsync($"{Root}/records/invoice/{records.Invoice}/activity");
        using var empty = await owner.PostJsonAsync(comments, new { body = string.Empty });
        using var tooLong = await owner.PostJsonAsync(comments, new { body = new string('a', 5001) });
        using var stranger = await owner.PostJsonAsync(comments, new { body = "Hi", mentions = new[] { Guid.NewGuid() } });
        using var twice = await owner.PostJsonAsync(comments, new { body = "Hi", mentions = new[] { world.Owner, world.Owner } });
        using var unknownComment = await owner.PutAsJsonAsync(new Uri($"{Root}/comments/{Guid.NewGuid()}", UriKind.Relative), new { body = "Hi" });
        var count = await factory.InGlobalScopeAsync(ctx => ctx.CollabComments.IgnoreQueryFilters().CountAsync(c => c.TenantId == world.Tenant));

        Assert.Equal(HttpStatusCode.NotFound, unknownType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownRecord.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignRecord.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, unreadable.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, unreadableTimeline.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownComment.StatusCode);
        Assert.Equal(0, count);
    }

    /// <summary>The timeline lists the ledger entries of the record, newest first, with the changed field names.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Activity_ListsTheLedgerEntriesOfTheRecord()
    {
        var world = await factory.SeedCatalogWorldAsync("CollabActivity");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var records = await SeedRecordsAsync(world.Tenant, "Activity");
        await factory.SeedAuditEntriesAsync(world.Tenant, 2, "Contact", records.Contact.ToString("D"));

        using var timeline = await owner.GetAtAsync($"{Root}/records/contact/{records.Contact}/activity?per_page=5");
        using var untouched = await owner.GetAtAsync($"{Root}/records/invoice/{records.Invoice}/activity");

        var rows = (await timeline.DataAsync()).EnumerateArray().ToList();
        Assert.Equal(["UPDATED", "CREATED"], rows.Select(r => r.GetProperty("action").GetString()));
        Assert.Contains("total", rows[0].GetProperty("changed_fields").GetRawText(), StringComparison.Ordinal);
        Assert.Equal("INVOICING", rows[0].GetProperty("module_code").GetString());
        Assert.Equal(0, (await untouched.DataAsync()).GetArrayLength());
    }

    private Task<(Guid Contact, Guid Invoice)> SeedRecordsAsync(Guid tenant, string name) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];
            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(legalType: null, name + " AG", firstName: null, lastName: null);
            contact.AssignTenant(tenant);
            _ = ctx.Add(contact);
            var invoice = new Invoice(contact.Id, $"{name}-{suffix}", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "CHF");
            invoice.AssignTenant(tenant);
            _ = ctx.Add(invoice);
            var product = new CatalogProduct($"{name}-{suffix}", name + " part");
            product.AssignTenant(tenant);
            _ = ctx.Add(product);
            var supplier = new Supplier(contact.Id, $"S-{suffix}", name + " Supplies");
            supplier.AssignTenant(tenant);
            _ = ctx.Add(supplier);
            _ = await ctx.SaveChangesAsync();
            return (contact.Id, invoice.Id);
        });
}
