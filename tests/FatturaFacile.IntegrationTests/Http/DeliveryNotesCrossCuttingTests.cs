// <copyright file="DeliveryNotesCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class DeliveryNotesCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = DeliveryNotesTestSupport.Root;

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7().ToString();

        using var index = await anonymous.GetAtAsync(Root);
        using var show = await anonymous.GetAtAsync($"{Root}/{id}");
        using var delete = await anonymous.DeleteAtAsync($"{Root}/{id}");
        using var ship = await anonymous.ShipAsync(id);

        Assert.Equal(HttpStatusCode.Unauthorized, index.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, show.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, ship.StatusCode);
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("NotesGuard");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var id = Guid.CreateVersion7().ToString();

        using var index = await denied.GetAtAsync(Root);
        using var show = await denied.GetAtAsync($"{Root}/{id}");
        using var delete = await denied.DeleteAtAsync($"{Root}/{id}");
        using var ship = await denied.ShipAsync(id);

        Assert.Equal(HttpStatusCode.Forbidden, index.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ship.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyRole_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("NotesGuard");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var order = await owner.CreateConfirmedOrderAsync(contact, 4m);
        var id = (await owner.ShipOkAsync(order.Id(), new { lines = new Dictionary<string, decimal> { [order.GetProperty("items")[0].Id()] = 1m } })).Id();

        using var index = await reader.GetAtAsync(Root);
        using var show = await reader.GetAtAsync($"{Root}/{id}");
        using var delete = await reader.DeleteAtAsync($"{Root}/{id}");
        using var ship = await reader.ShipAsync(order.Id());

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ship.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7().ToString();

        using var withoutTokenShip = await client.ShipAsync(id);
        using var withoutTokenDelete = await client.DeleteAtAsync($"{Root}/{id}");
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{SalesOrdersTestSupport.Root}/{id}/delivery-notes") { Content = JsonContent.Create(new { }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutTokenShip.StatusCode);
        Assert.Equal(419, (int)withoutTokenDelete.StatusCode);
        Assert.NotEqual(419, (int)withToken.StatusCode);
    }

    [Fact]
    public async Task Ship_WithAnIdempotencyKey_ReplaysTheStoredResponseAndShipsOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("NotesIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 4m);
        var path = $"{SalesOrdersTestSupport.Root}/{order.Id()}/delivery-notes";
        var key = "ship-" + Guid.NewGuid().ToString("N");
        var body = new { notes = "Once" };

        using var first = await client.PostIdempotentAsync(path, body, key);
        using var replay = await client.PostIdempotentAsync(path, body, key);
        using var reused = await client.PostIdempotentAsync(path, new { notes = "Other" }, key);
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
    public async Task OtherTenants_CannotSeeChangeOrShipTheirNotesAndOrders()
    {
        var world = await factory.SeedCatalogWorldAsync("NotesOwner");
        var other = await factory.SeedCatalogWorldAsync("NotesOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var order = await owner.CreateConfirmedOrderAsync(contact, 2m);
        var id = (await owner.ShipOkAsync(order.Id(), new { lines = new Dictionary<string, decimal> { [order.GetProperty("items")[0].Id()] = 1m } })).Id();
        var seeded = await factory.SeedNoteAsync(world.Tenant, contact, orderId: null, orderItemId: null, 1m);

        using var show = await intruder.GetAtAsync($"{Root}/{id}");
        using var delete = await intruder.DeleteAtAsync($"{Root}/{seeded}");
        using var ship = await intruder.ShipAsync(order.Id());
        using var list = await intruder.GetAtAsync(Root);
        using var ownerShow = await owner.GetAtAsync($"{Root}/{seeded}");

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, ship.StatusCode);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.OK, ownerShow.StatusCode);
    }

    [Fact]
    public async Task Numbering_IsIndependentPerTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("NotesNumbering");
        var other = await factory.SeedCatalogWorldAsync("NotesNumbering");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var otherContact = await factory.AddContactAsync(other.Tenant, "Beta");
        using var one = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var two = await factory.CreateBearerClientAsync(other.OwnerEmail);

        var a1 = await one.ShipOkAsync((await one.CreateConfirmedOrderAsync(contact)).Id());
        var b1 = await two.ShipOkAsync((await two.CreateConfirmedOrderAsync(otherContact)).Id());
        var a2 = await one.ShipOkAsync((await one.CreateConfirmedOrderAsync(contact)).Id());

        Assert.EndsWith("-0001", a1.GetProperty("ddt_number").GetString(), StringComparison.Ordinal);
        Assert.EndsWith("-0001", b1.GetProperty("ddt_number").GetString(), StringComparison.Ordinal);
        Assert.EndsWith("-0002", a2.GetProperty("ddt_number").GetString(), StringComparison.Ordinal);
    }
}
