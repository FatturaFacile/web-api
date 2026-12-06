// <copyright file="InvoicingDeliveryNotesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingDeliveryNotesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InvoicingDocumentsTestSupport.DeliveryNotesRoot;

    [Fact]
    public async Task Store_CreatesADraftNoteAndTheOrderFollowsItsQuantities()
    {
        var world = await factory.SeedCatalogWorldAsync("InvNotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 5m, 1m);
        var line = order.GetProperty("items")[0].Id();

        using var response = await client.PostAsJsonAsync(Root, new
        {
            sales_order_id = order.Id(),
            carrier_name = "DHL",
            packages_count = 2,
            transport_by = "carrier",
            items = new[] { new { sales_order_item_id = line, quantity = 2m, batch_number = "B1" } },
        });
        var body = (await response.ReadJsonAsync()).GetProperty("data");
        var after = await client.GetOrderAsync(order.Id());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.EndsWith($"/api/v1/invoicing/delivery-notes/{body.Id()}", response.Headers.Location!.AbsolutePath, StringComparison.Ordinal);
        Assert.StartsWith("DDT-", body.GetProperty("ddt_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("draft", "draft", order.Id()), (body.GetProperty("status").GetString(), body.GetProperty("shipping_status").GetString(), body.GetProperty("sales_order_id").GetString()));
        Assert.Equal(("DHL", 2, "carrier"), (body.GetProperty("carrier_name").GetString(), body.GetProperty("packages_count").GetInt32(), body.GetProperty("transport_by").GetString()));
        Assert.Equal(JsonValueKind.Null, body.GetProperty("shipped_at").ValueKind);
        Assert.Equal("2.0000", Assert.Single(body.GetProperty("items").EnumerateArray()).GetProperty("quantity").GetString());
        Assert.Equal("in_fulfillment", after.GetProperty("status").GetString());
        Assert.Equal("2.0000", after.GetProperty("items")[0].GetProperty("quantity_delivered").GetString());
    }

    [Fact]
    public async Task Store_AddsUpARepeatedLineAndRefusesMoreThanTheOpenQuantity()
    {
        var world = await factory.SeedCatalogWorldAsync("InvNotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 5m);
        var line = order.GetProperty("items")[0].Id();

        using var repeated = await client.PostAsJsonAsync(Root, new { sales_order_id = order.Id(), items = new[] { new { sales_order_item_id = line, quantity = 1m }, new { sales_order_item_id = line, quantity = 2m } } });
        using var excess = await client.PostAsJsonAsync(Root, new { sales_order_id = order.Id(), items = new[] { new { sales_order_item_id = line, quantity = 3m } } });

        Assert.Equal(HttpStatusCode.Created, repeated.StatusCode);
        Assert.Equal("3.0000", Assert.Single((await repeated.ReadJsonAsync()).GetProperty("data").GetProperty("items").EnumerateArray()).GetProperty("quantity").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, excess.StatusCode);
        Assert.True((await excess.ReadJsonAsync()).HasError("lines"));
    }

    [Fact]
    public async Task Store_WithInvalidFields_ReportsEveryError()
    {
        var world = await factory.SeedCatalogWorldAsync("InvNotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 5m);
        var line = order.GetProperty("items")[0].Id();

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var typed = await client.PostAsJsonAsync(Root, new { sales_order_id = "x", items = "x", warehouse_id = 5, packages_count = "many" });
        using var unknownOrder = await client.PostAsJsonAsync(Root, new { sales_order_id = Guid.CreateVersion7(), items = new[] { new { sales_order_item_id = Guid.CreateVersion7(), quantity = 1m } } });
        using var badLines = await client.PostAsJsonAsync(Root, new { sales_order_id = order.Id(), transport_by = "drone", items = new object[] { new { quantity = 0m }, new { sales_order_item_id = line, quantity = 1.00001m }, new { sales_order_item_id = line } } });
        using var foreignLine = await client.PostAsJsonAsync(Root, new { sales_order_id = order.Id(), items = new[] { new { sales_order_item_id = Guid.CreateVersion7(), quantity = 1m } } });

        var emptyBody = await empty.ReadJsonAsync();
        var typedBody = await typed.ReadJsonAsync();
        var badBody = await badLines.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("sales_order_id"));
        Assert.True(emptyBody.HasError("items"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        foreach (var field in new[] { "sales_order_id", "items", "warehouse_id", "packages_count" })
        {
            Assert.True(typedBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownOrder.StatusCode);
        Assert.True((await unknownOrder.ReadJsonAsync()).HasError("sales_order_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLines.StatusCode);
        foreach (var field in new[] { "items.0.sales_order_item_id", "items.0.quantity", "items.1.quantity", "items.2.quantity", "transport_by" })
        {
            Assert.True(badBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignLine.StatusCode);
        Assert.True((await foreignLine.ReadJsonAsync()).HasError("items.0.sales_order_item_id"));
    }

    [Fact]
    public async Task Store_ForAnOrderThatCannotBeDelivered_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("InvNotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await client.CreateOrderAsync(contact);

        using var response = await client.PostAsJsonAsync(Root, new { sales_order_id = draft.Id(), items = new[] { new { sales_order_item_id = draft.GetProperty("items")[0].Id(), quantity = 1m } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("sales_order_id"));
    }

    [Fact]
    public async Task DispatchAndConfirm_FollowTheStateMachine()
    {
        var world = await factory.SeedCatalogWorldAsync("InvNotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 2m);
        var id = await client.DraftNoteAsync(order);

        using var earlyConfirm = await client.PostAtAsync($"{Root}/{id}/confirm");
        using var dispatch = await client.PostAtAsync($"{Root}/{id}/dispatch");
        var dispatched = (await dispatch.ReadJsonAsync()).GetProperty("data");
        using var dispatchAgain = await client.PostAtAsync($"{Root}/{id}/dispatch");
        using var confirm = await client.PostAtAsync($"{Root}/{id}/confirm");
        var delivered = (await confirm.ReadJsonAsync()).GetProperty("data");
        using var confirmAgain = await client.PostAtAsync($"{Root}/{id}/confirm");
        var deliveredAgain = (await confirmAgain.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlyConfirm.StatusCode);
        Assert.True((await earlyConfirm.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.OK, dispatch.StatusCode);
        Assert.Equal(("issued", "dispatched"), (dispatched.GetProperty("status").GetString(), dispatched.GetProperty("shipping_status").GetString()));
        Assert.NotEqual(JsonValueKind.Null, dispatched.GetProperty("shipped_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, dispatchAgain.StatusCode);
        Assert.True((await dispatchAgain.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.OK, confirm.StatusCode);
        Assert.Equal("delivered", delivered.GetProperty("shipping_status").GetString());
        Assert.NotEqual(JsonValueKind.Null, delivered.GetProperty("delivered_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, confirmAgain.StatusCode);
        Assert.Equal(delivered.GetProperty("delivered_at").GetString(), deliveredAgain.GetProperty("delivered_at").GetString());
    }

    [Fact]
    public async Task DispatchAndConfirm_OfAnUnknownNote_AreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("InvNotes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var dispatch = await client.PostAtAsync($"{Root}/{Guid.CreateVersion7()}/dispatch");
        using var confirm = await client.PostAtAsync($"{Root}/{Guid.CreateVersion7()}/confirm");
        using var show = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.NotFound, dispatch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
    }

    [Fact]
    public async Task IndexAndShow_ReuseTheDeliveryNoteHandlers()
    {
        var world = await factory.SeedCatalogWorldAsync("InvNotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 2m);
        var id = await client.DraftNoteAsync(order);

        using var list = await client.GetAtAsync(Root);
        using var values = await client.GetAtAsync(Root + "?grid_values=status");
        using var show = await client.GetAtAsync($"{Root}/{id}");

        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("status", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(id, (await show.ReadJsonAsync()).GetProperty("data").Id());
    }
}
