// <copyright file="SalesOrderLinesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesOrderLinesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = SalesOrdersTestSupport.LinesRoot;

    [Fact]
    public async Task Index_ListsTheLinesOfTheOrdersThatAreNotCancelled()
    {
        var world = await factory.SeedCatalogWorldAsync("OrderLines");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var kept = await client.CreateOrderAsync(contact, "2026-02-01", "Kept line");
        var cancelled = await client.CreateOrderAsync(contact, "2026-02-02", "Cancelled line");
        _ = await client.PatchOrderAsync(cancelled.Id(), new { status = "cancelled" });

        using var response = await client.GetAtAsync(Root);
        var body = await response.ReadJsonAsync();
        var line = Assert.Single(body.GetProperty("data").EnumerateArray());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, body.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("Kept line", line.GetProperty("description").GetString());
        Assert.Equal(kept.Id(), line.GetProperty("sales_order_id").GetString());
        Assert.Equal(("SO-2026-0001", "2026-02-01", "Acme"), (line.GetProperty("order_number").GetString(), line.GetProperty("order_date").GetString(), line.GetProperty("contact").GetString()));
        Assert.Equal((2m, 0m, 2m, 50m, 22m), (line.GetProperty("quantity").AsDecimal(), line.GetProperty("quantity_delivered").AsDecimal(), line.GetProperty("open_quantity").AsDecimal(), line.GetProperty("unit_price").AsDecimal(), line.GetProperty("tax_rate").AsDecimal()));
        Assert.Equal(JsonValueKind.Number, line.GetProperty("quantity").ValueKind);
    }

    [Fact]
    public async Task Index_FiltersByContactAndOpenQuantity()
    {
        var world = await factory.SeedCatalogWorldAsync("OrderLines");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme");
        var beta = await factory.AddContactAsync(world.Tenant, "Beta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var acmeOrder = await client.CreateOrderAsync(acme, description: "Acme line");
        _ = await client.CreateOrderAsync(beta, description: "Beta line");
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var item = await ctx.SalesOrderItems.IgnoreQueryFilters().SingleAsync(i => i.SalesOrderId == Guid.Parse(acmeOrder.Id()));
            item.SetFulfillment(2m, 0m, 0m);
            return await ctx.SaveChangesAsync();
        });

        using var byContact = await client.GetAtAsync($"{Root}?contact_id={acme}");
        using var unknownContact = await client.GetAtAsync($"{Root}?contact_id=not-a-guid");
        using var open = await client.GetAtAsync($"{Root}?open=1");
        using var notOpen = await client.GetAtAsync($"{Root}?open=0");
        using var byProduct = await client.GetAtAsync($"{Root}?product_id={Guid.CreateVersion7()}");
        using var values = await client.GetAtAsync($"{Root}?grid_values=order_number");

        Assert.Equal(["Acme line"], (await byContact.ReadJsonAsync()).Strings("description"));
        Assert.Equal(0, (await unknownContact.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(["Beta line"], (await open.ReadJsonAsync()).Strings("description"));
        Assert.Equal(2, (await notOpen.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(0, (await byProduct.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("order_number", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
    }
}
