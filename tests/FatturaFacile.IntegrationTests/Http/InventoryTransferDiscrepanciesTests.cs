// <copyright file="InventoryTransferDiscrepanciesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryTransferDiscrepanciesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Orders = InventoryTestSupport.Root + "/transfer-orders";
    private const string Discrepancies = InventoryTestSupport.Root + "/transfer-discrepancies";

    [Fact]
    public async Task Resolve_WriteOff_TakesTheStockOutOfTransit_AndClosesTheOrder()
    {
        var (stock, destinationBin, client, orderId) = await ReceivedWithDiscrepancyAsync();
        using var owner = client;

        var listed = await DataOfAsync(await owner.GetAtAsync(Discrepancies));
        var pending = await DataOfAsync(await owner.GetAtAsync($"{Discrepancies}?status=pending_approval"));
        var resolvedOnes = await DataOfAsync(await owner.GetAtAsync($"{Discrepancies}?status=approved_write_off"));
        var id = listed[0].GetProperty("id").GetString()!;
        var resolved = await ResolveAsync(owner, $"{Discrepancies}/{id}/resolve", "approved_write_off");
        var order = await DataOfAsync(await owner.GetAtAsync($"{Orders}/{orderId}"));

        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(1, pending.GetArrayLength());
        Assert.Equal(0, resolvedOnes.GetArrayLength());
        Assert.Equal(("10.0000", "5.0000", "5.0000", "crushed pallet", "pending_approval"), (listed[0].GetProperty("discrepancy_qty").GetString(), listed[0].GetProperty("shortage_qty").GetString(), listed[0].GetProperty("damage_qty").GetString(), listed[0].GetProperty("discrepancy_reason").GetString(), listed[0].GetProperty("status").GetString()));
        Assert.Equal(listed[0].GetProperty("transfer_order_id").GetString(), listed[0].GetProperty("stock_transfer_order_id").GetString());
        Assert.Equal(("approved_write_off", orderId.ToString()), (resolved.GetProperty("status").GetString(), resolved.GetProperty("transfer_order_id").GetString()));
        Assert.NotEqual(JsonValueKind.Null, resolved.GetProperty("resolved_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, resolved.GetProperty("resolved_by").ValueKind);
        Assert.Equal("closed", order.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, order.GetProperty("closed_at").ValueKind);
        Assert.Equal(0m, await factory.InTransitAsync(stock.ItemA));
        Assert.Equal(90m, await factory.BinItemOnHandAsync(destinationBin, stock.ItemA));
        Assert.Equal(400m, await factory.BinItemOnHandAsync(stock.Bin, stock.ItemA));
    }

    [Fact]
    public async Task Resolve_ReturnedToOrigin_PutsTheStockBackInTheSourceWarehouse_ByTheOrderRoute()
    {
        var (stock, _, client, orderId) = await ReceivedWithDiscrepancyAsync();
        using var owner = client;
        var id = (await DataOfAsync(await owner.GetAtAsync(Discrepancies)))[0].GetProperty("id").GetString()!;

        var resolved = await ResolveAsync(owner, $"{Orders}/{orderId}/discrepancies/{id}/resolve", "returned_to_origin");

        Assert.Equal("returned_to_origin", resolved.GetProperty("status").GetString());
        Assert.Equal(0m, await factory.InTransitAsync(stock.ItemA));
        Assert.Equal(410m, await factory.BinItemOnHandAsync(stock.Bin, stock.ItemA));
    }

    [Fact]
    public async Task Resolve_CarrierClaim_WritesTheStockOffTransit()
    {
        var (stock, destinationBin, client, _) = await ReceivedWithDiscrepancyAsync();
        using var owner = client;
        var id = (await DataOfAsync(await owner.GetAtAsync(Discrepancies)))[0].GetProperty("id").GetString()!;

        var resolved = await ResolveAsync(owner, $"{Discrepancies}/{id}/resolve", "carrier_claim");

        Assert.Equal("carrier_claim", resolved.GetProperty("status").GetString());
        Assert.Equal(0m, await factory.InTransitAsync(stock.ItemA));
        Assert.Equal(90m, await factory.BinItemOnHandAsync(destinationBin, stock.ItemA));
    }

    [Fact]
    public async Task Resolve_ClosesTheOrderOnlyWithTheLastDiscrepancy()
    {
        var world = await factory.SeedInventoryWorldAsync("TrfDiscTwo");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var (destination, _) = await factory.AddTransferWarehouseAsync(world.Tenant);
        await factory.AddLotlessStockAsync(world.Tenant, stock.Bin, stock.ItemB, 20m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await CreateAsync(owner, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 10 }, new { stock_item_id = stock.ItemB, quantity = 20 });
        var orderId = created.GetProperty("id").GetString()!;
        _ = await StepAsync(owner, orderId, "approve");
        _ = await StepAsync(owner, orderId, "ship");
        var lines = created.GetProperty("lines");
        _ = await StepAsync(owner, orderId, "receive", new { final = true, lines = new[] { new { line_id = lines[0].GetProperty("id").GetString(), quantity = 8 }, new { line_id = lines[1].GetProperty("id").GetString(), quantity = 15 } } });
        var listed = (await DataOfAsync(await owner.GetAtAsync(Discrepancies))).EnumerateArray().Select(d => d.GetProperty("id").GetString()!).ToList();

        _ = await ResolveAsync(owner, $"{Discrepancies}/{listed[0]}/resolve", "approved_write_off");
        var midway = await DataOfAsync(await owner.GetAtAsync($"{Orders}/{orderId}"));
        _ = await ResolveAsync(owner, $"{Discrepancies}/{listed[1]}/resolve", "carrier_claim");
        var done = await DataOfAsync(await owner.GetAtAsync($"{Orders}/{orderId}"));

        Assert.Equal(2, listed.Count);
        Assert.Equal("discrepancy_pending", midway.GetProperty("status").GetString());
        Assert.Equal("closed", done.GetProperty("status").GetString());
        Assert.Equal(0m, await factory.InTransitAsync(stock.ItemA) + await factory.InTransitAsync(stock.ItemB));
    }

    [Fact]
    public async Task Resolve_RefusesAResolvedDiscrepancy_AnUnknownOne_AndABadBody()
    {
        var (_, _, client, orderId) = await ReceivedWithDiscrepancyAsync();
        using var owner = client;
        var id = (await DataOfAsync(await owner.GetAtAsync(Discrepancies)))[0].GetProperty("id").GetString()!;

        using var missing = await owner.PostAsJsonAsync($"{Discrepancies}/{id}/resolve", new { });
        using var empty = await owner.PostAsync($"{Discrepancies}/{id}/resolve", content: null);
        using var unknownResolution = await owner.PostAsJsonAsync($"{Discrepancies}/{id}/resolve", new { resolution = "pending_approval" });
        using var typed = await owner.PostAsJsonAsync($"{Discrepancies}/{id}/resolve", new { resolution = 4 });
        using var unknown = await owner.PostAsJsonAsync($"{Discrepancies}/{Guid.NewGuid()}/resolve", new { resolution = "carrier_claim" });
        using var foreignOrder = await owner.PostAsJsonAsync($"{Orders}/{Guid.NewGuid()}/discrepancies/{id}/resolve", new { resolution = "carrier_claim" });
        _ = await ResolveAsync(owner, $"{Orders}/{orderId}/discrepancies/{id}/resolve", "approved_write_off");
        using var again = await owner.PostAsJsonAsync($"{Discrepancies}/{id}/resolve", new { resolution = "carrier_claim" });

        Assert.True((await missing.ReadJsonAsync()).GetProperty("errors").TryGetProperty("resolution", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownResolution.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignOrder.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("inventory_transfer_discrepancy_resolved", (await again.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Discrepancies_AreLimitedToTheTenantAndTheModule_AndResolvingNeedsTheWriteAccess()
    {
        var (_, _, client, _) = await ReceivedWithDiscrepancyAsync();
        using var owner = client;
        var world = await factory.SeedInventoryWorldAsync("TrfDiscAccess");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var outsider = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await DataOfAsync(await owner.GetAtAsync(Discrepancies)))[0].GetProperty("id").GetString()!;

        using var deniedList = await denied.GetAtAsync(Discrepancies);
        using var readerResolve = await reader.PostAsJsonAsync($"{Discrepancies}/{id}/resolve", new { resolution = "carrier_claim" });
        using var outsiderResolve = await outsider.PostAsJsonAsync($"{Discrepancies}/{id}/resolve", new { resolution = "carrier_claim" });
        var foreignList = await DataOfAsync(await outsider.GetAtAsync(Discrepancies));

        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await reader.GetAtAsync(Discrepancies)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerResolve.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, outsiderResolve.StatusCode);
        Assert.Equal(0, foreignList.GetArrayLength());
    }

    private static async Task<JsonElement> DataOfAsync(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, response.StatusCode.ToString());
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<JsonElement> ResolveAsync(HttpClient client, string url, string resolution)
    {
        using var response = await client.PostAsJsonAsync(url, new { resolution });
        return await DataOfAsync(response);
    }

    private static async Task<JsonElement> CreateAsync(HttpClient client, Guid source, Guid destination, params object[] lines)
    {
        using var response = await client.PostAsJsonAsync(Orders, new { source_warehouse_id = source, destination_warehouse_id = destination, lines });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await DataOfAsync(response);
    }

    private static async Task<JsonElement> StepAsync(HttpClient client, string order, string step, object? body = null)
    {
        using var response = body is null ? await client.PostAsync($"{Orders}/{order}/{step}", content: null) : await client.PostAsJsonAsync($"{Orders}/{order}/{step}", body);
        return await DataOfAsync(response);
    }

    private async Task<(InventoryStockWorld Stock, Guid DestinationBin, HttpClient Owner, Guid OrderId)> ReceivedWithDiscrepancyAsync()
    {
        var world = await factory.SeedInventoryWorldAsync("TrfDisc");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var (destination, destinationBin) = await factory.AddTransferWarehouseAsync(world.Tenant);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await CreateAsync(client, stock.Warehouse, destination, new { stock_item_id = stock.ItemA, quantity = 100 });
        var id = created.GetProperty("id").GetString()!;
        var line = created.GetProperty("lines")[0].GetProperty("id").GetString();
        _ = await StepAsync(client, id, "approve");
        _ = await StepAsync(client, id, "ship");
        _ = await StepAsync(client, id, "receive", new { final = true, lines = new[] { new { line_id = line, quantity = 90, damaged_qty = 5, discrepancy_reason = "crushed pallet" } } });
        return (stock, destinationBin, client, Guid.Parse(id));
    }
}
