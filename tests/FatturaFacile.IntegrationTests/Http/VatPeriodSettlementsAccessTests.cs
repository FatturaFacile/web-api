// <copyright file="VatPeriodSettlementsAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.VatPeriodTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class VatPeriodSettlementsAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("VpIdem");
        var key = "vp-" + Guid.NewGuid().ToString("N");
        var body = new { period_type = "monthly", year = 2026, period = 3 };

        using var first = await world.Client.PostIdempotentAsync(VatPeriodSettlementsRoot, body, key);
        using var replay = await world.Client.PostIdempotentAsync(VatPeriodSettlementsRoot, body, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Periods_OfAnotherTenantAreInvisible()
    {
        using var world = await factory.SeedVatWorldAsync("VpIsolation");
        using var other = await factory.SeedVatWorldAsync("VpIsolationOther");
        var id = (await other.Client.LockMonthAsync(3)).Id();

        var list = await world.Client.ReadDataAsync(VatPeriodSettlementsRoot);
        var statuses = new List<HttpStatusCode>();
        foreach (var suffix in new[] { string.Empty, "/export-pdf", "/export-xml" })
        {
            using var response = await world.Client.GetAtAsync($"{VatPeriodSettlementsRoot}/{id}{suffix}");
            statuses.Add(response.StatusCode);
        }

        Assert.Equal(0, list.GetArrayLength());
        Assert.All(statuses, s => Assert.Equal(HttpStatusCode.NotFound, s));
    }

    [Fact]
    public async Task EveryEndpoint_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("VpAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = Guid.NewGuid();
        (HttpMethod Method, string Path)[] endpoints =
        [
            (HttpMethod.Get, VatPeriodSettlementsRoot),
            (HttpMethod.Post, VatPeriodSettlementsRoot),
            (HttpMethod.Post, VatPeriodSettlementsRoot + "/preview"),
            (HttpMethod.Get, $"{VatPeriodSettlementsRoot}/{id}"),
            (HttpMethod.Get, $"{VatPeriodSettlementsRoot}/{id}/export-pdf"),
            (HttpMethod.Get, $"{VatPeriodSettlementsRoot}/{id}/export-xml"),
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

        using var store = await client.PostAsJsonAsync(VatPeriodSettlementsRoot, new { period_type = "monthly", year = 2026, period = 3 });
        using var preview = await client.PostAsJsonAsync(VatPeriodSettlementsRoot + "/preview", new { period_type = "monthly", year = 2026, period = 3 });

        Assert.Equal([419, 419], [(int)store.StatusCode, (int)preview.StatusCode]);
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
