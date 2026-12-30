// <copyright file="MasterDataTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Registry lookup, duplicate detection, queue and merge, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class MasterDataTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/mdm";

    /// <summary>A merge moves the documents, fills the survivor and archives the absorbed partner.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Merge_MovesReferencesAndArchives()
    {
        var world = await factory.SeedCatalogWorldAsync("MdmMerge");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var survivor = await factory.AddContactAsync(world.Tenant, "Alpha Trading SA");
        var absorbed = await factory.AddContactAsync(world.Tenant, "Alpha Trading AG", configure: c => c.ChangeType(ContactTypes.Supplier));
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new Invoice(absorbed, "MDM-1", InvoiceTypes.Standard, new DateOnly(2026, 1, 20), "CHF");
            invoice.AssignTenant(world.Tenant);
            _ = ctx.Set<Invoice>().Add(invoice);
            var supplier = new Supplier(absorbed, "MDM-SUP", "Alpha Trading AG");
            supplier.AssignTenant(world.Tenant);
            _ = ctx.Set<Supplier>().Add(supplier);
            return await ctx.SaveChangesAsync();
        });

        var preview = await DataAsync(await client.GetAtAsync($"{Root}/merge-preview?partner_ids={survivor}&partner_ids={absorbed}"));
        var merged = await DataAsync(await client.PostAsJsonAsync($"{Root}/merge", new { survivor_partner_id = survivor, absorbed_partner_ids = new[] { absorbed } }));
        var audits = await DataAsync(await client.GetAtAsync($"{Root}/merge-audits?survivor_partner_id={survivor}&absorbed_partner_id={absorbed}"));
        var again = await client.PostAsJsonAsync($"{Root}/merge", new { partner_ids = new[] { survivor, absorbed } });
        var stored = await factory.InGlobalScopeAsync(async ctx => (
            Invoice: await ctx.Set<Invoice>().IgnoreQueryFilters().SingleAsync(i => i.ContactId == survivor),
            Supplier: await ctx.Set<Supplier>().IgnoreQueryFilters().SingleAsync(s => s.Id == absorbed),
            Absorbed: await ctx.Set<Contact>().IgnoreQueryFilters().SingleAsync(c => c.Id == absorbed),
            Survivor: await ctx.Set<Contact>().IgnoreQueryFilters().SingleAsync(c => c.Id == survivor)));

        Assert.Equal(1, preview[1].GetProperty("linked_documents").GetProperty("invoices").GetInt32());
        Assert.Equal(1, merged[0].GetProperty("reassigned_invoices_count").GetInt32());
        Assert.Equal(1, audits.GetArrayLength());
        Assert.Equal("mdm_partner_not_found", await CodeAsync(again, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("MDM-1", stored.Invoice.InvoiceNumber);
        Assert.Equal(survivor, stored.Supplier.ContactId);
        Assert.NotNull(stored.Absorbed.DeletedAt);
        Assert.Equal(ContactTypes.Both, stored.Survivor.Type);
    }

    /// <summary>Detection queues candidates that can be kept apart, merged and listed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Duplicates_DetectQueueAndResolve()
    {
        var world = await factory.SeedCatalogWorldAsync("MdmQueue");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await factory.AddContactAsync(world.Tenant, "Bravo Logistics SA");
        var second = await factory.AddContactAsync(world.Tenant, "Bravo Logistics Sagl");

        var matches = await DataAsync(await client.PostAsJsonAsync($"{Root}/detect-duplicates", new { company_name = "Bravo Logistics", exclude_partner_id = second, persist = true }));
        var repeated = await DataAsync(await client.PostAsJsonAsync($"{Root}/detect-duplicates", new { company_name = "Bravo Logistics", exclude_partner_id = second, persist = true }));
        var candidate = matches[0].GetProperty("candidate_id").GetGuid();
        var queue = await DataAsync(await client.GetAtAsync($"{Root}/duplicates?resolution_action=Pending&source=pre_save&min_score=60&partner_id={first}"));
        var wrong = await client.PostAsJsonAsync($"{Root}/duplicates/{candidate}/resolve", new { action = "Merge", survivor_partner_id = Guid.NewGuid() });
        var resolved = await DataAsync(await client.PostAsJsonAsync($"{Root}/duplicates/{candidate}/resolve", new { action = "Merge", survivor_partner_id = first }));
        var twice = await client.PostAsJsonAsync($"{Root}/duplicates/{candidate}/resolve", new { action = "Discard" });
        var unknown = await client.PostAsJsonAsync($"{Root}/duplicates/{Guid.NewGuid()}/resolve", new { action = "KeepBoth" });

        Assert.Equal(candidate, repeated[0].GetProperty("candidate_id").GetGuid());
        Assert.Equal(1, queue.GetArrayLength());
        Assert.Equal("mdm_survivor_invalid", await CodeAsync(wrong, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("Merge", resolved.GetProperty("resolution_action").GetString());
        Assert.Equal("mdm_candidate_already_resolved", await CodeAsync(twice, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("mdm_candidate_not_found", await CodeAsync(unknown, HttpStatusCode.NotFound));
    }

    /// <summary>Lookup and batch answer, invalid requests and members without rights are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lookup_Batch_AndRefusals()
    {
        var world = await factory.SeedCatalogWorldAsync("MdmAccess");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "mdm-denied", TenantRoles.Member, "deny:mdm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var lookup = await client.GetAtAsync($"{Root}/registry-lookup?q=CHE-123.456.789");
        var queued = await client.PostAsJsonAsync($"{Root}/batch-enrich", new { enrich = false });
        var shortTerm = await client.GetAtAsync($"{Root}/registry-lookup?q=ab");
        var onePartner = await client.GetAtAsync($"{Root}/merge-preview?partner_ids={Guid.NewGuid()}");
        var forbidden = await denied.GetAtAsync($"{Root}/duplicates");
        var unauthorized = await anonymous.GetAtAsync($"{Root}/merge-audits");

        Assert.Equal("swiss_uid", (await lookup.ReadJsonAsync()).GetProperty("meta").GetProperty("query_type").GetString());
        Assert.Equal(HttpStatusCode.Accepted, queued.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortTerm.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, onePartner.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        var json = await response.ReadJsonAsync();
        Assert.True(response.IsSuccessStatusCode, json.ToString());
        return json.GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }
}
