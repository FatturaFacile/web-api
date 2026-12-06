// <copyright file="ReceivablesAnalyticsCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReceivablesAnalyticsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ReceivablesAnalyticsCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] ReadPaths =
    [
        $"{Root}/dashboard",
        $"{Root}/aging",
        $"{Root}/dso",
        $"{Root}/provision",
        $"{Root}/provision/postings",
        $"{ReportsRoot}/receivables-aging",
        $"{ReportsRoot}/sales-register?from=2026-01-01&to=2026-01-31",
    ];

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        var responses = await SendEveryEndpointAsync(client);

        Assert.Equal(9, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("RaDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var responses = await SendEveryEndpointAsync(client);

        Assert.Equal(9, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaReader");
        using var client = await factory.CreateBearerClientAsync(seed.World.ReaderEmail);

        foreach (var path in ReadPaths)
        {
            using var read = await client.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        }

        using var rates = await client.PutAsJsonAsync($"{Root}/provision/rates", new { rates = new Dictionary<string, object> { ["current"] = 1 } });
        using var post = await client.PostAsJsonAsync($"{Root}/provision/post", new { });
        var postings = await seed.Client.GetDataAsync($"{Root}/provision/postings");

        Assert.Equal(HttpStatusCode.Forbidden, rates.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, post.StatusCode);
        Assert.Equal(0, postings.GetArrayLength());
    }

    [Fact]
    public async Task SalesUser_ReadsButCannotChangeTheProvision()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaSales");
        var email = await factory.AddUserWithRoleAsync(seed.World.Tenant, SalesRole);
        using var client = await factory.CreateBearerClientAsync(email);

        foreach (var path in ReadPaths)
        {
            using var read = await client.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        }

        using var rates = await client.PutAsJsonAsync($"{Root}/provision/rates", new { rates = new Dictionary<string, object> { ["current"] = 1 } });
        using var post = await client.PostAsJsonAsync($"{Root}/provision/post", new { });
        var provision = await seed.Client.GetDataAsync($"{Root}/provision");
        var postings = await seed.Client.GetDataAsync($"{Root}/provision/postings");

        Assert.Equal(HttpStatusCode.Forbidden, rates.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, post.StatusCode);
        Assert.All(provision.GetProperty("lines").EnumerateArray(), l => Assert.True(l.GetProperty("is_default_rate").GetBoolean()));
        Assert.Equal(0, postings.GetArrayLength());
    }

    [Fact]
    public async Task SalesManager_CanChangeTheProvision()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaSalesManager");
        var email = await factory.AddUserWithRoleAsync(seed.World.Tenant, SalesManagerRole);
        using var client = await factory.CreateBearerClientAsync(email);

        using var rates = await client.PutAsJsonAsync($"{Root}/provision/rates", new { rates = new Dictionary<string, object> { ["current"] = 1 } });
        using var post = await client.PostAsJsonAsync($"{Root}/provision/post", new { });

        Assert.Equal(HttpStatusCode.OK, rates.StatusCode);
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var rates = await client.PutAsJsonAsync($"{Root}/provision/rates", new { rates = new Dictionary<string, object> { ["current"] = 1 } });
        using var post = await client.PostAsJsonAsync($"{Root}/provision/post", new { });

        Assert.Equal(419, (int)rates.StatusCode);
        Assert.Equal(419, (int)post.StatusCode);
    }

    [Fact]
    public async Task Post_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaIdem");
        var key = "ra-" + Guid.NewGuid().ToString("N");

        using var first = await seed.Client.PostIdempotentAsync($"{Root}/provision/post", new { }, key);
        using var replay = await seed.Client.PostIdempotentAsync($"{Root}/provision/post", new { }, key);
        using var different = await seed.Client.PostIdempotentAsync($"{Root}/provision/post", new { currency = "chf" }, key);
        var postings = await seed.Client.GetDataAsync($"{Root}/provision/postings");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").GetProperty("posting").Id(), (await replay.ReadJsonAsync()).GetProperty("data").GetProperty("posting").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Equal(1, postings.GetArrayLength());
    }

    private static async Task<List<HttpResponseMessage>> SendEveryEndpointAsync(HttpClient client)
    {
        List<HttpResponseMessage> responses = [];
        foreach (var path in ReadPaths)
        {
            responses.Add(await client.GetAtAsync(path));
        }

        responses.Add(await client.PutAsJsonAsync($"{Root}/provision/rates", new { rates = new Dictionary<string, object> { ["current"] = 1 } }));
        responses.Add(await client.PostAsJsonAsync($"{Root}/provision/post", new { }));
        return responses;
    }
}
