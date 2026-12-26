// <copyright file="CustomFieldRecordsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Custom field values of records, their export and the list filters over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CustomFieldRecordsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/custom-fields";

    /// <summary>Values are validated, merged, computed and presented.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Records_SaveAndRead()
    {
        var world = await factory.SeedCatalogWorldAsync("CfRec");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme Values");
        var foreign = await factory.AddContactAsync(world.Foreign, "Foreign Values");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await DefineAsync(client, new { entity_type = "customer", key = "tier", label = "Tier", type = "select", config = new { options = new[] { new { value = "a", label = "Gold" } } }, is_required = true });
        await DefineAsync(client, new { entity_type = "customer", key = "score", label = "Score", type = "number" });
        await DefineAsync(client, new { entity_type = "customer", key = "twice", label = "Twice", type = "formula", config = new { expression = "score * 2" } });
        await DefineAsync(client, new { entity_type = "customer", key = "parent", label = "Parent", type = "entity_reference", config = new { target_entity = "customer" } });
        var path = $"{Root}/records/customer/{contact}";

        var empty = await DataAsync(await client.GetAtAsync(path));
        using var missing = await client.PutJsonAsync(path, new { });
        using var invalid = await client.PutJsonAsync(path, new { custom_fields = new { score = "x", ghost = 1, parent = foreign.ToString() } });
        var saved = await DataAsync(await client.PutJsonAsync(path, new { custom_fields = new { tier = "a", score = 4, parent = contact.ToString() } }));
        var cleared = await DataAsync(await client.PutJsonAsync(path, new { custom_fields = new { score = (int?)null } }));
        using var other = await client.GetAtAsync($"{Root}/records/customer/{foreign}");
        using var unknown = await client.PutJsonAsync($"{Root}/records/quote/{Guid.NewGuid()}", new { custom_fields = new { tier = "a" } });

        Assert.Empty(empty.GetProperty("custom_fields").EnumerateObject());
        Assert.True((await missing.ReadJsonAsync()).HasError("custom_fields"));
        var errors = await invalid.ReadJsonAsync();
        Assert.All(new[] { "custom_fields", "custom_fields.tier", "custom_fields.score", "custom_fields.parent" }, key => Assert.True(errors.HasError(key), key));
        Assert.Equal(8, saved.GetProperty("custom_fields").GetProperty("twice").GetInt32());
        Assert.Equal("Gold", saved.GetProperty("custom_fields_display").GetProperty("tier").GetString());
        Assert.Equal("Acme Values", saved.GetProperty("custom_fields_display").GetProperty("parent").GetString());
        Assert.False(cleared.GetProperty("custom_fields").TryGetProperty("score", out _));
        Assert.Equal("a", cleared.GetProperty("custom_fields").GetProperty("tier").GetString());
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>Every entity reads, saves and exports; issued invoices are locked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Records_EveryEntity()
    {
        var world = await factory.SeedCatalogWorldAsync("CfAll");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme All");
        var (product, quote, invoice, note, issued) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var item = new CatalogProduct("CF-" + Guid.NewGuid().ToString("N")[..8], "Widget");
            item.AssignTenant(world.Tenant);
            var offer = new Quote(contact, "CF-Q1", new DateOnly(2026, 3, 1), "CHF");
            offer.AssignTenant(world.Tenant);
            var draft = new Invoice(contact, "CF-I1", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "CHF");
            draft.AssignTenant(world.Tenant);
            var posted = new Invoice(contact, "CF-I2", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "CHF");
            posted.AssignTenant(world.Tenant);
            posted.Issue(DateTime.UtcNow, by: null);
            var delivery = new DeliveryNote(contact, "CF-D1", new DateOnly(2026, 3, 1));
            delivery.AssignTenant(world.Tenant);
            ctx.AddRange(item, offer, draft, posted, delivery);
            await ctx.SaveChangesAsync();
            return (item.Id, offer.Id, draft.Id, delivery.Id, posted.Id);
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var (entity, id) in new[] { ("product", product), ("quote", quote), ("invoice", invoice), ("delivery_note", note) })
        {
            await DefineAsync(client, new { entity_type = entity, key = "ref", label = "=Ref", type = "text" });
            var saved = await DataAsync(await client.PutJsonAsync($"{Root}/records/{entity}/{id}", new { custom_fields = new { @ref = "=1+1;x" } }));
            var shown = await DataAsync(await client.GetAtAsync($"{Root}/records/{entity}/{id}"));
            using var csv = await client.GetAtAsync($"{Root}/export/{entity}?cf_filter[ref]=contains:1&cf_sort=-ref");
            var text = await csv.Content.ReadAsStringAsync();

            Assert.Equal("=1+1;x", saved.GetProperty("custom_fields").GetProperty("ref").GetString());
            Assert.Equal("=1+1;x", shown.GetProperty("custom_fields").GetProperty("ref").GetString());
            Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
            Assert.Contains("\"'=1+1;x\"", text, StringComparison.Ordinal);
            Assert.Contains("'=Ref", text, StringComparison.Ordinal);
        }

        await DefineAsync(client, new { entity_type = "invoice", key = "po", label = "PO", type = "text" });
        using var locked = await client.PutJsonAsync($"{Root}/records/invoice/{issued}", new { custom_fields = new { po = "1" } });
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal("custom_field_record_locked", (await locked.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>Lists and exports filter and sort by custom fields; invalid parameters are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lists_FilterSortExport()
    {
        var world = await factory.SeedCatalogWorldAsync("CfList");
        var low = await factory.AddContactAsync(world.Tenant, "Low");
        var high = await factory.AddContactAsync(world.Tenant, "High");
        var none = await factory.AddContactAsync(world.Tenant, "None");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await DefineAsync(client, new { entity_type = "customer", key = "score", label = "Score", type = "number" });
        await DefineAsync(client, new { entity_type = "customer", key = "tags", label = "Tags", type = "multiselect", config = new { options = new[] { new { value = "a" }, new { value = "b" } } } });
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/records/customer/{low}", new { custom_fields = new { score = 2, tags = new[] { "a" } } }));
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/records/customer/{high}", new { custom_fields = new { score = 10, tags = new[] { "b" } } }));

        async Task<string[]> ListAsync(string query)
        {
            var rows = await DataAsync(await client.GetAtAsync($"/api/v1/crm/contacts?{query}"));
            return [.. rows.EnumerateArray().Select(row => row.Id())];
        }

        Assert.Equal([high.ToString()], await ListAsync("cf_filter[score]=gt:2"));
        Assert.Equal([low.ToString()], await ListAsync("cf_filter[score][lte]=2"));
        Assert.Equal([low.ToString()], await ListAsync("cf_filter[tags]=a"));
        Assert.Equal(2, (await ListAsync("cf_filter[tags][in]=a,b")).Length);
        Assert.Equal([none.ToString()], await ListAsync("cf_filter[score]=empty:"));
        Assert.Equal([low.ToString(), high.ToString(), none.ToString()], await ListAsync("cf_sort=score"));
        Assert.Equal([high.ToString(), low.ToString(), none.ToString()], await ListAsync("cf_sort=-score"));
        Assert.Equal(3, (await ListAsync("cf_filter[ghost]=1&cf_sort=ghost")).Length);

        using var xlsx = await client.GetAtAsync($"{Root}/export/customer?format=xlsx&ids[0]={low}&columns[0]=company_name&columns[1]=cf.score");
        using var picked = await client.GetAtAsync($"{Root}/export/customer?ids[]={high}&columns[]=company_name&columns[]=cf.tags");
        using var bad = await client.GetAtAsync($"{Root}/export/customer?format=pdf&columns[0]=Bad!&ids[0]=nope&cf_sort=A&cf_filter[score][drop]=1");

        Assert.Equal(HttpStatusCode.OK, xlsx.StatusCode);
        Assert.EndsWith(".xlsx", xlsx.Content.Headers.ContentDisposition?.FileName?.Trim('"'), StringComparison.Ordinal);
        Assert.Contains("High;b", await picked.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        var errors = await bad.ReadJsonAsync();
        Assert.All(new[] { "format", "columns.0", "ids.0", "cf_sort", "cf_filter" }, key => Assert.True(errors.HasError(key), key));
    }

    /// <summary>Readers cannot save and a denied module cannot read.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Records_Access()
    {
        var world = await factory.SeedCatalogWorldAsync("CfRecAccess");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var write = await reader.PutJsonAsync($"{Root}/records/customer/{Guid.NewGuid()}", new { custom_fields = new { a = 1 } });
        using var read = await denied.GetAtAsync($"{Root}/export/invoice");

        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, read.StatusCode);
    }

    private static async Task DefineAsync(HttpClient client, object body) => _ = await DataAsync(await client.PostAsJsonAsync($"{Root}/definitions", body));

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.IsSuccessStatusCode, body.GetRawText());
        return body.GetProperty("data");
    }
}
