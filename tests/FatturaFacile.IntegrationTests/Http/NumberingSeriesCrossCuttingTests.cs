// <copyright file="NumberingSeriesCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class NumberingSeriesCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/invoicing/numbering-series";

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var index = await client.GetAtAsync(Root);
        using var types = await client.GetAtAsync($"{Root}/document-types");
        using var store = await client.PostAsJsonAsync(Root, new { });
        using var update = await client.PutAsJsonAsync($"{Root}/{Guid.CreateVersion7()}", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, index.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, types.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, store.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, update.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyAndPlainMembers_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("SeriesReader");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var series = await owner.CreateAsync(Root, new { document_type = "invoice", fiscal_year = 2040 });

        foreach (var email in new[] { world.ReaderEmail, world.DeniedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var index = await client.GetAtAsync(Root);
            using var types = await client.GetAtAsync($"{Root}/document-types");
            using var store = await client.PostAsJsonAsync(Root, new { document_type = "quote", fiscal_year = 2040 });
            using var put = await client.PutAsJsonAsync($"{Root}/{series.Id()}", new { padding = 6 });

            Assert.Equal(HttpStatusCode.OK, index.StatusCode);
            Assert.Equal(HttpStatusCode.OK, types.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, put.StatusCode);
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var store = await client.PostAsJsonAsync(Root, new { });
        using var put = await client.PutAsJsonAsync($"{Root}/{Guid.CreateVersion7()}", new { });

        Assert.Equal(419, (int)store.StatusCode);
        Assert.Equal(419, (int)put.StatusCode);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("SeriesIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "series-" + Guid.NewGuid().ToString("N");
        var body = new { document_type = "invoice", fiscal_year = 2041 };

        using var first = await client.PostIdempotentAsync(Root, body, key);
        using var replay = await client.PostIdempotentAsync(Root, body, key);
        using var different = await client.PostIdempotentAsync(Root, new { document_type = "quote", fiscal_year = 2041 }, key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Single((await list.ReadJsonAsync()).Strings("document_type"));
    }
}
