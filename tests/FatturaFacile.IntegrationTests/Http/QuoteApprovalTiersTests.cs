// <copyright file="QuoteApprovalTiersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class QuoteApprovalTiersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = CpqTestSupport.Tiers;

    [Fact]
    public async Task Store_CreatesATierAndIndexListsThemByLevel()
    {
        var world = await factory.SeedCatalogWorldAsync("Tiers");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var second = await client.PostAsJsonAsync(Root, CpqTestSupport.TierBody(2, "Director", "admin", 20m));
        using var first = await client.PostAsJsonAsync(Root, CpqTestSupport.TierBody(1));
        using var list = await client.GetAtAsync(Root);
        var created = (await first.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal((1, "Manager", "sales_manager", true), (created.GetProperty("level").GetInt32(), created.GetProperty("name").GetString(), created.GetProperty("approver_role").GetString(), created.GetProperty("is_active").GetBoolean()));
        Assert.Equal(10m, created.GetProperty("max_line_discount_percent").AsDecimal());
        Assert.Equal(15m, created.GetProperty("max_global_discount_percent").AsDecimal());
        Assert.Equal(20m, created.GetProperty("min_margin_percent").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(["Manager", "Director"], (await list.ReadJsonAsync()).Strings("name"));
    }

    [Fact]
    public async Task Store_WithOnlyTheRequiredFieldsLeavesTheLimitsEmpty()
    {
        var world = await factory.SeedCatalogWorldAsync("TiersMinimal");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var tier = await client.CreateAsync(Root, new { level = 3, name = "Basic", approver_role = "owner" });

        Assert.Equal(JsonValueKind.Null, tier.GetProperty("max_line_discount_percent").ValueKind);
        Assert.True(tier.GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Update_ChangesOnlyTheSuppliedFields()
    {
        var world = await factory.SeedCatalogWorldAsync("TiersUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateAsync(Root, CpqTestSupport.TierBody(1))).Id();

        using var rename = await client.PutAsJsonAsync($"{Root}/{id}", new { name = "Renamed" });
        using var relimit = await client.PutAsJsonAsync($"{Root}/{id}", new { max_line_discount_percent = (decimal?)null, is_active = false });
        using var sameLevel = await client.PutAsJsonAsync($"{Root}/{id}", new { level = 1 });
        var tier = (await relimit.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, rename.StatusCode);
        Assert.Equal("Renamed", (await rename.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(JsonValueKind.Null, tier.GetProperty("max_line_discount_percent").ValueKind);
        Assert.Equal(15m, tier.GetProperty("max_global_discount_percent").AsDecimal());
        Assert.False(tier.GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, sameLevel.StatusCode);
    }

    [Fact]
    public async Task Destroy_RemovesTheTierAndFreesItsLevel()
    {
        var world = await factory.SeedCatalogWorldAsync("TiersDelete");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateAsync(Root, CpqTestSupport.TierBody(1))).Id();

        using var delete = await client.DeleteAtAsync($"{Root}/{id}");
        using var again = await client.DeleteAtAsync($"{Root}/{id}");
        using var recreate = await client.PostAsJsonAsync(Root, CpqTestSupport.TierBody(1));
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.Created, recreate.StatusCode);
        Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Store_AndUpdate_WithInvalidFieldsReportEveryError()
    {
        var world = await factory.SeedCatalogWorldAsync("TiersInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateAsync(Root, CpqTestSupport.TierBody(7))).Id();

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var typed = await client.PostAsJsonAsync(Root, new { level = "x", name = 5, approver_role = 5, max_line_discount_percent = "y", is_active = "maybe" });
        using var ranges = await client.PostAsJsonAsync(Root, new { level = 21, name = "N", approver_role = "r", max_line_discount_percent = 101, max_global_discount_percent = -1, min_margin_percent = -101 });
        using var taken = await client.PostAsJsonAsync(Root, CpqTestSupport.TierBody(7));
        using var updateTaken = await client.PutAsJsonAsync($"{Root}/{(await client.CreateAsync(Root, CpqTestSupport.TierBody(8))).Id()}", new { level = 7 });
        var emptyBody = await empty.ReadJsonAsync();
        var typedBody = await typed.ReadJsonAsync();
        var rangeBody = await ranges.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var field in new[] { "level", "name", "approver_role" })
        {
            Assert.True(emptyBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        foreach (var field in new[] { "level", "name", "approver_role", "max_line_discount_percent", "is_active" })
        {
            Assert.True(typedBody.HasError(field), field);
        }

        foreach (var field in new[] { "level", "max_line_discount_percent", "max_global_discount_percent", "min_margin_percent" })
        {
            Assert.True(rangeBody.HasError(field), field);
        }

        Assert.True((await taken.ReadJsonAsync()).HasError("level"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, updateTaken.StatusCode);
        Assert.NotEmpty(id);
    }

    [Fact]
    public async Task Update_AndDestroy_OfAnUnknownTierAreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("TiersMissing");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{Root}/{Guid.CreateVersion7()}";

        using var put = await client.PutAsJsonAsync(path, new { name = "x" });
        using var delete = await client.DeleteAtAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var index = await client.GetAtAsync(Root);
        using var store = await client.PostAsJsonAsync(Root, new { });
        using var put = await client.PutAsJsonAsync($"{Root}/{Guid.CreateVersion7()}", new { });
        using var delete = await client.DeleteAtAsync($"{Root}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.Unauthorized, index.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, store.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, put.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, delete.StatusCode);
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("TiersDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var index = await client.GetAtAsync(Root);
        using var store = await client.PostAsJsonAsync(Root, CpqTestSupport.TierBody(1));

        Assert.Equal(HttpStatusCode.Forbidden, index.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyUserAndNonAdministrator_CanReadButNotConfigureTheLadder()
    {
        var world = await factory.SeedCatalogWorldAsync("TiersRoles");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await owner.CreateAsync(Root, CpqTestSupport.TierBody(1))).Id();
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var accountant = await factory.CreateBearerClientAsync(await factory.AddAccountantAsync(world.Tenant, "TiersRoles"));

        foreach (var client in new[] { reader, accountant })
        {
            using var index = await client.GetAtAsync(Root);
            using var store = await client.PostAsJsonAsync(Root, CpqTestSupport.TierBody(2));
            using var put = await client.PutAsJsonAsync($"{Root}/{id}", new { name = "x" });
            using var delete = await client.DeleteAtAsync($"{Root}/{id}");

            Assert.Equal(HttpStatusCode.OK, index.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, put.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        }
    }

    [Fact]
    public async Task OtherTenants_CannotSeeOrChangeTheLadderAndMayReuseTheLevels()
    {
        var world = await factory.SeedCatalogWorldAsync("TiersOwner");
        var other = await factory.SeedCatalogWorldAsync("TiersOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = (await owner.CreateAsync(Root, CpqTestSupport.TierBody(1))).Id();
        _ = await factory.AddTierAsync(world.Foreign, 9);

        using var put = await intruder.PutAsJsonAsync($"{Root}/{id}", new { name = "x" });
        using var delete = await intruder.DeleteAtAsync($"{Root}/{id}");
        using var theirList = await intruder.GetAtAsync(Root);
        using var sameLevel = await intruder.PostAsJsonAsync(Root, CpqTestSupport.TierBody(1));
        using var ownList = await owner.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Empty((await theirList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Created, sameLevel.StatusCode);
        Assert.Single((await ownList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var store = await client.PostAsJsonAsync(Root, new { });
        using var delete = await client.DeleteAtAsync($"{Root}/{Guid.CreateVersion7()}");

        Assert.Equal(419, (int)store.StatusCode);
        Assert.Equal(419, (int)delete.StatusCode);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("TiersIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "tier-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync(Root, CpqTestSupport.TierBody(1), key);
        using var replay = await client.PostIdempotentAsync(Root, CpqTestSupport.TierBody(1), key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }
}
