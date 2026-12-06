// <copyright file="CommissionsCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.CommissionsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CommissionsCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        foreach (var path in new[] { StatementsRoot, $"{TargetsRoot}/attainment?from=2026-03-01&to=2026-03-31" })
        {
            using var read = await client.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, read.StatusCode);
        }

        foreach (var path in new[] { AccrueRoute, StatementsRoot, $"{StatementsRoot}/{id}/approve", $"{StatementsRoot}/{id}/post", $"{StatementsRoot}/{id}/paid", TargetsRoot, TeamsRoot })
        {
            using var write = await client.PostAsJsonAsync(path, new { });
            Assert.Equal(HttpStatusCode.Unauthorized, write.StatusCode);
        }

        using var settings = await client.PutAsJsonAsync(SettingsRoot, new { });
        Assert.Equal(HttpStatusCode.Unauthorized, settings.StatusCode);
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var list = await client.GetAtAsync(StatementsRoot);
        using var attainment = await client.GetAtAsync($"{TargetsRoot}/attainment?from=2026-03-01&to=2026-03-31");
        using var accrue = await client.PostAsJsonAsync(AccrueRoute, Period());
        using var settings = await client.PutAsJsonAsync(SettingsRoot, new { });

        Assert.Equal(HttpStatusCode.Forbidden, list.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, attainment.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, accrue.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, settings.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComReader");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = Guid.CreateVersion7();

        using var list = await client.GetAtAsync(StatementsRoot);
        using var attainment = await client.GetAtAsync($"{TargetsRoot}/attainment?from=2026-03-01&to=2026-03-31");
        using var accrue = await client.PostAsJsonAsync(AccrueRoute, Period());
        using var team = await client.PostAsJsonAsync(TeamsRoot, new { name = "North" });
        using var approve = await client.PostAsJsonAsync($"{StatementsRoot}/{id}/approve", new { });
        using var settings = await client.PutAsJsonAsync(SettingsRoot, new { });

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, attainment.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, accrue.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, team.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, approve.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, settings.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var accrue = await client.PostAsJsonAsync(AccrueRoute, new { });
        using var team = await client.PostAsJsonAsync(TeamsRoot, new { });
        using var approve = await client.PostAsJsonAsync($"{StatementsRoot}/{id}/approve", new { });
        using var settings = await client.PutAsJsonAsync(SettingsRoot, new { });

        Assert.Equal(419, (int)accrue.StatusCode);
        Assert.Equal(419, (int)team.StatusCode);
        Assert.Equal(419, (int)approve.StatusCode);
        Assert.Equal(419, (int)settings.StatusCode);
    }

    [Fact]
    public async Task Post_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComIdem");
        var rita = await factory.AddRepresentativeAsync(world.Tenant, 10m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "com-" + Guid.NewGuid().ToString("N");
        var body = new { sales_representative_id = rita, period_start = "2026-03-01", period_end = "2026-03-31", target_amount = 100, currency = "EUR" };

        using var first = await client.PostIdempotentAsync(TargetsRoot, body, key);
        using var replay = await client.PostIdempotentAsync(TargetsRoot, body, key);
        using var different = await client.PostIdempotentAsync(TargetsRoot, new { sales_representative_id = rita, period_start = "2026-03-01", period_end = "2026-03-31", target_amount = 200, currency = "EUR" }, key);
        var rows = await client.GetDataAsync($"{TargetsRoot}/attainment?from=2026-03-01&to=2026-03-31");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Equal(1, rows.GetArrayLength());
    }
}
