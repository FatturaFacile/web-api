// <copyright file="LedgerUsTaxAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.EnasarcoTestSupport;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;
using static FatturaFacile.IntegrationTests.Support.UsTaxTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerUsTaxAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string AnyId = Guid.NewGuid().ToString();

    [Fact]
    public async Task JurisdictionCreate_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("UtIdemPost");
        var key = "ut-post-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.PostIdempotentAsync(UsTaxJurisdictionsRoot, JurisdictionBody("IDEM"), key);
        using var replay = await world.Client.PostIdempotentAsync(UsTaxJurisdictionsRoot, JurisdictionBody("IDEM"), key);
        var list = await world.Client.ReadDataAsync(UsTaxJurisdictionsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task NexusUpdate_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("UtIdemPut");
        var nexus = await world.Client.CreateNexusAsync(NexusBody());
        var key = "ut-put-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.PutIdempotentJsonAsync($"{UsTaxNexusRoot}/{nexus.Id()}", new { nexus_type = "economic" }, key);
        using var replay = await world.Client.PutIdempotentJsonAsync($"{UsTaxNexusRoot}/{nexus.Id()}", new { nexus_type = "economic" }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task RateDelete_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("UtIdemDelete");
        var jurisdiction = (await world.Client.CreateJurisdictionAsync(JurisdictionBody("IDEL"))).Id();
        var rate = await world.Client.CreateRateAsync(jurisdiction, RateBody());
        var key = "ut-delete-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.DeleteIdempotentAsync($"{UsTaxRatesRoot}/{rate.Id()}", key);
        using var replay = await world.Client.DeleteIdempotentAsync($"{UsTaxRatesRoot}/{rate.Id()}", key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task EveryEndpoint_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("UtAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        (HttpMethod Method, string Path, object Body)[] endpoints =
        [
            (HttpMethod.Get, UsTaxJurisdictionsRoot, new { }),
            (HttpMethod.Post, UsTaxJurisdictionsRoot, new { }),
            (HttpMethod.Put, $"{UsTaxJurisdictionsRoot}/{AnyId}", new { }),
            (HttpMethod.Delete, $"{UsTaxJurisdictionsRoot}/{AnyId}", new { }),
            (HttpMethod.Post, $"{UsTaxJurisdictionsRoot}/{AnyId}/rates", new { }),
            (HttpMethod.Put, $"{UsTaxRatesRoot}/{AnyId}", new { }),
            (HttpMethod.Delete, $"{UsTaxRatesRoot}/{AnyId}", new { }),
            (HttpMethod.Get, UsTaxNexusRoot, new { }),
            (HttpMethod.Post, UsTaxNexusRoot, new { }),
            (HttpMethod.Put, $"{UsTaxNexusRoot}/{AnyId}", new { }),
            (HttpMethod.Delete, $"{UsTaxNexusRoot}/{AnyId}", new { }),
            (HttpMethod.Post, UsTaxCalculateRoot, new { state = "CA", taxable_amount = 1 }),
            (HttpMethod.Get, UsTaxLookupRoot + "?state=CA", new { }),
            (HttpMethod.Post, UsTaxPreloadRoot, new { }),
            (HttpMethod.Get, UsTaxCertificatesRoot, new { }),
            (HttpMethod.Post, UsTaxCertificatesRoot, new { }),
            (HttpMethod.Put, $"{UsTaxCertificatesRoot}/{AnyId}", new { }),
            (HttpMethod.Delete, $"{UsTaxCertificatesRoot}/{AnyId}", new { }),
        ];

        foreach (var (method, path, body) in endpoints)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, await StatusAsync(anonymous, method, path, body));
            Assert.Equal(HttpStatusCode.Forbidden, await StatusAsync(denied, method, path, body));
            Assert.Equal(HttpStatusCode.Forbidden, await StatusAsync(reader, method, path, body));
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryWrite()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        (HttpMethod Method, string Path)[] writes =
        [
            (HttpMethod.Post, UsTaxJurisdictionsRoot),
            (HttpMethod.Put, $"{UsTaxJurisdictionsRoot}/{AnyId}"),
            (HttpMethod.Delete, $"{UsTaxJurisdictionsRoot}/{AnyId}"),
            (HttpMethod.Post, $"{UsTaxJurisdictionsRoot}/{AnyId}/rates"),
            (HttpMethod.Put, $"{UsTaxRatesRoot}/{AnyId}"),
            (HttpMethod.Delete, $"{UsTaxRatesRoot}/{AnyId}"),
            (HttpMethod.Post, UsTaxNexusRoot),
            (HttpMethod.Put, $"{UsTaxNexusRoot}/{AnyId}"),
            (HttpMethod.Delete, $"{UsTaxNexusRoot}/{AnyId}"),
            (HttpMethod.Post, UsTaxCalculateRoot),
            (HttpMethod.Post, UsTaxPreloadRoot),
            (HttpMethod.Post, UsTaxCertificatesRoot),
            (HttpMethod.Put, $"{UsTaxCertificatesRoot}/{AnyId}"),
            (HttpMethod.Delete, $"{UsTaxCertificatesRoot}/{AnyId}"),
        ];

        foreach (var (method, path) in writes)
        {
            Assert.Equal(419, (int)await StatusAsync(client, method, path, new { }));
        }
    }

    private static async Task<HttpStatusCode> StatusAsync(HttpClient client, HttpMethod method, string path, object body)
    {
        using var request = new HttpRequestMessage(method, path);
        if (method != HttpMethod.Get && method != HttpMethod.Delete)
        {
            request.Content = JsonContent.Create(body);
        }

        using var response = await client.SendAsync(request);
        return response.StatusCode;
    }
}
