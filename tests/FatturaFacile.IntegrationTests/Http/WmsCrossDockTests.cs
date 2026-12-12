// <copyright file="WmsCrossDockTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP tests of the cross-dock orders ("/api/v1/wms/cross-dock-orders").
/// </summary>
/// <param name="factory">The application.</param>
public sealed class WmsCrossDockTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Orders = "/api/v1/wms/cross-dock-orders";

    [Fact]
    public async Task Order_GoesFromPlanToShipment()
    {
        var world = await factory.SeedInvoicingWorldAsync("XdFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var id = await CreateAsync(client, Body(floor, 10, 0));

        using var update = await client.PutAsJsonAsync($"{Orders}/{id}", new { notes = "Urgent", outbound_reference = "SO-2", lines = new[] { new { stock_item_id = floor.Fast, inbound_quantity = 8, outbound_quantity = 0 } } });
        var line = (await update.ReportDataAsync()).GetProperty("lines")[0].GetProperty("id").GetString();
        using var nothing = await client.PostAsJsonAsync($"{Orders}/{id}/ship", new { });
        using var receive = await client.PostAsJsonAsync($"{Orders}/{id}/receive", new { lines = new[] { new { line_id = line, quantity = 6 } } });
        using var tooMuch = await client.PostAsJsonAsync($"{Orders}/{id}/allocate", new { lines = new[] { new { line_id = line, outbound_quantity = 7 } } });
        using var unknownLine = await client.PostAsJsonAsync($"{Orders}/{id}/allocate", new { lines = new[] { new { line_id = Guid.NewGuid(), outbound_quantity = 1 } } });
        using var empty = await client.PostAsJsonAsync($"{Orders}/{id}/ship", new { });
        using var allocate = await client.PostAsJsonAsync($"{Orders}/{id}/allocate", new { lines = new[] { new { line_id = line, outbound_quantity = 6 } } });
        using var check = await client.PostAsJsonAsync($"{Orders}/{id}/adr-check", new { });
        using var ship = await client.PostAsJsonAsync($"{Orders}/{id}/ship", new { });
        using var cancel = await client.PostAsJsonAsync($"{Orders}/{id}/cancel", new { });
        using var delete = await client.DeleteAsync(new Uri($"{Orders}/{id}", UriKind.Relative));
        using var list = await client.GetAtAsync($"{Orders}?status=shipped&warehouse_id={floor.Warehouse}&search=so-2");
        using var show = await client.GetAtAsync($"{Orders}/{id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.Equal("received", (await receive.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownLine.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal("matched", (await allocate.ReportDataAsync()).GetProperty("match_status").GetString());
        Assert.NotEqual(JsonValueKind.Null, (await check.ReportDataAsync()).GetProperty("adr").GetProperty("checked_at").ValueKind);
        Assert.Equal("shipped", (await ship.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, delete.StatusCode);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var shown = await show.ReportDataAsync();
        Assert.Equal(("Urgent", 6m), (shown.GetProperty("notes").GetString(), decimal.Parse(shown.GetProperty("lines")[0].GetProperty("received_quantity").ToString(), CultureInfo.InvariantCulture)));
    }

    [Fact]
    public async Task Create_ValidatesAndHonoursTheRules()
    {
        var world = await factory.SeedInvoicingWorldAsync("XdRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);

        await AssertInvalidAsync(client, new { }, "warehouse_id", "inbound_reference", "outbound_reference", "lines");
        await AssertInvalidAsync(client, new { warehouse_id = Guid.NewGuid(), inbound_reference = "A", outbound_reference = "B", inbound_door_id = Guid.NewGuid(), lines = new[] { new { stock_item_id = Guid.NewGuid(), inbound_quantity = 0 } } }, "warehouse_id", "inbound_door_id", "lines.0.inbound_quantity");
        await AssertInvalidAsync(client, Body(floor, 2, 3), "lines.0.outbound_quantity");
        var twice = new[] { new { stock_item_id = floor.Fast, inbound_quantity = 1 }, new { stock_item_id = floor.Fast, inbound_quantity = 1 } };
        await AssertInvalidAsync(client, new { warehouse_id = floor.Warehouse, inbound_reference = "A", outbound_reference = "B", lines = twice }, "lines.1.stock_item_id");

        var id = await CreateAsync(client, Body(floor, 2, 1));
        using var receiveShort = await client.PostAsJsonAsync($"{Orders}/{id}/receive", new { lines = Array.Empty<object>() });
        using var cancel = await client.PostAsJsonAsync($"{Orders}/{id}/cancel", new { });
        using var delete = await client.DeleteAsync(new Uri($"{Orders}/{id}", UriKind.Relative));
        using var gone = await client.GetAtAsync($"{Orders}/{id}");
        var next = await CreateAsync(client, Body(floor, 2, 0));
        using var receiveAll = await client.PostAsync(new Uri($"{Orders}/{next}/receive", UriKind.Relative), null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, receiveShort.StatusCode);
        Assert.Equal("cancelled", (await cancel.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal("received", (await receiveAll.ReportDataAsync()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Create_ReplaysAnIdempotentRequest()
    {
        var world = await factory.SeedInvoicingWorldAsync("XdIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        client.DefaultRequestHeaders.Add("Idempotency-Key", Guid.NewGuid().ToString());
        var body = Body(floor, 1, 0);

        var first = await CreateAsync(client, body);
        var second = await CreateAsync(client, body);

        Assert.Equal(first, second);
    }

    private static object Body(WmsFloorWorld floor, decimal inbound, decimal outbound) => new
    {
        warehouse_id = floor.Warehouse,
        inbound_reference = "PO-1",
        outbound_reference = "SO-1",
        lines = new[] { new { stock_item_id = floor.Fast, inbound_quantity = inbound, outbound_quantity = outbound } },
    };

    private static async Task<Guid> CreateAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Orders, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task AssertInvalidAsync(HttpClient client, object body, params string[] fields)
    {
        using var response = await client.PostAsJsonAsync(Orders, body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        (await response.ReadJsonAsync()).AssertErrors(fields);
    }
}
