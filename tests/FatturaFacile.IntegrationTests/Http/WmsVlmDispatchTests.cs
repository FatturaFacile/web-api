// <copyright file="WmsVlmDispatchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The pick tasks sent to the vertical lifts: the stops that sit in a zone served by a lift become tray requests, by hand and when
/// the task is started.
/// </summary>
/// <param name="factory">The API host with the scripted lift gateway.</param>
public sealed class WmsVlmDispatchTests(VlmFactory factory) : IClassFixture<VlmFactory>
{
    private const string Waves = "/api/v1/wms/picking/waves";
    private const string Tasks = "/api/v1/wms/picking/tasks";
    private const string Devices = "/api/v1/wms/vlm/devices";
    private const string Requests = "/api/v1/wms/vlm/requests";

    [Fact]
    public async Task Dispatch_SendsTheStopsOfTheLiftZone_OncePerStop()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmDispatch");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var task = await ReleaseFirstTaskAsync(client, seeded.Warehouse);
        var zone = task.Zones[0];
        var expected = task.Zones.Count(z => z == zone);
        var elsewhere = await factory.AddBinAsync(world.Tenant, seeded.Warehouse, "picking", "storage");

        using var none = await PostAsync(client, $"/api/v1/wms/vlm/picking-tasks/{task.Id}/dispatch");
        var wrongZone = await CreateLiftAsync(client, seeded.Warehouse, "DSP-OTHER", elsewhere.Zone, active: true);
        var inactive = await CreateLiftAsync(client, seeded.Warehouse, "DSP-OFF", zone, active: false);
        using var skipped = await PostAsync(client, $"/api/v1/wms/vlm/picking-tasks/{task.Id}/dispatch");
        var lift = await CreateLiftAsync(client, seeded.Warehouse, "DSP-ON", zone, active: true);
        using var sent = await PostAsync(client, $"/api/v1/wms/vlm/picking-tasks/{task.Id}/dispatch");
        using var again = await PostAsync(client, $"/api/v1/wms/vlm/picking-tasks/{task.Id}/dispatch");
        using var missing = await PostAsync(client, $"/api/v1/wms/vlm/picking-tasks/{Guid.NewGuid()}/dispatch");

        Assert.Empty((await none.ReportDataAsync()).EnumerateArray());
        Assert.Empty((await skipped.ReportDataAsync()).EnumerateArray());
        var made = (await sent.ReportDataAsync()).EnumerateArray().ToList();
        Assert.Equal(expected, made.Count);
        Assert.All(made, r => Assert.Equal((lift.ToString(), "pick", "dispatched", task.Id.ToString()), (r.GetProperty("vlm_device_id").GetString(), r.GetProperty("request_type").GetString(), r.GetProperty("status").GetString(), r.GetProperty("picking_task_id").GetString())));
        Assert.All(made, r => Assert.NotEqual(JsonValueKind.Null, r.GetProperty("picking_task_line_id").ValueKind));
        Assert.Equal(task.Lines.Count(l => l.Zone == zone), made.Select(r => r.GetProperty("picking_task_line_id").GetString()).Distinct().Count());
        Assert.Empty((await again.ReportDataAsync()).EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.NotEqual(wrongZone, lift);
        Assert.NotEqual(inactive, lift);

        var first = made[0].GetProperty("id").GetString();
        using var withdrawn = await PostAsync(client, $"{Requests}/{first}/cancel");
        using var resent = await PostAsync(client, $"/api/v1/wms/vlm/picking-tasks/{task.Id}/dispatch");
        using var forTask = await client.GetAtAsync($"{Requests}?picking_task_id={task.Id}");

        Assert.Equal(HttpStatusCode.OK, withdrawn.StatusCode);
        Assert.Single((await resent.ReportDataAsync()).EnumerateArray());
        Assert.Equal(expected + 1, (await forTask.ReportDataAsync()).GetArrayLength());
    }

    [Fact]
    public async Task Dispatch_KeepsAGatewayFailureOnTheRequest_AndSendsItAgainNextTime()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmDispatchFail");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var task = await ReleaseFirstTaskAsync(client, seeded.Warehouse);
        var expected = task.Zones.Count(z => z == task.Zones[0]);
        _ = await CreateLiftAsync(client, seeded.Warehouse, "DSP-FAIL", task.Zones[0], active: true);

