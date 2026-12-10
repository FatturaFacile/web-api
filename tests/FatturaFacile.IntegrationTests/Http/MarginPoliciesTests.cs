// <copyright file="MarginPoliciesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The margin policy endpoints: CRUD, filters, validation and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class MarginPoliciesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/pricing/margin-policies";

    [Fact]
    public async Task Crud_StoresReadsUpdatesAndDeletesAPolicy()
    {
        var world = await factory.SeedCatalogWorldAsync("MarginCrud");
        var product = Guid.CreateVersion7();
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var global = await client.PostAsJsonAsync(Root, new { scope = "GLOBAL", min_margin_percent = 20 });
        using var scoped = await client.PostAsJsonAsync(Root, new { scope = "PRODUCT", scope_id = product, min_margin_percent = -5.5, cost_basis = "AVERAGE_COST", block_on_violation = false, requires_approval_role = "sales_manager" });
        var created = (await scoped.ReadJsonAsync()).GetProperty("data");
        var id = created.Id();
        using var show = await client.GetAtAsync($"{Root}/{id}");
        using var put = await client.PutAsJsonAsync($"{Root}/{id}", new { scope = "PRODUCT", scope_id = product, min_margin_percent = 12.34 });
        var updated = (await put.ReadJsonAsync()).GetProperty("data");
        using var patch = await client.PatchAsJsonAsync($"{Root}/{id}", new { scope = "CATEGORY", scope_id = product, cost_basis = (string?)null, requires_approval_role = (string?)null, block_on_violation = true });
        var patched = (await patch.ReadJsonAsync()).GetProperty("data");
        using var byScope = await client.GetAtAsync($"{Root}?scope=GLOBAL");
        using var byScopeId = await client.GetAtAsync($"{Root}?scope_id={product}");
        using var all = await client.GetAtAsync(Root);
        using var delete = await client.DeleteAtAsync($"{Root}/{id}");
        using var gone = await client.GetAtAsync($"{Root}/{id}");

        var defaults = (await global.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, global.StatusCode);
        Assert.Equal(("GLOBAL", "20.00", "LAST_PURCHASE_COST", true, JsonValueKind.Null), (defaults.GetProperty("scope").GetString(), defaults.GetProperty("min_margin_percent").GetString(), defaults.GetProperty("cost_basis").GetString(), defaults.GetProperty("block_on_violation").GetBoolean(), defaults.GetProperty("requires_approval_role").ValueKind));
        Assert.Equal(HttpStatusCode.Created, scoped.StatusCode);
        Assert.Equal(("PRODUCT", product.ToString(), "-5.50", "AVERAGE_COST", false, "sales_manager"), (created.GetProperty("scope").GetString(), created.GetProperty("scope_id").GetString(), created.GetProperty("min_margin_percent").GetString(), created.GetProperty("cost_basis").GetString(), created.GetProperty("block_on_violation").GetBoolean(), created.GetProperty("requires_approval_role").GetString()));
        Assert.Equal(world.Tenant.ToString(), created.GetProperty("tenant_id").GetString());
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(("12.34", "AVERAGE_COST"), (updated.GetProperty("min_margin_percent").GetString(), updated.GetProperty("cost_basis").GetString()));
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
        Assert.Equal(("CATEGORY", "LAST_PURCHASE_COST", true, JsonValueKind.Null), (patched.GetProperty("scope").GetString(), patched.GetProperty("cost_basis").GetString(), patched.GetProperty("block_on_violation").GetBoolean(), patched.GetProperty("requires_approval_role").ValueKind));
        Assert.Equal(["GLOBAL"], (await byScope.ReadJsonAsync()).Strings("scope"));
        Assert.Equal(["CATEGORY"], (await byScopeId.ReadJsonAsync()).Strings("scope"));
        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Store_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("MarginInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateAsync(Root, new { scope = "GLOBAL", min_margin_percent = 10 })).Id();

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var rules = await client.PostAsJsonAsync(Root, new { scope = "SHOP", min_margin_percent = 101, cost_basis = "GUESS", requires_approval_role = new string('r', 41) });
        using var low = await client.PostAsJsonAsync(Root, new { scope = "GLOBAL", min_margin_percent = -100.5 });
        using var noScopeId = await client.PostAsJsonAsync(Root, new { scope = "PRODUCT", min_margin_percent = 5 });
        using var types = await client.PostAsJsonAsync(Root, new { scope = 5, scope_id = "x", min_margin_percent = "abc", block_on_violation = "maybe" });
        using var nullBlock = await client.PostAsJsonAsync(Root, new { scope = "GLOBAL", min_margin_percent = 5, block_on_violation = (bool?)null });
        using var putNulls = await client.PutAsJsonAsync($"{Root}/{id}", new { scope = (string?)null, min_margin_percent = (decimal?)null });

        foreach (var response in new[] { empty, rules, low, noScopeId, types, nullBlock, putNulls })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var required = await empty.ReadJsonAsync();
        required.AssertErrors("scope", "min_margin_percent", "scope_id");
        var errors = await rules.ReadJsonAsync();
        errors.AssertErrors("scope", "min_margin_percent", "cost_basis", "requires_approval_role");
        Assert.True((await low.ReadJsonAsync()).HasError("min_margin_percent"));
        Assert.True((await noScopeId.ReadJsonAsync()).HasError("scope_id"));
        var typed = await types.ReadJsonAsync();
        typed.AssertErrors("scope_id", "min_margin_percent", "block_on_violation");
        Assert.True((await nullBlock.ReadJsonAsync()).HasError("block_on_violation"));
        var nulls = await putNulls.ReadJsonAsync();
        nulls.AssertErrors("scope", "min_margin_percent");
    }

    [Fact]
    public async Task UnknownPolicy_IsNotFound_AndAnotherTenantsPolicyIsHidden()
    {
        var world = await factory.SeedCatalogWorldAsync("MarginTenancy");
        var other = await factory.SeedCatalogWorldAsync("MarginTenancyOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = (await otherClient.CreateAsync(Root, new { scope = "GLOBAL", min_margin_percent = 30 })).Id();
        var unknown = Guid.CreateVersion7();

        using var show = await client.GetAtAsync($"{Root}/{foreign}");
        using var put = await client.PutAsJsonAsync($"{Root}/{foreign}", new { scope = "GLOBAL", min_margin_percent = 1 });
        using var delete = await client.DeleteAtAsync($"{Root}/{foreign}");
        using var showUnknown = await client.GetAtAsync($"{Root}/{unknown}");
        using var patchUnknown = await client.PatchAsJsonAsync($"{Root}/{unknown}", new { scope = "GLOBAL", min_margin_percent = 1 });
        using var deleteUnknown = await client.DeleteAtAsync($"{Root}/{unknown}");
        using var list = await client.GetAtAsync(Root);

        foreach (var response in new[] { show, put, delete, showUnknown, patchUnknown, deleteUnknown })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Empty((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }
}
