// <copyright file="DiscountPoliciesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class DiscountPoliciesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/sales/discount-policies";

    [Fact]
    public async Task Crud_StoresReadsUpdatesAndSoftDeletesAPolicy()
    {
        var world = await factory.SeedCatalogWorldAsync("DiscountCrud");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var product = await factory.AddReferencedProductAsync();
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var store = await client.PostAsJsonAsync(Root, new
        {
            code = "SUMMER",
            name = "Summer sale",
            discount_type = "percentage",
            value = 10,
            min_order_amount = 100,
            min_quantity = 2,
            valid_from = "2026-06-01",
            valid_to = "2026-08-31",
            priority = 5,
            is_stackable = true,
            auto_apply = true,
            contact_id = contact,
            rules = new[] { new { product_id = product, min_threshold = 3, discount_percent = 5 } },
        });
        var created = (await store.ReadJsonAsync()).GetProperty("data");
        var id = created.Id();
        using var show = await client.GetAtAsync($"{Root}/{id}");
        using var list = await client.GetAtAsync(Root);
        using var put = await client.PutAsJsonAsync($"{Root}/{id}", new { name = "Summer sale 2026", value = 12, rules = Array.Empty<object>() });
        using var patch = await client.PatchAsJsonAsync($"{Root}/{id}", new { is_active = false });
        var patched = (await patch.ReadJsonAsync()).GetProperty("data");
        using var delete = await client.DeleteAtAsync($"{Root}/{id}");
        using var gone = await client.GetAtAsync($"{Root}/{id}");
        using var listAfter = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, store.StatusCode);
        Assert.Equal(("SUMMER", "Summer sale", "percentage", true, true), (created.GetProperty("code").GetString(), created.GetProperty("name").GetString(), created.GetProperty("discount_type").GetString(), created.GetProperty("auto_apply").GetBoolean(), created.GetProperty("is_stackable").GetBoolean()));
        Assert.Equal(10m, created.GetProperty("value").AsDecimal());
        Assert.Equal(contact.ToString(), created.GetProperty("contact_id").GetString());
        Assert.Single(created.GetProperty("rules").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Contains("SUMMER", (await list.ReadJsonAsync()).Strings("code"));
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
        Assert.Equal(("Summer sale 2026", false), (patched.GetProperty("name").GetString(), patched.GetProperty("is_active").GetBoolean()));
        Assert.Equal(12m, patched.GetProperty("value").AsDecimal());
        Assert.Empty(patched.GetProperty("rules").EnumerateArray());
        Assert.True(delete.StatusCode is HttpStatusCode.OK or HttpStatusCode.NoContent);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.DoesNotContain("SUMMER", (await listAfter.ReadJsonAsync()).Strings("code"));
    }

    [Fact]
    public async Task Store_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("DiscountInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(Root, Valid("TAKEN"));

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var duplicate = await client.PostAsJsonAsync(Root, Valid("TAKEN"));
        using var type = await client.PostAsJsonAsync(Root, new { code = "T1", name = "X", discount_type = "bogus", value = 1 });
        using var negative = await client.PostAsJsonAsync(Root, new { code = "T2", name = "X", discount_type = "percentage", value = -1 });
        using var longCode = await client.PostAsJsonAsync(Root, new { code = new string('c', 51), name = "X", discount_type = "percentage", value = 1 });
        using var validTo = await client.PostAsJsonAsync(Root, new { code = "T3", name = "X", discount_type = "percentage", value = 1, valid_to = "2026-01-01" });
        using var reversed = await client.PostAsJsonAsync(Root, new { code = "T4", name = "X", discount_type = "percentage", value = 1, valid_from = "2026-05-01", valid_to = "2026-04-01" });
        using var contact = await client.PostAsJsonAsync(Root, new { code = "T5", name = "X", discount_type = "percentage", value = 1, contact_id = Guid.CreateVersion7() });
        using var group = await client.PostAsJsonAsync(Root, new { code = "T6", name = "X", discount_type = "percentage", value = 1, rules = new[] { new { customer_group_id = Guid.CreateVersion7(), discount_percent = 1 } } });
        using var malformed = await client.PostAsJsonAsync(Root, new { code = "T7", name = "X", discount_type = "percentage", value = "abc" });

        foreach (var response in new[] { empty, duplicate, type, negative, longCode, validTo, reversed, contact, group, malformed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("code") && emptyBody.HasError("name") && emptyBody.HasError("discount_type") && emptyBody.HasError("value"));
        Assert.True((await duplicate.ReadJsonAsync()).HasError("code"));
        Assert.True((await type.ReadJsonAsync()).HasError("discount_type"));
        Assert.True((await negative.ReadJsonAsync()).HasError("value"));
        Assert.True((await longCode.ReadJsonAsync()).HasError("code"));
        Assert.True((await validTo.ReadJsonAsync()).HasError("valid_to"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("valid_to"));
        Assert.True((await contact.ReadJsonAsync()).HasError("contact_id"));
        Assert.True((await group.ReadJsonAsync()).HasError("rules.0.customer_group_id"));
        Assert.True((await malformed.ReadJsonAsync()).HasError("value"));
    }

    [Fact]
    public async Task UnknownPolicy_IsNotFound_AndAnotherTenantsPolicyIsHidden()
    {
        var world = await factory.SeedCatalogWorldAsync("DiscountTenancy");
        var other = await factory.SeedCatalogWorldAsync("DiscountTenancyOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await otherClient.CreateAsync(Root, Valid("FOREIGN"));
        var unknown = Guid.CreateVersion7();

        using var show = await client.GetAtAsync($"{Root}/{foreign.Id()}");
        using var put = await client.PutAsJsonAsync($"{Root}/{foreign.Id()}", new { name = "Hijack" });
        using var delete = await client.DeleteAtAsync($"{Root}/{foreign.Id()}");
        using var showUnknown = await client.GetAtAsync($"{Root}/{unknown}");
        using var patchUnknown = await client.PatchAsJsonAsync($"{Root}/{unknown}", new { name = "x" });
        using var deleteUnknown = await client.DeleteAtAsync($"{Root}/{unknown}");
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, showUnknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, patchUnknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deleteUnknown.StatusCode);
        Assert.DoesNotContain("FOREIGN", (await list.ReadJsonAsync()).Strings("code"));
    }

    internal static object Valid(string code) => new { code, name = "Policy " + code, discount_type = "percentage", value = 5 };
}
