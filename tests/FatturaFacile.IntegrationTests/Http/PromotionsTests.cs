// <copyright file="PromotionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The promotion endpoints: CRUD, filters, validation of the rules and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class PromotionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/pricing/promotions";

    [Fact]
    public async Task Crud_StoresReadsUpdatesAndDeletesAPromotion()
    {
        var world = await factory.SeedCatalogWorldAsync("PromotionCrud");
        var product = await factory.AddProductAsync(world.Tenant, "PROMO-" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var store = await client.PostAsJsonAsync(Root, new { code = "SUMMER", name = "Summer sale", type = "BUY_X_GET_Y", rules = new { product_id = product, buy_qty = 3, pay_qty = 2, custom = "kept" }, valid_from = "2026-06-01", valid_to = "2026-08-31", is_stackable = true });
        var created = (await store.ReadJsonAsync()).GetProperty("data");
        var id = created.Id();
        using var tier = await client.PostAsJsonAsync(Root, new { code = "TIER", name = "Cart tier", type = "CART_VALUE_TIER", rules = new { tiers = new[] { new { min_amount = 100, discount_percent = 5 } } }, is_active = false });
        using var show = await client.GetAtAsync($"{Root}/{id}");
        using var put = await client.PutAsJsonAsync($"{Root}/{id}", new { name = "Renamed", rules = new { buy_qty = 4, pay_qty = 3 } });
        var updated = (await put.ReadJsonAsync()).GetProperty("data");
        using var patch = await client.PatchAsJsonAsync($"{Root}/{id}", new { type = "FREE_GIFT", valid_to = (string?)null, is_stackable = false });
        var patched = (await patch.ReadJsonAsync()).GetProperty("data");
        using var byType = await client.GetAtAsync($"{Root}?type=CART_VALUE_TIER");
        using var inactive = await client.GetAtAsync($"{Root}?is_active=0");
        using var active = await client.GetAtAsync($"{Root}?is_active=1");
        using var nonsense = await client.GetAtAsync($"{Root}?is_active=maybe");
        using var all = await client.GetAtAsync(Root);
        using var delete = await client.DeleteAtAsync($"{Root}/{id}");
        using var gone = await client.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.Created, store.StatusCode);
        Assert.Equal(("SUMMER", "Summer sale", "BUY_X_GET_Y", true, true), (created.GetProperty("code").GetString(), created.GetProperty("name").GetString(), created.GetProperty("type").GetString(), created.GetProperty("is_stackable").GetBoolean(), created.GetProperty("is_active").GetBoolean()));
        Assert.Equal(("kept", 3), (created.GetProperty("rules").GetProperty("custom").GetString(), created.GetProperty("rules").GetProperty("buy_qty").GetInt32()));
        Assert.StartsWith("2026-06-01", created.GetProperty("valid_from").GetString(), StringComparison.Ordinal);
        Assert.Equal(world.Tenant.ToString(), created.GetProperty("tenant_id").GetString());
        Assert.Equal(HttpStatusCode.Created, tier.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(("Renamed", 4, "SUMMER"), (updated.GetProperty("name").GetString(), updated.GetProperty("rules").GetProperty("buy_qty").GetInt32(), updated.GetProperty("code").GetString()));
        Assert.Equal(("FREE_GIFT", JsonValueKind.Null, false, 4), (patched.GetProperty("type").GetString(), patched.GetProperty("valid_to").ValueKind, patched.GetProperty("is_stackable").GetBoolean(), patched.GetProperty("rules").GetProperty("buy_qty").GetInt32()));
        Assert.Equal(["TIER"], (await byType.ReadJsonAsync()).Strings("code"));
        Assert.Equal(["TIER"], (await inactive.ReadJsonAsync()).Strings("code"));
        Assert.Equal(["SUMMER"], (await active.ReadJsonAsync()).Strings("code"));
        Assert.Empty((await nonsense.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Store_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("PromotionInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateAsync(Root, Valid("TAKEN"))).Id();

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var duplicate = await client.PostAsJsonAsync(Root, Valid("TAKEN"));
        using var fields = await client.PostAsJsonAsync(Root, new { code = new string('c', 41), name = new string('n', 161), type = "NOPE", rules = new { }, valid_to = "2026-01-01" });
        using var rules = await client.PostAsJsonAsync(Root, new { code = "R1", name = "Rules", type = "BUY_X_GET_Y", rules = new { product_id = Guid.CreateVersion7(), gift_product_id = "x", vat_treatment = "MAYBE", buy_qty = 1, pay_qty = 5, discount_percent = 101, tiers = new[] { new { min_amount = -1 } } } });
        using var types = await client.PostAsJsonAsync(Root, new { code = 5, name = new[] { 1 }, type = true, rules = "text", is_stackable = "maybe", valid_from = "tomorrow" });
        using var putNulls = await client.PutAsJsonAsync($"{Root}/{id}", new { code = (string?)null, rules = (object?)null });
        using var ownCode = await client.PutAsJsonAsync($"{Root}/{id}", new { code = "TAKEN" });

        foreach (var response in new[] { empty, duplicate, fields, rules, types, putNulls })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        (await empty.ReadJsonAsync()).AssertErrors("code", "name", "type", "rules");
        Assert.True((await duplicate.ReadJsonAsync()).HasError("code"));
        (await fields.ReadJsonAsync()).AssertErrors("code", "name", "type", "valid_to");
        (await rules.ReadJsonAsync()).AssertErrors("rules.product_id", "rules.gift_product_id", "rules.vat_treatment", "rules.buy_qty", "rules.discount_percent", "rules.tiers.0.min_amount", "rules.tiers.0.discount_percent");
        (await types.ReadJsonAsync()).AssertErrors("code", "name", "type", "rules", "is_stackable", "valid_from");
        (await putNulls.ReadJsonAsync()).AssertErrors("code", "rules");
        Assert.Equal(HttpStatusCode.OK, ownCode.StatusCode);
    }

    [Fact]
    public async Task UnknownPromotion_IsNotFound_AndAnotherTenantsPromotionIsHidden()
    {
        var world = await factory.SeedCatalogWorldAsync("PromotionTenancy");
        var other = await factory.SeedCatalogWorldAsync("PromotionTenancyOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = (await otherClient.CreateAsync(Root, Valid("FOREIGN"))).Id();
        var unknown = Guid.CreateVersion7();

        using var show = await client.GetAtAsync($"{Root}/{foreign}");
        using var put = await client.PutAsJsonAsync($"{Root}/{foreign}", new { name = "x" });
        using var delete = await client.DeleteAtAsync($"{Root}/{foreign}");
        using var showUnknown = await client.GetAtAsync($"{Root}/{unknown}");
        using var patchUnknown = await client.PatchAsJsonAsync($"{Root}/{unknown}", new { name = "x" });
        using var deleteUnknown = await client.DeleteAtAsync($"{Root}/{unknown}");
        using var list = await client.GetAtAsync(Root);
        using var sameCode = await client.PostAsJsonAsync(Root, Valid("FOREIGN"));

        foreach (var response in new[] { show, put, delete, showUnknown, patchUnknown, deleteUnknown })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Empty((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Created, sameCode.StatusCode);
    }

    internal static object Valid(string code) => new { code, name = "Promotion " + code, type = "BUY_X_GET_Y", rules = new { buy_qty = 3, pay_qty = 2 } };
}
