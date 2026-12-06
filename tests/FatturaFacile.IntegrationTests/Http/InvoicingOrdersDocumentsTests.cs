// <copyright file="InvoicingOrdersDocumentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingOrdersDocumentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InvoicingDocumentsTestSupport.OrdersRoot;

    [Fact]
    public async Task StoreShowAndIndex_ReuseTheSalesOrderHandlers()
    {
        var world = await factory.SeedCatalogWorldAsync("InvOrders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, SalesOrdersTestSupport.Body(contact));
        var body = (await created.ReadJsonAsync()).GetProperty("data");
        using var show = await client.GetAtAsync($"{Root}/{body.Id()}");
        using var list = await client.GetAtAsync(Root);
        using var filtered = await client.GetAtAsync(Root + "?status=confirmed");
        using var values = await client.GetAtAsync(Root + "?grid_values=status");
        using var invalid = await client.PostAsJsonAsync(Root, new { });
        using var unknown = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"/api/v1/invoicing/orders/{body.Id()}", created.Headers.Location!.AbsolutePath, StringComparison.Ordinal);
        Assert.Equal(("SO-2026-0001", "draft"), (body.GetProperty("order_number").GetString(), body.GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(0, (await filtered.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("status", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Approve_StoresTheApproverAndTheTime()
    {
        var world = await factory.SeedCatalogWorldAsync("InvOrders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateOrderAsync(contact)).Id();

        using var response = await client.PostAtAsync($"{Root}/{id}/approve");
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("approved", body.GetProperty("status").GetString());
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, body.GetProperty("approved_by").ValueKind);
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, body.GetProperty("approved_at").ValueKind);
    }

    [Fact]
    public async Task Approve_IsForbiddenToNonManagers_AndRefusedForACancelledOrUnknownOrder()
    {
        var world = await factory.SeedCatalogWorldAsync("InvOrders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var accountant = await factory.AddAccountantAsync(world.Tenant, "invo");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var nonManager = await factory.CreateBearerClientAsync(accountant);
        var open = (await owner.CreateOrderAsync(contact)).Id();
        var cancelled = (await owner.CreateOrderAsync(contact)).Id();
        using var cancel = await owner.PostAtAsync($"{Root}/{cancelled}/cancel");

        using var asAccountant = await nonManager.PostAtAsync($"{Root}/{open}/approve");
        using var afterCancel = await owner.PostAtAsync($"{Root}/{cancelled}/approve");
        using var unknown = await owner.PostAtAsync($"{Root}/{Guid.CreateVersion7()}/approve");

        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asAccountant.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, afterCancel.StatusCode);
        Assert.True((await afterCancel.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Cancel_KeepsTheReasonAndDefaultsItToCancelledByUser()
    {
        var world = await factory.SeedCatalogWorldAsync("InvOrders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var withReason = (await client.CreateOrderAsync(contact)).Id();
        var withoutReason = (await client.CreateOrderAsync(contact)).Id();
        var blankReason = (await client.CreateOrderAsync(contact)).Id();

        using var first = await client.PostAtAsync($"{Root}/{withReason}/cancel", new { reason = "customer left" });
        using var second = await client.PostAsync($"{Root}/{withoutReason}/cancel", content: null);
        using var third = await client.PostAtAsync($"{Root}/{blankReason}/cancel", new { reason = "  " });

        var firstBody = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("cancelled", firstBody.GetProperty("status").GetString());
        Assert.Contains("Cancellation reason: customer left", firstBody.GetProperty("notes").GetString(), StringComparison.Ordinal);
        Assert.Contains("Cancellation reason: Cancelled by user", (await second.ReadJsonAsync()).GetProperty("data").GetProperty("notes").GetString(), StringComparison.Ordinal);
        Assert.Contains("Cancellation reason: Cancelled by user", (await third.ReadJsonAsync()).GetProperty("data").GetProperty("notes").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Cancel_RefusesAnInvalidReasonAnOrderThatShippedAndAnUnknownOrder()
    {
        var world = await factory.SeedCatalogWorldAsync("InvOrders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var open = (await client.CreateOrderAsync(contact)).Id();
        var shipped = (await client.CreateConfirmedOrderAsync(contact)).Id();
        using var ship = await client.ShipAsync(shipped);

        using var tooLong = await client.PostAtAsync($"{Root}/{open}/cancel", new { reason = new string('x', 501) });
        using var typed = await client.PostAtAsync($"{Root}/{open}/cancel", new { reason = 5 });
        using var afterShipping = await client.PostAtAsync($"{Root}/{shipped}/cancel", new { reason = "late" });
        using var unknown = await client.PostAtAsync($"{Root}/{Guid.CreateVersion7()}/cancel");

        Assert.Equal(HttpStatusCode.Created, ship.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.True((await tooLong.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, afterShipping.StatusCode);
        Assert.True((await afterShipping.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Reserve_IsAStubUntilWarehousesAreMigrated()
    {
        var world = await factory.SeedCatalogWorldAsync("InvOrders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var open = (await client.CreateConfirmedOrderAsync(contact)).Id();
        var closed = (await client.CreateOrderAsync(contact)).Id();
        using var cancel = await client.PostAtAsync($"{Root}/{closed}/cancel");

        using var withoutWarehouse = await client.PostAtAsync($"{Root}/{open}/reserve");
        using var withWarehouse = await client.PostAtAsync($"{Root}/{open}/reserve", new { warehouse_id = Guid.CreateVersion7() });
        using var afterCancel = await client.PostAtAsync($"{Root}/{closed}/reserve");
        using var unknown = await client.PostAtAsync($"{Root}/{Guid.CreateVersion7()}/reserve");

        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutWarehouse.StatusCode);
        Assert.True((await withoutWarehouse.ReadJsonAsync()).HasError("warehouse_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withWarehouse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, afterCancel.StatusCode);
        Assert.True((await afterCancel.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
