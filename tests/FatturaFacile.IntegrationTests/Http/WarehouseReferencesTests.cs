// <copyright file="WarehouseReferencesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The warehouse of a sales request must be a warehouse of the tenant: availability, reserve, returns and delivery notes.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class WarehouseReferencesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Orders = SalesOrdersTestSupport.Root;
    private const string Returns = SalesReturnsTestSupport.Root;
    private const string Quotes = QuotesTestSupport.Root;

    [Fact]
    public async Task Availability_EchoesAWarehouseOfTheTenant_AndRefusesAForeignOne()
    {
        var world = await factory.SeedCatalogWorldAsync("WhAvailability");
        var own = await factory.AddWarehouseAsync(world.Tenant);
        var foreign = await factory.AddWarehouseAsync(world.Foreign, "Foreign");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);

        using var ok = await client.GetAtAsync($"{Orders}/{order.Id()}/availability?warehouse_id={own}");
        using var other = await client.GetAtAsync($"{Orders}/{order.Id()}/availability?warehouse_id={foreign}");

        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.Equal(own.ToString(), (await ok.ReadJsonAsync()).GetProperty("data").GetProperty("warehouse_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, other.StatusCode);
        Assert.True((await other.ReadJsonAsync()).HasError("warehouse_id"));
    }

    [Fact]
    public async Task Reserve_WithAWarehouse_ReturnsTheOrderAndReservesNothing()
    {
        var world = await factory.SeedCatalogWorldAsync("WhReserve");
        var own = await factory.AddWarehouseAsync(world.Tenant, primary: true);
        var foreign = await factory.AddWarehouseAsync(world.Foreign, "Foreign");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);

        using var primary = await client.PostAtAsync($"{Orders}/{order.Id()}/reserve");
        using var named = await client.PostAtAsync($"{Orders}/{order.Id()}/reserve", new { warehouse_id = own });
        using var other = await client.PostAtAsync($"{Orders}/{order.Id()}/reserve", new { warehouse_id = foreign });

        Assert.Equal(HttpStatusCode.OK, primary.StatusCode);
        Assert.Equal(order.Id(), (await primary.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.OK, named.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, other.StatusCode);
        Assert.True((await other.ReadJsonAsync()).HasError("warehouse_id"));
    }

    [Fact]
    public async Task Returns_StoreTheWarehouseOnCreateAndReceive_AndRefuseAForeignOne()
    {
        var world = await factory.SeedCatalogWorldAsync("WhReturns");
        var createWarehouse = await factory.AddWarehouseAsync(world.Tenant, "Create");
        var receiveWarehouse = await factory.AddWarehouseAsync(world.Tenant, "Receive");
        var foreign = await factory.AddWarehouseAsync(world.Foreign, "Foreign");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var note = await client.ShipNoteAsync(contact);
        var line = note.GetProperty("items")[0].Id();

        using var refused = await client.PostAsJsonAsync(Returns, new { delivery_note_id = note.Id(), warehouse_id = foreign, reason = "x", items = new[] { new { delivery_note_item_id = line, quantity = 1 } } });
        using var created = await client.PostAsJsonAsync(Returns, new { delivery_note_id = note.Id(), warehouse_id = createWarehouse, reason = "x", items = new[] { new { delivery_note_item_id = line, quantity = 1 } } });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        _ = await client.ActAsync(data.Id(), "approve");
        using var receiveRefused = await client.PostAtAsync($"{Returns}/{data.Id()}/receive", new { warehouse_id = foreign });
        var received = await client.ActAsync(data.Id(), "receive", new { warehouse_id = receiveWarehouse });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.True((await refused.ReadJsonAsync()).HasError("warehouse_id"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(createWarehouse.ToString(), data.GetProperty("warehouse_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, receiveRefused.StatusCode);
        Assert.Equal(receiveWarehouse.ToString(), received.GetProperty("warehouse_id").GetString());
    }

    [Fact]
    public async Task DeliveryNotes_StoreAWarehouseOfTheTenant_AndRefuseAForeignOne()
    {
        var world = await factory.SeedCatalogWorldAsync("WhNotes");
        var own = await factory.AddWarehouseAsync(world.Tenant);
        var foreign = await factory.AddWarehouseAsync(world.Foreign, "Foreign");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);
        var quote = await client.CreateQuoteForConversionAsync(contact);

        using var orderRefused = await client.ShipAsync(order.Id(), new { warehouse_id = foreign });
        using var orderShipped = await client.ShipAsync(order.Id(), new { warehouse_id = own });
        using var quoteRefused = await client.PostAsJsonAsync($"{Quotes}/{quote.Id()}/delivery-note", new { warehouse_id = foreign });
        using var quoteShipped = await client.PostAsJsonAsync($"{Quotes}/{quote.Id()}/delivery-note", new { warehouse_id = own });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, orderRefused.StatusCode);
        Assert.True((await orderRefused.ReadJsonAsync()).HasError("warehouse_id"));
        Assert.Equal(HttpStatusCode.Created, orderShipped.StatusCode);
        Assert.Equal(own.ToString(), (await orderShipped.ReadJsonAsync()).GetProperty("data").GetProperty("warehouse_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, quoteRefused.StatusCode);
        Assert.True((await quoteRefused.ReadJsonAsync()).HasError("warehouse_id"));
        Assert.Equal(HttpStatusCode.Created, quoteShipped.StatusCode);
        Assert.Equal(own.ToString(), (await quoteShipped.ReadJsonAsync()).GetProperty("data").GetProperty("warehouse_id").GetString());
    }
}
