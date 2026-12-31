// <copyright file="WmsSyncConflictsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The offline event log and the decisions on its conflicts.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class WmsSyncConflictsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Sync = "/api/v1/wms/sync";

    [Fact]
    public async Task Conflicts_AreListed_RetriedAndDiscarded()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsnConflicts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        _ = await factory.AddFloorBinAsync(world.Tenant, floor.Zone, "T1");
        var sku = await factory.InGlobalScopeAsync(async ctx => (await ctx.Set<StockItem>().IgnoreQueryFilters().SingleAsync(i => i.Id == floor.Fast)).Sku);

        using var pushed = await client.PostAsJsonAsync($"{Sync}/push", new { events = new[] { Event(sku, 100000, "c-1", 1) } });
        using var conflicts = await client.GetAsync(new Uri($"{Sync}/conflicts?workflow=transfer", UriKind.Relative));
        using var logs = await client.GetAsync(new Uri($"{Sync}/logs?sync_status=conflict", UriKind.Relative));
        using var badFilter = await client.GetAsync(new Uri($"{Sync}/logs?sync_status=nope", UriKind.Relative));
        var id = (await conflicts.ReportDataAsync())[0].GetProperty("id").GetString();
        using var retried = await client.PostAsJsonAsync($"{Sync}/conflicts/{id}/resolve", new { action = "retry" });
        using var invalid = await client.PostAsJsonAsync($"{Sync}/conflicts/{id}/resolve", new { action = "forget" });
        using var discarded = await client.PostAsJsonAsync($"{Sync}/conflicts/{id}/resolve", new { action = "discard", note = "Lost" });
        using var twice = await client.PostAsJsonAsync($"{Sync}/conflicts/{id}/resolve", new { action = "accept" });
        using var unknown = await client.PostAsJsonAsync($"{Sync}/conflicts/{Guid.NewGuid()}/resolve", new { action = "accept" });

        Assert.Equal(HttpStatusCode.OK, pushed.StatusCode);
        Assert.Equal(1, (await logs.ReportDataAsync()).GetArrayLength());
        (await badFilter.ReadJsonAsync()).AssertErrors("sync_status");
        Assert.Equal("conflict", (await retried.ReportDataAsync()).GetProperty("status").GetString());
        (await invalid.ReadJsonAsync()).AssertErrors("action");
        var closed = await discarded.ReportDataAsync();
        Assert.Equal(("discarded", "discard", "Lost"), (closed.GetProperty("status").GetString(), closed.GetProperty("resolution").GetString(), closed.GetProperty("resolution_note").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    private static object Event(string sku, decimal quantity, string uuid, int sequence) => new
    {
        client_event_uuid = uuid,
        device_uid = "dev-1",
        sequence_number = sequence,
        scanned_at = DateTime.UtcNow,
        workflow = "transfer",
        payload = new { scan = sku, quantity, source_bin_code = "S1", destination_bin_code = "T1" },
    };
}
