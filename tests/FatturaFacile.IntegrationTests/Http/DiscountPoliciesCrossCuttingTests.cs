// <copyright file="DiscountPoliciesCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class DiscountPoliciesCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/sales/discount-policies";

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var index = await client.GetAtAsync(Root);
        using var store = await client.PostAsJsonAsync(Root, new { });
        using var show = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.Unauthorized, index.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, store.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, show.StatusCode);
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("DiscountDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var index = await client.GetAtAsync(Root);
        using var show = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");
        using var store = await client.PostAsJsonAsync(Root, DiscountPoliciesTests.Valid("DENIED"));

        Assert.Equal(HttpStatusCode.Forbidden, index.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("DiscountReader");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var policy = await owner.CreateAsync(Root, DiscountPoliciesTests.Valid("READ"));
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var index = await client.GetAtAsync(Root);
        using var show = await client.GetAtAsync($"{Root}/{policy.Id()}");
        using var store = await client.PostAsJsonAsync(Root, DiscountPoliciesTests.Valid("WRITE"));
        using var patch = await client.PatchAsJsonAsync($"{Root}/{policy.Id()}", new { name = "x" });
        using var delete = await client.DeleteAtAsync($"{Root}/{policy.Id()}");

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, patch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
    }

    [Fact]
    public async Task NonManager_CanReadButEveryWriteIsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("DiscountNonManager");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var policy = await owner.CreateAsync(Root, DiscountPoliciesTests.Valid("MANAGED"));
        using var client = await factory.CreateBearerClientAsync(await factory.AddAccountantAsync(world.Tenant, "DiscountNonManager"));

        using var index = await client.GetAtAsync(Root);
        using var show = await client.GetAtAsync($"{Root}/{policy.Id()}");
        using var store = await client.PostAsJsonAsync(Root, DiscountPoliciesTests.Valid("MINE"));
        using var put = await client.PutAsJsonAsync($"{Root}/{policy.Id()}", new { name = "x" });
        using var patch = await client.PatchAsJsonAsync($"{Root}/{policy.Id()}", new { name = "x" });
        using var delete = await client.DeleteAtAsync($"{Root}/{policy.Id()}");

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, put.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, patch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var store = await client.PostAsJsonAsync(Root, new { });
        using var patch = await client.PatchAsJsonAsync($"{Root}/{Guid.CreateVersion7()}", new { });
        using var delete = await client.DeleteAtAsync($"{Root}/{Guid.CreateVersion7()}");

        Assert.Equal(419, (int)store.StatusCode);
        Assert.Equal(419, (int)patch.StatusCode);
        Assert.Equal(419, (int)delete.StatusCode);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("DiscountIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "policy-" + Guid.NewGuid().ToString("N");
        var body = DiscountPoliciesTests.Valid("IDEM");

        using var first = await client.PostIdempotentAsync(Root, body, key);
        using var replay = await client.PostIdempotentAsync(Root, body, key);
        using var different = await client.PostIdempotentAsync(Root, DiscountPoliciesTests.Valid("OTHER"), key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Single((await list.ReadJsonAsync()).Strings("code"));
    }
}
