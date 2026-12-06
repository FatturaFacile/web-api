// <copyright file="DeclarationsOfIntentCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.DeclarationsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class DeclarationsOfIntentCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var index = await client.GetAtAsync(Root);
        using var summary = await client.GetAtAsync($"{Root}/summary?year=2026");
        using var store = await client.PostAsJsonAsync(Root, new { });
        using var delete = await client.DeleteAtAsync($"{Root}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.Unauthorized, index.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, summary.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, store.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, delete.StatusCode);
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("DoiDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var index = await client.GetAtAsync(Root);
        using var summary = await client.GetAtAsync($"{Root}/summary?year=2026");
        using var show = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");
        using var store = await client.PostAsJsonAsync(Root, Body(Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Forbidden, index.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, summary.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("DoiReader");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var declaration = await owner.CreateAsync(Root, Body(contact));
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var index = await client.GetAtAsync(Root);
        using var show = await client.GetAtAsync($"{Root}/{declaration.Id()}");
        using var store = await client.PostAsJsonAsync(Root, Body(contact, "12345678901234567-000002"));
        using var put = await client.PutAsJsonAsync($"{Root}/{declaration.Id()}", Body(contact));
        using var delete = await client.DeleteAtAsync($"{Root}/{declaration.Id()}");

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, put.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var store = await client.PostAsJsonAsync(Root, new { });
        using var put = await client.PutAsJsonAsync($"{Root}/{Guid.CreateVersion7()}", new { });
        using var delete = await client.DeleteAtAsync($"{Root}/{Guid.CreateVersion7()}");

        Assert.Equal(419, (int)store.StatusCode);
        Assert.Equal(419, (int)put.StatusCode);
        Assert.Equal(419, (int)delete.StatusCode);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("DoiIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "doi-" + Guid.NewGuid().ToString("N");
        var body = Body(contact);

        using var first = await client.PostIdempotentAsync(Root, body, key);
        using var replay = await client.PostIdempotentAsync(Root, body, key);
        using var different = await client.PostIdempotentAsync(Root, Body(contact, "12345678901234567-000002"), key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Single((await list.ReadJsonAsync()).Strings("id"));
    }
}
