// <copyright file="WmsScanningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Scanning, guided flows and the offline queue.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class WmsScanningTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Scanning = "/api/v1/wms/scanning";
    private const string Sync = "/api/v1/wms/sync";

    [Fact]
    public async Task DecodeResolveAndConsole_AnswerAndLogEveryScan()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsnLookup");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var sku = await SkuAsync(floor.Fast);

        using var decoded = await client.PostAsJsonAsync($"{Scanning}/decode", new { scan = "(01)09501101020917(10)L1" });
        using var resolved = await client.PostAsJsonAsync($"{Scanning}/resolve", new { scan = sku, warehouse_id = floor.Warehouse });
        using var unknown = await client.PostAsJsonAsync($"{Scanning}/resolve", new { scan = "NOPE" });
        using var invalid = await client.PostAsJsonAsync($"{Scanning}/decode", new { });
        using var reference = await client.GetAsync(new Uri($"{Scanning}/reference", UriKind.Relative));
        using var events = await client.GetAsync(new Uri($"{Scanning}/events?signal=warning&search=nope", UriKind.Relative));
        using var overview = await client.GetAsync(new Uri($"{Scanning}/overview?warehouse_id={floor.Warehouse}", UriKind.Relative));

        Assert.Equal("L1", (await decoded.ReportDataAsync()).GetProperty("attributes").GetProperty("lot").GetString());
        var found = await resolved.ReportDataAsync();
        Assert.Equal("item", found.GetProperty("resolution").GetProperty("entity_type").GetString());
        Assert.Equal("warning", (await unknown.ReportDataAsync()).GetProperty("feedback").GetProperty("feedback_signal").GetString());
        (await invalid.ReadJsonAsync()).AssertErrors("scan");
        Assert.Equal(6, (await reference.ReportDataAsync()).GetProperty("drivers").GetArrayLength());
        Assert.Equal(1, (await events.ReportDataAsync()).GetArrayLength());
        Assert.Equal(1, (await overview.ReportDataAsync()).GetProperty("scans").GetInt32());
    }

    [Fact]
    public async Task TransferCommit_MovesTheStockOncePerClientEvent()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsnMove");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var target = await factory.AddFloorBinAsync(world.Tenant, floor.Zone, "T1");
        var sku = await SkuAsync(floor.Fast);
        var before = await factory.StockOnHandAsync(floor.Storage, floor.Fast);

        using var verified = await client.PostAsJsonAsync($"{Scanning}/workflows/transfer/verify", Move(sku, 2, "ev-0", step: "item"));
        using var committed = await client.PostAsJsonAsync($"{Scanning}/workflows/transfer/commit", Move(sku, 2, "ev-1"));
        using var replayed = await client.PostAsJsonAsync($"{Scanning}/workflows/transfer/commit", Move(sku, 2, "ev-1"));
        using var tooMuch = await client.PostAsJsonAsync($"{Scanning}/workflows/transfer/commit", Move(sku, 100000, "ev-2"));
        using var unknownFlow = await client.PostAsJsonAsync($"{Scanning}/workflows/lookup/verify", Move(sku, 1, "ev-3"));
        using var incomplete = await client.PostAsJsonAsync($"{Scanning}/workflows/transfer/commit", new { scan = sku });

        Assert.True((await verified.ReportDataAsync()).GetProperty("accepted").GetBoolean());
        Assert.Equal("processed", (await committed.ReportDataAsync()).GetProperty("status").GetString());
        Assert.True((await replayed.ReportDataAsync()).GetProperty("already_processed").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownFlow.StatusCode);
        (await incomplete.ReadJsonAsync()).AssertErrors("client_event_uuid", "device_uid");
        Assert.Equal(before - 2m, await factory.StockOnHandAsync(floor.Storage, floor.Fast));
        Assert.Equal(2m, await factory.StockOnHandAsync(target, floor.Fast));
    }

    [Fact]
    public async Task PushAndPull_KeepRefusedEventsAsConflictsAndSendTheSnapshot()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsnSync");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var target = await factory.AddFloorBinAsync(world.Tenant, floor.Zone, "T1");
        var sku = await SkuAsync(floor.Fast);
        var queue = new { events = new[] { Event(sku, 2, "q-2", 2), Event(sku, 1, "q-1", 1), Event(sku, 100000, "q-3", 3) } };

        using var pushed = await client.PostAsJsonAsync($"{Sync}/push", queue);
        using var again = await client.PostAsJsonAsync($"{Sync}/push", queue);
        using var invalid = await client.PostAsJsonAsync($"{Sync}/push", new { events = Array.Empty<object>() });
        using var pulled = await client.PostAsJsonAsync($"{Sync}/pull", new { warehouse_id = floor.Warehouse, limit = 1 });
        using var badPull = await client.PostAsJsonAsync($"{Sync}/pull", new { limit = 0 });

        var summary = await pushed.ReportDataAsync();
        Assert.Equal((2, 1), (summary.GetProperty("processed").GetInt32(), summary.GetProperty("conflicts").GetInt32()));
        Assert.Equal("q-1", summary.GetProperty("results")[0].GetProperty("client_event_uuid").GetString());
        Assert.Equal(3, (await again.ReportDataAsync()).GetProperty("duplicates").GetInt32());
        (await invalid.ReadJsonAsync()).AssertErrors("events");
        var snapshot = await pulled.ReportDataAsync();
        Assert.True(snapshot.GetProperty("has_more").GetBoolean());
        Assert.Equal("manual", snapshot.GetProperty("sync").GetProperty("conflict_policy").GetString());
        (await badPull.ReadJsonAsync()).AssertErrors("limit");
        Assert.Equal(3m, await factory.StockOnHandAsync(target, floor.Fast));
    }

    private static object Move(string sku, decimal quantity, string uuid, string? step = null) => new
    {
        scan = sku,
        step,
        quantity,
        device_uid = "dev-1",
        client_event_uuid = uuid,
        context = new { source_bin_code = "S1", destination_bin_code = "T1" },
    };

    private static object Event(string sku, decimal quantity, string uuid, int sequence) => new
    {
        client_event_uuid = uuid,
        device_uid = "dev-1",
        sequence_number = sequence,
        scanned_at = DateTime.UtcNow,
        workflow = "transfer",
        payload = new { scan = sku, quantity, source_bin_code = "S1", destination_bin_code = "T1" },
    };

    private Task<string> SkuAsync(Guid item) =>
        factory.InGlobalScopeAsync(async ctx => (await ctx.Set<StockItem>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(i => i.Id == item)).Sku);
}