        factory.Gateway.Dispatch = "fail";
        using var failed = await PostAsync(client, $"/api/v1/wms/vlm/picking-tasks/{task.Id}/dispatch");
        factory.Gateway.Dispatch = "accept";
        using var resent = await PostAsync(client, $"/api/v1/wms/vlm/picking-tasks/{task.Id}/dispatch");

        Assert.All((await failed.ReportDataAsync()).EnumerateArray(), r => Assert.Equal("failed", r.GetProperty("status").GetString()));
        Assert.Equal(expected, (await resent.ReportDataAsync()).GetArrayLength());
    }

    [Fact]
    public async Task StartingATask_SendsItsStopsToTheLifts_Automatically()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmStart");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var task = await ReleaseFirstTaskAsync(client, seeded.Warehouse);
        var expected = task.Zones.Count(z => z == task.Zones[0]);
        _ = await CreateLiftAsync(client, seeded.Warehouse, "START-1", task.Zones[0], active: true);

        using var started = await PostAsync(client, $"{Tasks}/{task.Id}/start");
        using var listed = await client.GetAtAsync($"{Requests}?picking_task_id={task.Id}");
        using var dispatched = await PostAsync(client, $"/api/v1/wms/vlm/picking-tasks/{task.Id}/dispatch");

        Assert.Equal(HttpStatusCode.OK, started.StatusCode);
        Assert.Equal(expected, (await listed.ReportDataAsync()).GetArrayLength());
        Assert.Empty((await dispatched.ReportDataAsync()).EnumerateArray());
    }

    [Fact]
    public async Task ForeignCompanies_CannotDispatchATask()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmDispatchForeign");
        var other = await factory.SeedInvoicingWorldAsync("VlmDispatchForeignOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var task = await ReleaseFirstTaskAsync(client, seeded.Warehouse);

        using var hidden = await PostAsync(foreign, $"/api/v1/wms/vlm/picking-tasks/{task.Id}/dispatch");

        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, string path) =>
        await client.PostAsync(new Uri(path, UriKind.Relative), content: null);

    private static async Task<Guid> CreateLiftAsync(HttpClient client, Guid warehouse, string code, Guid zone, bool active)
    {
        using var stored = await client.PostAsJsonAsync(Devices, new { warehouse_id = warehouse, warehouse_zone_id = zone, code, name = code, vendor = "modula", endpoint_url = "https://lift.example.test", is_active = active });
        Assert.Equal(HttpStatusCode.Created, stored.StatusCode);
        return (await stored.ReportDataAsync()).GetProperty("id").GetGuid();
    }

    private async Task<ReleasedTask> ReleaseFirstTaskAsync(HttpClient client, Guid warehouse)
    {
        using var stored = await client.PostAsJsonAsync(Waves, new { warehouse_id = warehouse, strategy = "batch", auto_release = true });
        Assert.Equal(HttpStatusCode.Created, stored.StatusCode);
        var task = (await stored.ReportDataAsync()).GetProperty("tasks")[0];
        var lines = new List<ReleasedLine>();
        foreach (var line in task.GetProperty("lines").EnumerateArray())
        {
            lines.Add(new ReleasedLine(line.GetProperty("id").GetGuid(), await ZoneOfBinAsync(line.GetProperty("source_bin_id").GetGuid())));
        }

        Assert.NotEmpty(lines);
        return new ReleasedTask(task.GetProperty("id").GetGuid(), lines);
    }

    private Task<Guid> ZoneOfBinAsync(Guid binId) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var bin = await ctx.WarehouseBins.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(b => b.Id == binId);
            var rack = await ctx.WarehouseRacks.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(r => r.Id == bin.WarehouseRackId);
            var aisle = await ctx.WarehouseAisles.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(a => a.Id == rack.WarehouseAisleId);
            return aisle.WarehouseZoneId;
        });

    /// <summary>A stop of a released task and the zone of its bin.</summary>
    /// <param name="Id">The stop.</param>
    /// <param name="Zone">The zone.</param>
    private sealed record ReleasedLine(Guid Id, Guid Zone);

    /// <summary>A released task with its stops.</summary>
    /// <param name="Id">The task.</param>
    /// <param name="Lines">The stops.</param>
    private sealed record ReleasedTask(Guid Id, IReadOnlyList<ReleasedLine> Lines)
    {
        /// <summary>Gets the zone of every stop, in route order.</summary>
        public IReadOnlyList<Guid> Zones => [.. Lines.Select(l => l.Zone)];
    }
}
