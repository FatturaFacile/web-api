// <copyright file="DeliveryNotesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class DeliveryNotesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = DeliveryNotesTestSupport.Root;

    [Fact]
    public async Task ShipOrder_CreatesAndIssuesTheNoteAndShipsTheOrder()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);

        using var response = await client.ShipAsync(order.Id());
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.StartsWith("DDT-", body.GetProperty("ddt_number").GetString(), StringComparison.Ordinal);
        Assert.EndsWith("-0001", body.GetProperty("ddt_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("issued", "dispatched", "outbound_sale", order.Id()), (body.GetProperty("status").GetString(), body.GetProperty("shipping_status").GetString(), body.GetProperty("type").GetString(), body.GetProperty("sales_order_id").GetString()));
        Assert.Equal(("Vendita", "A vista", 1), (body.GetProperty("transport_reason").GetString(), body.GetProperty("goods_appearance").GetString(), body.GetProperty("packages_count").GetInt32()));
        Assert.False(body.GetProperty("show_prices").GetBoolean());
        Assert.NotEqual(JsonValueKind.Null, body.GetProperty("shipped_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, body.GetProperty("departure_time").ValueKind);
        Assert.False(body.TryGetProperty("contact", out _));
        var line = Assert.Single(body.GetProperty("items").EnumerateArray());
        Assert.Equal("2.0000", line.GetProperty("quantity").GetString());
        Assert.Equal(order.GetProperty("items")[0].Id(), line.GetProperty("sales_order_item_id").GetString());
        Assert.False(line.TryGetProperty("unit_price", out _));
        Assert.False(line.TryGetProperty("tax_rate", out _));

        var shipped = await client.GetOrderAsync(order.Id());
        Assert.Equal(("shipped", "fulfilled"), (shipped.GetProperty("status").GetString(), shipped.GetProperty("fulfillment_status").GetString()));
        Assert.Equal("2.0000", shipped.GetProperty("items")[0].GetProperty("quantity_delivered").GetString());
    }

    [Fact]
    public async Task ShipOrder_InPartsKeepsTheBackorderUntilEverythingLeft()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 5m, 1m);
        var firstLine = order.GetProperty("items")[0].Id();

        var first = await client.ShipOkAsync(order.Id(), new { lines = new Dictionary<string, decimal> { [firstLine] = 2m } });
        var partial = await client.GetOrderAsync(order.Id());
        var second = await client.ShipOkAsync(order.Id());
        var complete = await client.GetOrderAsync(order.Id());
        using var third = await client.ShipAsync(order.Id());

        Assert.Equal(["2.0000"], first.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("quantity").GetString()));
        Assert.Equal(("in_fulfillment", "partial"), (partial.GetProperty("status").GetString(), partial.GetProperty("fulfillment_status").GetString()));
        Assert.Equal(["3.0000", "1.0000"], second.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("quantity").GetString()));
        Assert.EndsWith("-0002", second.GetProperty("ddt_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("shipped", "fulfilled"), (complete.GetProperty("status").GetString(), complete.GetProperty("fulfillment_status").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, third.StatusCode);
        Assert.True((await third.ReadJsonAsync()).HasError("lines"));
    }

    [Fact]
    public async Task ShipOrder_WithTransportDataStoresItAndShowsThePrices()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);

        var note = await client.ShipOkAsync(order.Id(), new
        {
            lines = Array.Empty<decimal>(),
            transport_reason = "Reso",
            goods_appearance = "Scatole",
            packages_count = 3,
            gross_weight_kg = 12.5,
            net_weight_kg = 10.125,
            carrier_name = "DHL",
            carrier_license_plate = "AB123CD",
            departure_time = "2026-03-02 08:30:00",
            shipping_terms = "EXW",
            transport_by = "carrier",
            courier = "DHL Express",
            tracking_number = "TRK-1",
            shipping_address = "Via Roma 1, Lugano",
            show_prices = true,
            notes = "Fragile",
        });

        Assert.Equal(("Reso", "Scatole", 3), (note.GetProperty("transport_reason").GetString(), note.GetProperty("goods_appearance").GetString(), note.GetProperty("packages_count").GetInt32()));
        Assert.Equal(("12.50", "10.13"), (note.GetProperty("gross_weight_kg").GetString(), note.GetProperty("net_weight_kg").GetString()));
        Assert.Equal(("DHL", "AB123CD", "EXW", "carrier"), (note.GetProperty("carrier_name").GetString(), note.GetProperty("carrier_license_plate").GetString(), note.GetProperty("shipping_terms").GetString(), note.GetProperty("transport_by").GetString()));
        Assert.Equal(("DHL Express", "TRK-1", "Via Roma 1, Lugano", "Fragile"), (note.GetProperty("courier").GetString(), note.GetProperty("tracking_number").GetString(), note.GetProperty("shipping_address").GetString(), note.GetProperty("notes").GetString()));
        Assert.StartsWith("2026-03-02", note.GetProperty("departure_time").GetString(), StringComparison.Ordinal);
        Assert.True(note.GetProperty("show_prices").GetBoolean());
        var line = note.GetProperty("items")[0];
        Assert.Equal("50.0000", line.GetProperty("unit_price").GetString());
        Assert.Equal("22.00", line.GetProperty("tax_rate").GetString());
    }

    [Fact]
    public async Task ShipOrder_WithoutABodyShipsEveryOpenQuantity()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);

        using var response = await client.PostAsync($"{SalesOrdersTestSupport.Root}/{order.Id()}/delivery-notes", new StringContent(string.Empty, System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task ShipOrder_ThatCannotBeShipped_IsRejected()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await client.CreateOrderAsync(contact);
        var order = await client.CreateConfirmedOrderAsync(contact, 2m);
        var line = order.GetProperty("items")[0].Id();

        using var notDeliverable = await client.ShipAsync(draft.Id());
        using var tooMuch = await client.ShipAsync(order.Id(), new { lines = new Dictionary<string, decimal> { [line] = 2.5m } });
        using var foreignLine = await client.ShipAsync(order.Id(), new { lines = new Dictionary<string, decimal> { [Guid.CreateVersion7().ToString()] = 1m } });
        using var unknown = await client.ShipAsync(Guid.CreateVersion7().ToString());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notDeliverable.StatusCode);
        Assert.True((await notDeliverable.ReadJsonAsync()).HasError("sales_order_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("lines"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignLine.StatusCode);
        Assert.True((await foreignLine.ReadJsonAsync()).HasError("items.0.sales_order_item_id"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var untouched = await client.GetOrderAsync(order.Id());
        Assert.Equal("confirmed", untouched.GetProperty("status").GetString());
    }

    [Fact]
    public async Task ShipOrder_WithInvalidFields_ReportsEveryError()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);

        using var typed = await client.ShipAsync(order.Id(), new { lines = "x", warehouse_id = "x", packages_count = "x", gross_weight_kg = "x", departure_time = "nope", show_prices = "x", carrier_name = 5 });
        using var rules = await client.ShipAsync(order.Id(), new
        {
            lines = new Dictionary<string, decimal> { ["a"] = 0m, ["b"] = 1.00001m },
            transport_by = "drone",
            packages_count = 0,
            gross_weight_kg = -1,
            net_weight_kg = 1.0001,
        });
        using var badLine = await client.ShipAsync(order.Id(), new { lines = new { a = "x" } });
        var typedBody = await typed.ReadJsonAsync();
        var rulesBody = await rules.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        foreach (var field in new[] { "lines", "warehouse_id", "packages_count", "gross_weight_kg", "departure_time", "show_prices", "carrier_name" })
        {
            Assert.True(typedBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, rules.StatusCode);
        foreach (var field in new[] { "lines.a", "lines.b", "transport_by", "packages_count", "gross_weight_kg", "net_weight_kg" })
        {
            Assert.True(rulesBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLine.StatusCode);
        Assert.True((await badLine.ReadJsonAsync()).HasError("lines.a"));
    }

    [Fact]
    public async Task Index_ListsTheNewestNotesFirstWithTheContactAndSupportsTheGrid()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 3m);
        var first = await client.ShipOkAsync(order.Id(), new { lines = new Dictionary<string, decimal> { [order.GetProperty("items")[0].Id()] = 1m } });
        var second = await client.ShipOkAsync(order.Id());

        using var all = await client.GetAtAsync(Root);
        using var paged = await client.GetAtAsync($"{Root}?per_page=1&page=2&sort_by=ddt_number&sort_dir=desc");
        using var values = await client.GetAtAsync($"{Root}?grid_values=status");
        var allBody = await all.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(2, allBody.GetProperty("meta").GetProperty("total").GetInt32());
        var rows = allBody.GetProperty("data").EnumerateArray().ToList();
        Assert.All(rows, row => Assert.Equal("Acme", row.GetProperty("contact").GetProperty("name").GetString()));
        Assert.All(rows, row => Assert.False(row.TryGetProperty("items", out _)));
        Assert.Equal(new[] { first.Id(), second.Id() }.Order(StringComparer.Ordinal), rows.Select(r => r.Id()).Order(StringComparer.Ordinal));
        var pagedRow = Assert.Single((await paged.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(first.Id(), pagedRow.Id());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Index_Billable_ListsOnlyTheNotesThatCanStillBeInvoiced()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);
        var issued = await client.ShipOkAsync(order.Id());
        _ = await factory.SeedNoteAsync(world.Tenant, contact, orderId: null, orderItemId: null, 1m);
        _ = await factory.SeedNoteAsync(world.Tenant, contact, orderId: null, orderItemId: null, 1m, DeliveryNoteStatus.Invoiced);

        using var everything = await client.GetAtAsync(Root);
        using var billable = await client.GetAtAsync($"{Root}?billable=1");
        using var truthy = await client.GetAtAsync($"{Root}?billable=true");
        using var falsy = await client.GetAtAsync($"{Root}?billable=0");

        Assert.Equal(3, (await everything.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        var rows = (await billable.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(issued.Id(), Assert.Single(rows).Id());
        Assert.Equal(1, (await truthy.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(3, (await falsy.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Show_ReturnsTheNoteWithItsContactAndLines()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 1m, 2m);
        var id = (await client.ShipOkAsync(order.Id(), new { show_prices = true })).Id();

        using var response = await client.GetAtAsync($"{Root}/{id}");
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(id, body.Id());
        Assert.Equal("Acme", body.GetProperty("contact").GetProperty("name").GetString());
        Assert.Equal(["Line 0", "Line 1"], body.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("description").GetString()));
        Assert.All(body.GetProperty("items").EnumerateArray(), i => Assert.Equal("50.0000", i.GetProperty("unit_price").GetString()));
    }

    [Fact]
    public async Task Show_HidesThePricesOfANoteThatDoesNotShowThem()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);
        var id = (await client.ShipOkAsync(order.Id())).Id();

        using var response = await client.GetAtAsync($"{Root}/{id}");

        var line = (await response.ReadJsonAsync()).GetProperty("data").GetProperty("items")[0];
        Assert.False(line.TryGetProperty("unit_price", out _));
        Assert.False(line.TryGetProperty("tax_rate", out _));
    }

    [Fact]
    public async Task Show_AndDelete_OfAnUnknownNoteAreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{Root}/{Guid.CreateVersion7()}";

        using var show = await client.GetAtAsync(path);
        using var delete = await client.DeleteAtAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    [Fact]
    public async Task Delete_AnIssuedNote_IsRejectedBecauseTheGoodsLeft()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact);
        var id = (await client.ShipOkAsync(order.Id())).Id();

        using var response = await client.DeleteAtAsync($"{Root}/{id}");
        using var show = await client.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
    }

    [Fact]
    public async Task Delete_AnInvoicedNote_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await factory.SeedNoteAsync(world.Tenant, contact, orderId: null, orderItemId: null, 1m, DeliveryNoteStatus.Invoiced);

        using var response = await client.DeleteAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ADraftNote_GivesTheQuantitiesBackToTheOrder()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 5m);
        var id = await factory.SeedNoteAsync(world.Tenant, contact, order.Id(), order.GetProperty("items")[0].Id(), 3m);
        var before = await client.GetOrderAsync(order.Id());

        using var response = await client.DeleteAtAsync($"{Root}/{id}");
        using var show = await client.GetAtAsync($"{Root}/{id}");
        var after = await client.GetOrderAsync(order.Id());

        Assert.Equal("partial", before.GetProperty("fulfillment_status").GetString());
        Assert.Equal("3.0000", before.GetProperty("items")[0].GetProperty("quantity_delivered").GetString());
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal("unfulfilled", after.GetProperty("fulfillment_status").GetString());
        Assert.Equal("0.0000", after.GetProperty("items")[0].GetProperty("quantity_delivered").GetString());
    }

    [Fact]
    public async Task Delete_ADraftNoteOfAShippedOrder_IsRejected()
    {
        var world = await factory.SeedCatalogWorldAsync("Notes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 2m);
        var id = await factory.SeedNoteAsync(world.Tenant, contact, order.Id(), order.GetProperty("items")[0].Id(), 2m);

        using var response = await client.DeleteAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("status"));
    }
}
