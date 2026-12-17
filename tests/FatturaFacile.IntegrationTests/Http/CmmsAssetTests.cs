// <copyright file="CmmsAssetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The asset registry, meters and telemetry of the CMMS module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CmmsAssetTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Assets = "/api/v1/cmms/assets";
    private const string Telemetry = "/api/v1/cmms/telemetry/readings";

    /// <summary>Assets are registered in a hierarchy, filtered, changed, moved and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Assets_AreRegistered_Moved_AndDeleted()
    {
        var world = await factory.SeedInventoryWorldAsync("CmmsAssets");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var plant = await client.CreateAsync(Assets, new { asset_level = "plant", code = "P-1", name = "North plant" });
        var machine = await client.CreateAsync(Assets, new { asset_level = "machine", code = "M-1", name = "Press", parent_id = plant.Id(), criticality = "high", barcode = "BC-1", meter_type = "cycles", specs = new { power = "3kW" } });
        var other = await client.CreateAsync(Assets, new { asset_level = "machine", code = "M-2", name = "Lathe" });
        var item = $"{Assets}/{machine.Id()}";

        using var denied = await reader.PostAsJsonAsync(Assets, new { asset_level = "plant", code = "P-2", name = "No" });
        using var invalid = await client.PostAsJsonAsync(Assets, new { asset_level = "x" });
        using var duplicate = await client.PostAsJsonAsync(Assets, new { asset_level = "plant", code = "M-1", name = "Copy" });
        using var sameBarcode = await client.PostAsJsonAsync(Assets, new { asset_level = "plant", code = "P-3", name = "Copy", barcode = "BC-1" });
        using var tooHigh = await client.PostAsJsonAsync(Assets, new { asset_level = "plant", code = "P-4", name = "Child", parent_id = plant.Id() });
        using var reparented = await client.PutAsJsonAsync(item, new { parent_id = other.Id() });
        using var changed = await client.PutAsJsonAsync(item, new { operational_status = "in_maintenance", description = "Under repair", department = "Forming" });
        using var listed = await reader.GetAtAsync($"{Assets}?asset_level=machine&operational_status=in_maintenance&criticality=high&search=press&parent_id={plant.Id()}");
        using var tree = await reader.GetAtAsync($"{Assets}/tree");
        using var subtree = await reader.GetAtAsync($"{Assets}/tree?root_id={machine.Id()}");
        using var cycle = await client.PostAsJsonAsync($"{Assets}/{plant.Id()}/move", new { parent_id = machine.Id() });
        using var absent = await client.PostAsJsonAsync($"{item}/move", new { });
        using var parentDeleted = await client.DeleteAsync(new Uri($"{Assets}/{plant.Id()}", UriKind.Relative));
        using var moved = await client.PostAsJsonAsync($"{item}/move", new { parent_id = (Guid?)null });
        using var deleted = await client.DeleteAsync(new Uri(item, UriKind.Relative));
        using var gone = await reader.GetAtAsync(item);
        using var reused = await client.PostAsJsonAsync(Assets, new { asset_level = "machine", code = "M-1", name = "New press", barcode = "BC-1" });

        Assert.Equal(2, machine.GetProperty("depth").GetInt32());
        Assert.Equal("cycles", machine.GetProperty("meter_unit").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sameBarcode.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooHigh.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reparented.StatusCode);
        Assert.Equal("in_maintenance", (await changed.ReadJsonAsync()).GetProperty("data").GetProperty("operational_status").GetString());
        Assert.Equal([machine.Id()], (await listed.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.OK, tree.StatusCode);
        Assert.Equal(2, (await subtree.ReadJsonAsync()).GetProperty("data")[0].GetProperty("depth").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cycle.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, absent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, parentDeleted.StatusCode);
        Assert.Equal(1, (await moved.ReadJsonAsync()).GetProperty("data").GetProperty("depth").GetInt32());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reused.StatusCode);
    }

    /// <summary>Counters only grow, retries change nothing and batches accept each message on its own.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Readings_AreRecorded_ByHandAndByTelemetry()
    {
        var world = await factory.SeedInventoryWorldAsync("CmmsMeters");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var asset = await client.CreateAsync(Assets, new { asset_level = "machine", code = "T-1", name = "Compressor", barcode = "T-BC", meter_type = "operating_hours" });
        var readings = $"{Assets}/{asset.Id()}/meter-readings";

        using var first = await client.PostAsJsonAsync(readings, new { reading_value = 10 });
        using var lower = await client.PostAsJsonAsync(readings, new { reading_value = 5 });
        using var future = await client.PostAsJsonAsync(readings, new { reading_value = 20, recorded_at = "2999-01-01T00:00:00Z" });
        using var empty = await client.PostAsJsonAsync(readings, new { });
        using var denied = await reader.PostAsJsonAsync(Telemetry, new { asset_code = "T-1", reading_value = 15 });
        using var sent = await client.PostAsJsonAsync(Telemetry, new { asset_code = "T-1", reading_value = 15, external_ref = "gw-1" });
        using var retried = await client.PostAsJsonAsync(Telemetry, new { barcode = "T-BC", reading_value = 99, external_ref = "gw-1" });
        using var unknown = await client.PostAsJsonAsync(Telemetry, new { asset_code = "nope", reading_value = 1 });
        using var anonymous = await client.PostAsJsonAsync(Telemetry, new { reading_value = 1 });
        using var batch = await client.PostAsJsonAsync($"{Telemetry}/batch", new { readings = new object[] { new { asset_id = asset.Id(), reading_value = 30, source = "mes" }, new { reading_value = 1 } } });
        using var badBatch = await client.PostAsJsonAsync($"{Telemetry}/batch", new { readings = Array.Empty<object>() });
        using var listed = await reader.GetAtAsync(readings);
        using var shown = await reader.GetAtAsync($"{Assets}/{asset.Id()}");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lower.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        var stored = (await sent.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("iot", stored.GetProperty("source").GetString());
        Assert.Equal(5m, stored.GetProperty("delta").GetDecimal());
        Assert.Equal(stored.Id(), (await retried.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, anonymous.StatusCode);
        var outcome = (await batch.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, outcome.GetProperty("accepted").GetInt32());
        Assert.Equal(1, outcome.GetProperty("rejected").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badBatch.StatusCode);
        Assert.Equal(3, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(30m, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("current_reading").GetDecimal());
    }
}
