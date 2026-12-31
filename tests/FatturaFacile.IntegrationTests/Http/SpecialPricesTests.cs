// <copyright file="SpecialPricesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The customer special price endpoints: CRUD with the price history, filters, validation and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class SpecialPricesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/pricing/special-prices";

    [Fact]
    public async Task Crud_StoresReadsUpdatesAndDeletesAPrice_AndWritesThePriceHistory()
    {
        var world = await factory.SeedCatalogWorldAsync("SpecialCrud");
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        var other = await factory.AddContactAsync(world.Tenant, "Other");
        var product = await factory.AddReferencedProductAsync();
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var store = await client.PostAsJsonAsync(Root, new { customer_id = customer, product_id = product, currency = "chf", fixed_price = 9.5, discount_cascade = "10+5", valid_from = "2026-01-01", valid_to = "2026-06-30", reason = "contract" });
        var created = (await store.ReadJsonAsync()).GetProperty("data");
        var id = created.Id();
        using var cascadeOnly = await client.PostAsJsonAsync(Root, new { customer_id = other, product_id = product, currency = "EUR", discount_cascade = "3", discount_mode = "ADDITIVE" });
        using var show = await client.GetAtAsync($"{Root}/{id}");
        using var put = await client.PutAsJsonAsync($"{Root}/{id}", new { fixed_price = 8, reason = "renegotiated" });
        using var patch = await client.PatchAsJsonAsync($"{Root}/{id}", new { currency = "eur", customer_id = other, discount_cascade = (string?)null, valid_to = "2026-09-30", valid_from = "2026-01-01" });
        var patched = (await patch.ReadJsonAsync()).GetProperty("data");
        using var byCustomer = await client.GetAtAsync($"{Root}?customer_id={other}");
        using var byProduct = await client.GetAtAsync($"{Root}?product_id={product}");
        using var byCurrency = await client.GetAtAsync($"{Root}?currency=CHF");
        using var history = await client.GetAtAsync($"/api/v1/pricing/price-history?product_id={product}");
        using var delete = await client.DeleteAtAsync($"{Root}/{id}");
        using var gone = await client.GetAtAsync($"{Root}/{id}");
        using var afterDelete = await client.GetAtAsync(Root);
        using var deletedHistory = await client.GetAtAsync($"/api/v1/pricing/price-history?product_id={product}&per_page=1");

        Assert.Equal(HttpStatusCode.Created, store.StatusCode);
        Assert.Equal(("CHF", "9.5000", "10+5", "MULTIPLICATIVE"), (created.GetProperty("currency").GetString(), created.GetProperty("fixed_price").GetString(), created.GetProperty("discount_cascade").GetString(), created.GetProperty("discount_mode").GetString()));
        Assert.Equal((customer.ToString(), product.ToString(), world.Tenant.ToString()), (created.GetProperty("customer_id").GetString(), created.GetProperty("product_id").GetString(), created.GetProperty("tenant_id").GetString()));
        Assert.Equal(HttpStatusCode.Created, cascadeOnly.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await cascadeOnly.ReadJsonAsync()).GetProperty("data").GetProperty("fixed_price").ValueKind);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal("8.0000", (await put.ReadJsonAsync()).GetProperty("data").GetProperty("fixed_price").GetString());
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
        Assert.Equal(("EUR", other.ToString(), JsonValueKind.Null), (patched.GetProperty("currency").GetString(), patched.GetProperty("customer_id").GetString(), patched.GetProperty("discount_cascade").ValueKind));
        Assert.Equal(2, (await byCustomer.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await byProduct.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Empty((await byCurrency.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        var rows = (await history.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(4, rows.Length);
        Assert.All(rows, r => Assert.Equal(JsonValueKind.Null, r.GetProperty("price_list_id").ValueKind));
        Assert.Contains(rows, r => PricingItemsTests.Has(r, "reason", "renegotiated") && PricingItemsTests.Has(r, "old_price", "9.5000") && PricingItemsTests.Has(r, "new_price", "8.0000"));
        Assert.Contains(rows, r => PricingItemsTests.Has(r, "reason", "contract") && PricingItemsTests.Has(r, "old_price", null));
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(other.ToString(), Assert.Single((await afterDelete.ReadJsonAsync()).Strings("customer_id")));
        Assert.Equal("deleted", (await deletedHistory.ReadJsonAsync()).GetProperty("data")[0].GetProperty("reason").GetString());
    }

    [Fact]
    public async Task Store_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("SpecialInvalid");
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateAsync(Root, Valid(customer, await factory.AddReferencedProductAsync()))).Id();
        var product = await factory.AddReferencedProductAsync();

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var noPrice = await client.PostAsJsonAsync(Root, new { customer_id = customer, product_id = product, currency = "CHF" });
        using var rules = await client.PostAsJsonAsync(Root, new { customer_id = Guid.CreateVersion7(), product_id = product, currency = "CHFF", fixed_price = -1, discount_cascade = "x", discount_mode = "Y", valid_to = "2026-01-01", reason = new string('r', 256) });
        using var tooHigh = await client.PostAsJsonAsync(Root, new { customer_id = customer, product_id = product, currency = "C", fixed_price = 100_000_000_000m });
        using var reversed = await client.PostAsJsonAsync(Root, new { customer_id = customer, product_id = product, currency = "CHF", fixed_price = 1, valid_from = "2026-05-01", valid_to = "2026-04-01" });
        using var types = await client.PostAsJsonAsync(Root, new { customer_id = "x", product_id = 5, currency = 5, fixed_price = "abc" });
        using var putNulls = await client.PutAsJsonAsync($"{Root}/{id}", new { customer_id = (Guid?)null, product_id = (Guid?)null, currency = (string?)null });
        using var putCustomer = await client.PutAsJsonAsync($"{Root}/{id}", new { customer_id = Guid.CreateVersion7() });

        foreach (var response in new[] { empty, noPrice, rules, tooHigh, reversed, types, putNulls, putCustomer })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var required = await empty.ReadJsonAsync();
        required.AssertErrors("customer_id", "product_id", "currency", "fixed_price");
        Assert.True((await noPrice.ReadJsonAsync()).HasError("fixed_price"));
        var errors = await rules.ReadJsonAsync();
        errors.AssertErrors("customer_id", "currency", "fixed_price", "discount_cascade", "discount_mode", "valid_to", "reason");
        var high = await tooHigh.ReadJsonAsync();
        high.AssertErrors("currency", "fixed_price");
        Assert.True((await reversed.ReadJsonAsync()).HasError("valid_to"));
        var typed = await types.ReadJsonAsync();
        typed.AssertErrors("customer_id", "fixed_price");
        var nulls = await putNulls.ReadJsonAsync();
        nulls.AssertErrors("customer_id", "product_id", "currency");
        Assert.True((await putCustomer.ReadJsonAsync()).HasError("customer_id"));
    }

    [Fact]
    public async Task UnknownPrice_IsNotFound_AndAnotherTenantsPriceIsHidden()
    {
        var world = await factory.SeedCatalogWorldAsync("SpecialTenancy");
        var other = await factory.SeedCatalogWorldAsync("SpecialTenancyOther");
        var foreignCustomer = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = (await otherClient.CreateAsync(Root, Valid(foreignCustomer, await factory.AddReferencedProductAsync()))).Id();
        var unknown = Guid.CreateVersion7();

        using var show = await client.GetAtAsync($"{Root}/{foreign}");
        using var put = await client.PutAsJsonAsync($"{Root}/{foreign}", new { fixed_price = 1 });
        using var delete = await client.DeleteAtAsync($"{Root}/{foreign}");
        using var showUnknown = await client.GetAtAsync($"{Root}/{unknown}");
        using var patchUnknown = await client.PatchAsJsonAsync($"{Root}/{unknown}", new { fixed_price = 1 });
        using var deleteUnknown = await client.DeleteAtAsync($"{Root}/{unknown}");
        using var list = await client.GetAtAsync(Root);
        using var foreignContact = await client.PostAsJsonAsync(Root, Valid(foreignCustomer, await factory.AddReferencedProductAsync()));

        foreach (var response in new[] { show, put, delete, showUnknown, patchUnknown, deleteUnknown })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Empty((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignContact.StatusCode);
        Assert.True((await foreignContact.ReadJsonAsync()).HasError("customer_id"));
    }

    internal static object Valid(Guid customer, Guid product) => new { customer_id = customer, product_id = product, currency = "CHF", fixed_price = 5 };
}
