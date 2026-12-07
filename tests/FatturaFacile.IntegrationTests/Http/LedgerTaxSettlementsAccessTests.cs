// <copyright file="LedgerTaxSettlementsAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;
using static FatturaFacile.IntegrationTests.Support.VatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerTaxSettlementsAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Calculate_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("TsIdem");
        var key = "ts-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.PostIdempotentAsync(TaxSettlementsRoot + "/calculate", new { year = 2026, period = 3 }, key);
        using var replay = await world.Client.PostIdempotentAsync(TaxSettlementsRoot + "/calculate", new { year = 2026, period = 3 }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Post_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("TsIdemPost");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        var settlement = await world.Client.CalculateMonthAsync(3);
        var key = "tsp-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.PostIdempotentAsync($"{TaxSettlementsRoot}/{settlement.Id()}/post", new { }, key);
        using var replay = await world.Client.PostIdempotentAsync($"{TaxSettlementsRoot}/{settlement.Id()}/post", new { }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Settlements_OfAnotherTenantAreInvisible()
    {
        using var world = await factory.SeedVatWorldAsync("TsIsolation");
        using var other = await factory.SeedVatWorldAsync("TsIsolationOther");
        var theirs = await other.Client.CalculateMonthAsync(3);
        var id = theirs.Id();

        var list = await world.Client.ReadDataAsync(TaxSettlementsRoot);
        var statuses = new List<HttpStatusCode>();
        foreach (var suffix in new[] { string.Empty, "/f24", "/lipe", "/statement", "/swiss-xml" })
        {
            using var response = await world.Client.GetAtAsync($"{TaxSettlementsRoot}/{id}{suffix}");
            statuses.Add(response.StatusCode);
        }

        using var post = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{id}/post", new { });
        using var pay = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{id}/pay", new { payment_date = "2026-04-16" });

        Assert.Equal(0, list.GetArrayLength());
        Assert.All(statuses, s => Assert.Equal(HttpStatusCode.NotFound, s));
        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, pay.StatusCode);
    }

    [Fact]
    public async Task EveryEndpoint_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("TsAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = Guid.NewGuid();
        (HttpMethod Method, string Path)[] endpoints =
        [
            (HttpMethod.Get, TaxSettlementsRoot),
            (HttpMethod.Post, TaxSettlementsRoot + "/calculate"),
            (HttpMethod.Get, $"{TaxSettlementsRoot}/{id}"),
            (HttpMethod.Get, $"{TaxSettlementsRoot}/{id}/f24"),
            (HttpMethod.Get, $"{TaxSettlementsRoot}/{id}/lipe"),
            (HttpMethod.Post, $"{TaxSettlementsRoot}/{id}/pay"),
            (HttpMethod.Post, $"{TaxSettlementsRoot}/{id}/post"),
            (HttpMethod.Get, $"{TaxSettlementsRoot}/{id}/statement"),
            (HttpMethod.Get, $"{TaxSettlementsRoot}/{id}/swiss-xml"),
        ];

        foreach (var (method, path) in endpoints)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, await StatusAsync(anonymous, method, path));
            Assert.Equal(HttpStatusCode.Forbidden, await StatusAsync(denied, method, path));
            Assert.Equal(HttpStatusCode.Forbidden, await StatusAsync(reader, method, path));
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var calculate = await client.PostAsJsonAsync(TaxSettlementsRoot + "/calculate", new { year = 2026, period = 3 });
        using var post = await client.PostAsJsonAsync($"{TaxSettlementsRoot}/{Guid.NewGuid()}/post", new { });
        using var pay = await client.PostAsJsonAsync($"{TaxSettlementsRoot}/{Guid.NewGuid()}/pay", new { payment_date = "2026-04-16" });

        Assert.Equal([419, 419, 419], [(int)calculate.StatusCode, (int)post.StatusCode, (int)pay.StatusCode]);
    }

    private static async Task<HttpStatusCode> StatusAsync(HttpClient client, HttpMethod method, string path)
    {
        using var request = new HttpRequestMessage(method, path);
        if (method == HttpMethod.Post)
        {
            request.Content = JsonContent.Create(new { });
        }

        using var response = await client.SendAsync(request);
        return response.StatusCode;
    }
}
