// <copyright file="SalesOrderStockEndpointsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesOrderStockEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = SalesOrdersTestSupport.Root;

    [Fact]
    public async Task Availability_ReportsEveryLineOfTheOrder()
    {
        var world = await factory.SeedCatalogWorldAsync("Availability");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 3m, 1m);

        using var response = await client.GetAtAsync($"{Root}/{order.Id()}/availability");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(order.Id(), data.GetProperty("sales_order_id").GetString());
        Assert.True(data.GetProperty("fully_available").GetBoolean());
        Assert.Equal(["3.0000", "1.0000"], data.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("quantity_ordered").GetString()));
        Assert.All(data.GetProperty("lines").EnumerateArray(), l => Assert.True(l.GetProperty("fully_available").GetBoolean()));
    }

    [Fact]
    public async Task Availability_WithAWarehouse_IsRefused_AndAnUnknownOrderIsNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("AvailabilityWarehouse");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);

        using var warehouse = await client.GetAtAsync($"{Root}/{order.Id()}/availability?warehouse_id={Guid.CreateVersion7()}");
        using var unknown = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}/availability");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, warehouse.StatusCode);
        Assert.True((await warehouse.ReadJsonAsync()).HasError("warehouse_id"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Reserve_WithoutAWarehouse_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("Reserve");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);

        using var empty = await client.PostAtAsync($"{Root}/{order.Id()}/reserve");
        using var withWarehouse = await client.PostAtAsync($"{Root}/{order.Id()}/reserve", new { warehouse_id = Guid.CreateVersion7() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("warehouse_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withWarehouse.StatusCode);
        Assert.True((await withWarehouse.ReadJsonAsync()).HasError("warehouse_id"));
    }

    [Fact]
    public async Task Reserve_OfAClosedOrAnUnknownOrder_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ReserveClosed");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);
        using var cancel = await client.PostAtAsync($"{Root}/{order.Id()}/cancel", new { reason = "x" });

        using var closed = await client.PostAtAsync($"{Root}/{order.Id()}/reserve");
        using var unknown = await client.PostAtAsync($"{Root}/{Guid.CreateVersion7()}/reserve");

        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        Assert.True((await closed.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Access_IsEnforced()
    {
        var world = await factory.SeedCatalogWorldAsync("StockAccess");
        var other = await factory.SeedCatalogWorldAsync("StockAccessOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await owner.CreateConfirmedOrderAsync(contact);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var anonymousGet = await anonymous.GetAtAsync($"{Root}/{order.Id()}/availability");
        using var deniedGet = await denied.GetAtAsync($"{Root}/{order.Id()}/availability");
        using var deniedPost = await denied.PostAtAsync($"{Root}/{order.Id()}/reserve");
        using var readerGet = await reader.GetAtAsync($"{Root}/{order.Id()}/availability");
        using var readerPost = await reader.PostAtAsync($"{Root}/{order.Id()}/reserve");
        using var intruderGet = await intruder.GetAtAsync($"{Root}/{order.Id()}/availability");
        using var intruderPost = await intruder.PostAtAsync($"{Root}/{order.Id()}/reserve");

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousGet.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedGet.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedPost.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerGet.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerPost.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, intruderGet.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, intruderPost.StatusCode);
    }

    [Fact]
    public async Task Reserve_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var response = await client.PostAtAsync($"{Root}/{Guid.CreateVersion7()}/reserve");

        Assert.Equal(419, (int)response.StatusCode);
    }
}
