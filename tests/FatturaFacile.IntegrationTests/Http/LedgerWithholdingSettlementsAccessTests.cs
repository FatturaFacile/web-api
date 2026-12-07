// <copyright file="LedgerWithholdingSettlementsAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.WithholdingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerWithholdingSettlementsAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Calculate_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("WsIdem");
        var key = "ws-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.PostIdempotentAsync(WithholdingSettlementsRoot + "/calculate", new { year = 2026, month = 3 }, key);
        using var replay = await world.Client.PostIdempotentAsync(WithholdingSettlementsRoot + "/calculate", new { year = 2026, month = 3 }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Pay_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("WsIdemPay");
        using var calculated = await world.Client.PostAsJsonAsync(WithholdingSettlementsRoot + "/calculate", new { year = 2026, month = 3 });
        var id = (await calculated.ReadJsonAsync()).GetProperty("data").Id();
        var key = "wsp-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.PostIdempotentAsync($"{WithholdingSettlementsRoot}/{id}/pay", new { payment_date = "2026-04-16" }, key);
        using var replay = await world.Client.PostIdempotentAsync($"{WithholdingSettlementsRoot}/{id}/pay", new { payment_date = "2026-04-16" }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Settlements_OfAnotherTenantAreInvisible()
    {
        using var world = await factory.SeedVatWorldAsync("WsIsolation");
        using var other = await factory.SeedVatWorldAsync("WsIsolationOther");
        var supplier = await factory.AddWithholdingSupplierAsync(other.World.Tenant, "Other supplier");
        await factory.AddWithholdingPaymentAsync(other.World.Tenant, supplier, new DateOnly(2026, 3, 10), 1020m);
        using var calculated = await other.Client.PostAsJsonAsync(WithholdingSettlementsRoot + "/calculate", new { year = 2026, month = 3 });
        var id = (await calculated.ReadJsonAsync()).GetProperty("data").Id();

        var list = await world.Client.ReadDataAsync(WithholdingSettlementsRoot);
        using var certification = await world.Client.GetAtAsync(WithholdingSettlementsRoot + "/certification-export?year=2026");
        var statuses = new List<HttpStatusCode>();
        foreach (var suffix in new[] { string.Empty, "/f24" })
        {
            using var response = await world.Client.GetAtAsync($"{WithholdingSettlementsRoot}/{id}{suffix}");
            statuses.Add(response.StatusCode);
        }

        using var pay = await world.Client.PostAsJsonAsync($"{WithholdingSettlementsRoot}/{id}/pay", new { payment_date = "2026-04-16" });
        using var own = await world.Client.PostAsJsonAsync(WithholdingSettlementsRoot + "/calculate", new { year = 2026, month = 3 });

        Assert.Equal(0, list.GetArrayLength());
        Assert.Single((await certification.Content.ReadAsStringAsync()).Split("\r\n", StringSplitOptions.RemoveEmptyEntries));
        Assert.All(statuses, s => Assert.Equal(HttpStatusCode.NotFound, s));
        Assert.Equal(HttpStatusCode.NotFound, pay.StatusCode);
        Assert.Equal(0, (await own.ReadJsonAsync()).GetProperty("data").GetProperty("lines").GetArrayLength());
    }

    [Fact]
    public async Task EveryEndpoint_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("WsAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = Guid.NewGuid();
        (HttpMethod Method, string Path)[] endpoints =
        [
            (HttpMethod.Get, WithholdingSettlementsRoot),
            (HttpMethod.Post, WithholdingSettlementsRoot + "/calculate"),
            (HttpMethod.Get, WithholdingSettlementsRoot + "/certification-export?year=2026"),
            (HttpMethod.Get, $"{WithholdingSettlementsRoot}/{id}"),
            (HttpMethod.Get, $"{WithholdingSettlementsRoot}/{id}/f24"),
            (HttpMethod.Post, $"{WithholdingSettlementsRoot}/{id}/pay"),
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

        using var calculate = await client.PostAsJsonAsync(WithholdingSettlementsRoot + "/calculate", new { year = 2026, month = 3 });
        using var pay = await client.PostAsJsonAsync($"{WithholdingSettlementsRoot}/{Guid.NewGuid()}/pay", new { payment_date = "2026-04-16" });

        Assert.Equal([419, 419], [(int)calculate.StatusCode, (int)pay.StatusCode]);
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
