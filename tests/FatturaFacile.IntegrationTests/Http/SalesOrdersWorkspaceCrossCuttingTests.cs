// <copyright file="SalesOrdersWorkspaceCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesOrdersWorkspaceCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = SalesOrdersWorkspaceTestSupport.Root;

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        using var atp = await anonymous.PostAsJsonAsync($"{Root}/atp-check", new { });
        using var backorders = await anonymous.GetAtAsync($"{Root}/backorders");
        using var ddt = await anonymous.PostAsJsonAsync($"{Root}/{id}/create-ddt", new { });
        using var release = await anonymous.PostAsJsonAsync($"{Root}/{id}/credit-release", new { });
        using var replenish = await anonymous.PostAsJsonAsync($"{Root}/{id}/generate-replenishment", new { });
        using var reevaluate = await anonymous.PostAsJsonAsync($"{Root}/{id}/reevaluate-atp", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, atp.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, backorders.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, ddt.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, release.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, replenish.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, reevaluate.StatusCode);
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("WsGuard");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var id = Guid.CreateVersion7();

        using var atp = await denied.PostAsJsonAsync($"{Root}/atp-check", new { });
        using var backorders = await denied.GetAtAsync($"{Root}/backorders");
        using var ddt = await denied.PostAsJsonAsync($"{Root}/{id}/create-ddt", new { });
        using var release = await denied.PostAsJsonAsync($"{Root}/{id}/credit-release", new { });
        using var replenish = await denied.PostAsJsonAsync($"{Root}/{id}/generate-replenishment", new { });
        using var reevaluate = await denied.PostAsJsonAsync($"{Root}/{id}/reevaluate-atp", new { });

        Assert.Equal(HttpStatusCode.Forbidden, atp.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, backorders.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ddt.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, release.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, replenish.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, reevaluate.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyRole_CanCheckAndListButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("WsReader");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = Guid.CreateVersion7();

        using var atp = await reader.PostAsJsonAsync($"{Root}/atp-check", new { lines = new[] { new { product_id = await factory.AddReferencedProductAsync(), quantity = 1 } } });
        using var backorders = await reader.GetAtAsync($"{Root}/backorders");
        using var ddt = await reader.PostAsJsonAsync($"{Root}/{id}/create-ddt", new { });
        using var release = await reader.PostAsJsonAsync($"{Root}/{id}/credit-release", new { });
        using var replenish = await reader.PostAsJsonAsync($"{Root}/{id}/generate-replenishment", new { });
        using var reevaluate = await reader.PostAsJsonAsync($"{Root}/{id}/reevaluate-atp", new { });

        Assert.Equal(HttpStatusCode.OK, atp.StatusCode);
        Assert.Equal(HttpStatusCode.OK, backorders.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ddt.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, release.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, replenish.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, reevaluate.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var atp = await client.PostAsJsonAsync($"{Root}/atp-check", new { });
        using var ddt = await client.PostAsJsonAsync($"{Root}/{id}/create-ddt", new { });
        using var release = await client.PostAsJsonAsync($"{Root}/{id}/credit-release", new { });
        using var replenish = await client.PostAsJsonAsync($"{Root}/{id}/generate-replenishment", new { });
        using var reevaluate = await client.PostAsJsonAsync($"{Root}/{id}/reevaluate-atp", new { });

        Assert.Equal(419, (int)atp.StatusCode);
        Assert.Equal(419, (int)ddt.StatusCode);
        Assert.Equal(419, (int)release.StatusCode);
        Assert.Equal(419, (int)replenish.StatusCode);
        Assert.Equal(419, (int)reevaluate.StatusCode);
    }

    [Fact]
    public async Task CreateDdt_WithAnIdempotencyKey_ShipsOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("WsIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 2m);
        var key = "ddt-" + Guid.NewGuid().ToString("N");
        var path = $"{Root}/{order.Id()}/create-ddt";

        using var first = await client.PostIdempotentAsync(path, new { }, key);
        using var replay = await client.PostIdempotentAsync(path, new { }, key);
        using var reused = await client.PostIdempotentAsync(path, new { carrier_name = "Other" }, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").Id(),
            (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
    }

    [Fact]
    public async Task CreditRelease_WithAnIdempotencyKey_ReleasesOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("WsIdemRelease");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var orderId = await factory.SeedBlockedOrderAsync(client, world.Tenant, contact);
        var key = "release-" + Guid.NewGuid().ToString("N");
        var path = $"{Root}/{orderId}/credit-release";

        using var first = await client.PostIdempotentAsync(path, new { notes = "Approved" }, key);
        using var replay = await client.PostIdempotentAsync(path, new { notes = "Approved" }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
    }
}
