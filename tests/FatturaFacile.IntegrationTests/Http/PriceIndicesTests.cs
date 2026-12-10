// <copyright file="PriceIndicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The price index endpoints: upsert, grid and filters, validation, access and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class PriceIndicesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/price-indices";

    [Fact]
    public async Task Store_CreatesTheRate_AndReplacesItForTheSameIndexAndMonth()
    {
        var world = await factory.SeedInvoicingWorldAsync("PiStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, Rate());
        using var replaced = await client.PostAsJsonAsync(Root, new { index_type = "istat_foi", period = "2026-01", index_value = 121.25 });
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        var first = await DataAsync(created);
        Assert.Equal("120.5000", first.GetProperty("index_value").GetString());
        Assert.Equal("2026-02-15", first.GetProperty("published_at").GetString());
        Assert.Equal("ISTAT bulletin", first.GetProperty("source_reference").GetString());
        Assert.Equal(world.Tenant, first.GetProperty("tenant_id").GetGuid());
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        var second = await DataAsync(replaced);
        Assert.Equal(first.Id(), second.Id());
        Assert.Equal("121.2500", second.GetProperty("index_value").GetString());
        Assert.Equal(JsonValueKind.Null, second.GetProperty("published_at").ValueKind);
        var stored = await DataAsync(list);
        Assert.Equal(1, stored.GetArrayLength());
        Assert.Equal("121.2500", stored[0].GetProperty("index_value").GetString());
        Assert.Equal(JsonValueKind.Null, stored[0].GetProperty("published_at").ValueKind);
    }

    [Fact]
    public async Task Store_ValidatesItsFields()
    {
        var world = await factory.SeedInvoicingWorldAsync("PiInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var rules = await client.PostAsJsonAsync(Root, new { index_type = "none", period = "2026-1", index_value = 0, source_reference = new string('s', 256) });
        using var types = await client.PostAsJsonAsync(Root, new { index_type = 5, period = 2026, index_value = "abc", published_at = "soon" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var required = await empty.ReadJsonAsync();
        Assert.True(required.HasError("index_type") && required.HasError("period") && required.HasError("index_value"));
        var errors = await rules.ReadJsonAsync();
        Assert.True(errors.HasError("index_type") && errors.HasError("period") && errors.HasError("index_value") && errors.HasError("source_reference"));
        var typed = await types.ReadJsonAsync();
        Assert.True(typed.HasError("index_type") && typed.HasError("period") && typed.HasError("index_value") && typed.HasError("published_at"));
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_StoresOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("PiIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "pi-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync(Root, Rate(), key);
        using var replay = await client.PostIdempotentAsync(Root, Rate(), key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal((await DataAsync(first)).Id(), (await DataAsync(replay)).Id());
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.Set<PriceIndexRate>().IgnoreQueryFilters().CountAsync(r => r.TenantId == world.Tenant));
        Assert.Equal(1, stored);
    }

    [Fact]
    public async Task Index_ListsNewestMonthFirst_AndFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("PiGrid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        foreach (var (type, period) in new[] { ("istat_foi", "2026-01"), ("istat_foi", "2026-03"), ("swiss_ipc", "2026-02") })
        {
            using var response = await client.PostAsJsonAsync(Root, Rate(type, period));
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        using var all = await client.GetAtAsync(Root);
        using var byType = await client.GetAtAsync(Root + "?index_type=istat_foi");
        using var byPeriod = await client.GetAtAsync(Root + "?period=2026-02");
        using var paged = await client.GetAtAsync(Root + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Root + "?grid_values=index_type");

        Assert.Equal(["2026-03", "2026-02", "2026-01"], (await all.ReadJsonAsync()).Strings("period"));
        Assert.Equal(["2026-03", "2026-01"], (await byType.ReadJsonAsync()).Strings("period"));
        Assert.Equal(["swiss_ipc"], (await byPeriod.ReadJsonAsync()).Strings("index_type"));
        var page = await paged.ReadJsonAsync();
        Assert.Equal(["2026-02"], page.Strings("period"));
        Assert.Equal(3, page.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Access_IsGuardedByModuleTenantAndAuthentication()
    {
        var world = await factory.SeedInvoicingWorldAsync("PiAccess");
        var other = await factory.SeedInvoicingWorldAsync("PiAccessOther");
        var (_, blockedEmail) = await factory.AddMemberAsync(world.Tenant, "PiBlocked", TenantRoles.Member, "deny:invoicing");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var blocked = await factory.CreateBearerClientAsync(blockedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var seeded = await owner.PostAsJsonAsync(Root, Rate());

        using var write = await reader.PostAsJsonAsync(Root, Rate());
        using var read = await reader.GetAtAsync(Root);
        using var denied = await blocked.GetAtAsync(Root);
        using var deniedWrite = await blocked.PostAsJsonAsync(Root, Rate());
        using var foreign = await stranger.GetAtAsync(Root);
        using var foreignWrite = await stranger.PostAsJsonAsync(Root, Rate(value: 99m));
        using var unauthenticated = await anonymous.GetAtAsync(Root);
        using var ownerList = await owner.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(1, (await DataAsync(read)).GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
        Assert.Equal(0, (await DataAsync(foreign)).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, foreignWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        var mine = await DataAsync(ownerList);
        Assert.Equal(1, mine.GetArrayLength());
        Assert.Equal("120.5000", mine[0].GetProperty("index_value").GetString());
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");

    private static object Rate(string type = "istat_foi", string period = "2026-01", decimal value = 120.5m) =>
        new { index_type = type, period, index_value = value, published_at = "2026-02-15", source_reference = "ISTAT bulletin" };
}
