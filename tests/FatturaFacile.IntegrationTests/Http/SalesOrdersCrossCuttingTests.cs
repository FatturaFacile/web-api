// <copyright file="SalesOrdersCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesOrdersCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = SalesOrdersTestSupport.Root;

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        using var index = await anonymous.GetAtAsync(Root);
        using var show = await anonymous.GetAtAsync($"{Root}/{id}");
        using var store = await anonymous.PostAsJsonAsync(Root, new { });
        using var delete = await anonymous.DeleteAtAsync($"{Root}/{id}");
        using var confirm = await anonymous.PostAsJsonAsync($"{Root}/{id}/confirm", new { });
        using var cancel = await anonymous.PostAsJsonAsync($"{Root}/{id}/cancel", new { });
        using var lines = await anonymous.GetAtAsync(SalesOrdersTestSupport.LinesRoot);

        Assert.Equal(HttpStatusCode.Unauthorized, index.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, show.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, store.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, lines.StatusCode);
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("OrdersGuard");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var id = Guid.CreateVersion7();

        using var index = await denied.GetAtAsync(Root);
        using var show = await denied.GetAtAsync($"{Root}/{id}");
        using var store = await denied.PostAsJsonAsync(Root, new { });
        using var lines = await denied.GetAtAsync(SalesOrdersTestSupport.LinesRoot);

        Assert.Equal(HttpStatusCode.Forbidden, index.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, lines.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyRole_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("OrdersGuard");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await owner.CreateOrderAsync(contact)).Id();

        using var index = await reader.GetAtAsync(Root);
        using var show = await reader.GetAtAsync($"{Root}/{id}");
        using var lines = await reader.GetAtAsync(SalesOrdersTestSupport.LinesRoot);
        using var store = await reader.PostAsJsonAsync(Root, SalesOrdersTestSupport.Body(contact));
        using var patch = await reader.PatchAsJsonAsync($"{Root}/{id}", new { notes = "x" });
        using var delete = await reader.DeleteAtAsync($"{Root}/{id}");
        using var confirm = await reader.PostAsJsonAsync($"{Root}/{id}/confirm", new { });
        using var cancel = await reader.PostAsJsonAsync($"{Root}/{id}/cancel", new { reason = "x" });

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.OK, lines.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, patch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, cancel.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var withoutToken = await client.PostAsJsonAsync(Root, new { });
        using var withoutTokenDelete = await client.DeleteAtAsync($"{Root}/{Guid.CreateVersion7()}");
        using var withoutTokenCancel = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/cancel", new { });
        using var request = new HttpRequestMessage(HttpMethod.Post, Root) { Content = JsonContent.Create(new { }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(419, (int)withoutTokenDelete.StatusCode);
        Assert.Equal(419, (int)withoutTokenCancel.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withToken.StatusCode);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("OrdersIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "order-" + Guid.NewGuid().ToString("N");
        var body = SalesOrdersTestSupport.Body(contact);

        using var first = await client.PostIdempotentAsync(Root, body, key);
        using var replay = await client.PostIdempotentAsync(Root, body, key);
        using var reused = await client.PostIdempotentAsync(Root, SalesOrdersTestSupport.Body(contact, description: "Other"), key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").Id(),
            (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Confirm_WithAnIdempotencyKey_ConfirmsOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("OrdersIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(contact)).Id();
        var key = "confirm-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync($"{Root}/{id}/confirm", new { }, key);
        using var replay = await client.PostIdempotentAsync($"{Root}/{id}/confirm", new { }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
    }

    [Fact]
    public async Task OtherTenants_CannotSeeOrChangeTheOrder()
    {
        var world = await factory.SeedCatalogWorldAsync("OrdersOwner");
        var other = await factory.SeedCatalogWorldAsync("OrdersOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = (await owner.CreateOrderAsync(contact)).Id();

        using var show = await intruder.GetAtAsync($"{Root}/{id}");
        using var patch = await intruder.PatchAsJsonAsync($"{Root}/{id}", new { notes = "x" });
        using var delete = await intruder.DeleteAtAsync($"{Root}/{id}");
        using var confirm = await intruder.PostAsJsonAsync($"{Root}/{id}/confirm", new { });
        using var cancel = await intruder.PostAsJsonAsync($"{Root}/{id}/cancel", new { reason = "x" });
        using var list = await intruder.GetAtAsync(Root);
        using var lines = await intruder.GetAtAsync(SalesOrdersTestSupport.LinesRoot);
        using var foreignContactStore = await owner.PostAsJsonAsync(Root, SalesOrdersTestSupport.Body(foreignContact));

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, patch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(0, (await lines.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignContactStore.StatusCode);
    }

    [Fact]
    public async Task Numbering_IsIndependentPerTenantAndSeries()
    {
        var world = await factory.SeedCatalogWorldAsync("OrdersNumbering");
        var other = await factory.SeedCatalogWorldAsync("OrdersNumbering");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var otherContact = await factory.AddContactAsync(other.Tenant, "Beta");
        using var one = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var two = await factory.CreateBearerClientAsync(other.OwnerEmail);

        var a1 = await one.CreateOrderAsync(contact);
        var b1 = await two.CreateOrderAsync(otherContact);
        var a2 = await one.CreateOrderAsync(contact);
        var a3 = await one.CreateOrderAsync(contact, "2027-01-05");

        Assert.Equal("SO-2026-0001", a1.GetProperty("order_number").GetString());
        Assert.Equal("SO-2026-0001", b1.GetProperty("order_number").GetString());
        Assert.Equal("SO-2026-0002", a2.GetProperty("order_number").GetString());
        Assert.Equal("SO-2027-0001", a3.GetProperty("order_number").GetString());
    }
}
