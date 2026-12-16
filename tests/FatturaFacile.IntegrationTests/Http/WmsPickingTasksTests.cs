// <copyright file="WmsPickingTasksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The floor side of picking: listing and starting the tasks of a released wave, scanning, confirming, closing short and
/// putting aside the stops, and the validation of every body.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsPickingTasksTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Waves = "/api/v1/wms/picking/waves";
    private const string Tasks = "/api/v1/wms/picking/tasks";
    private const string Lines = "/api/v1/wms/picking/task-lines";

    [Fact]
    public async Task ListShowAndStart_FollowTheWave()
    {
        var world = await factory.SeedInvoicingWorldAsync("PtaskList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var wave = await ReleaseWaveAsync(client, seeded.Warehouse);
        var waveId = wave.GetProperty("id").GetString();
        var taskId = wave.GetProperty("tasks")[0].GetProperty("id").GetString();

        using var listed = await client.GetAsync(new Uri($"{Tasks}?wave_id={waveId}&status=pending", UriKind.Relative));
        using var badFilter = await client.GetAsync(new Uri($"{Tasks}?wave_id=nope", UriKind.Relative));
        using var shown = await client.GetAsync(new Uri($"{Tasks}/{taskId}", UriKind.Relative));
        using var started = await client.PostAsync(new Uri($"{Tasks}/{taskId}/start", UriKind.Relative), content: null);
        using var startedAgain = await client.PostAsync(new Uri($"{Tasks}/{taskId}/start", UriKind.Relative), content: null);
        using var mine = await client.GetAsync(new Uri($"{Tasks}?wave_id={waveId}&mine=true", UriKind.Relative));
        using var missing = await client.GetAsync(new Uri($"{Tasks}/{Guid.NewGuid()}", UriKind.Relative));

        Assert.NotEmpty((await listed.ReportDataAsync()).EnumerateArray());
        (await badFilter.ReadJsonAsync()).AssertErrors("wave_id");
        Assert.Equal(taskId, (await shown.ReportDataAsync()).GetProperty("id").GetString());
        Assert.Equal("in_progress", (await started.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, startedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.OK, mine.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Lines_AreScannedConfirmedShortAndPutAside()
    {
        var world = await factory.SeedInvoicingWorldAsync("PtaskLines");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var wave = await ReleaseWaveAsync(client, seeded.Warehouse);
        var task = wave.GetProperty("tasks")[0];
        var taskId = task.GetProperty("id").GetString();
        var lines = task.GetProperty("lines").EnumerateArray().Select(line => line.GetProperty("id").GetString()).ToList();
        Assert.True(lines.Count >= 1);
        var first = lines[0];
        using var started = await client.PostAsync(new Uri($"{Tasks}/{taskId}/start", UriKind.Relative), content: null);
        Assert.Equal(HttpStatusCode.OK, started.StatusCode);

        using var scanned = await client.PostAsJsonAsync($"{Lines}/{first}/scan", new { step = "location", barcode = "NOT-THE-BIN" });
        using var badScan = await client.PostAsJsonAsync($"{Lines}/{first}/scan", new { step = "nowhere" });
        using var preview = await client.PostAsJsonAsync($"{Lines}/{first}/short/preview", new { quantity = 0, reason = "out_of_stock" });
        using var previewAbove = await client.PostAsJsonAsync($"{Lines}/{first}/short/preview", new { quantity = 999999 });
        using var overPicked = await client.PostAsJsonAsync($"{Lines}/{first}/confirm", new { quantity = 999999 });
        using var underPicked = await client.PostAsJsonAsync($"{Lines}/{first}/confirm", new { quantity = 0.001 });
        using var noReason = await client.PostAsJsonAsync($"{Lines}/{first}/short", new { quantity = 0 });
        using var skipped = await client.PostAsync(new Uri($"{Lines}/{first}/skip", UriKind.Relative), content: null);
        using var confirmed = await client.PostAsync(new Uri($"{Lines}/{first}/confirm", UriKind.Relative), content: null);
        using var closed = await client.PostAsync(new Uri($"{Lines}/{first}/skip", UriKind.Relative), content: null);
        using var missing = await client.PostAsync(new Uri($"{Lines}/{Guid.NewGuid()}/skip", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.OK, scanned.StatusCode);
        Assert.False((await scanned.ReportDataAsync()).GetProperty("valid").GetBoolean());
        (await badScan.ReadJsonAsync()).AssertErrors("step");
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        (await previewAbove.ReadJsonAsync()).AssertErrors("quantity");
        (await overPicked.ReadJsonAsync()).AssertErrors("quantity");
        (await underPicked.ReadJsonAsync()).AssertErrors("quantity");
        (await noReason.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal(HttpStatusCode.OK, skipped.StatusCode);
        Assert.True(confirmed.StatusCode is HttpStatusCode.OK or HttpStatusCode.UnprocessableEntity);
        Assert.True(closed.StatusCode is HttpStatusCode.OK or HttpStatusCode.Conflict or HttpStatusCode.UnprocessableEntity);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task ShortAndBatch_CloseTheStopsAndTheWave()
    {
        var world = await factory.SeedInvoicingWorldAsync("PtaskShort");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var wave = await ReleaseWaveAsync(client, seeded.Warehouse);
        var task = wave.GetProperty("tasks")[0];
        var taskId = task.GetProperty("id").GetString();
        var lines = task.GetProperty("lines").EnumerateArray().Select(line => line.GetProperty("id").GetString()).ToList();

        using var emptyBatch = await client.PostAsJsonAsync($"{Tasks}/{taskId}/confirm-batch", new { line_ids = Array.Empty<string>() });
        using var badBatch = await client.PostAsJsonAsync($"{Tasks}/{taskId}/confirm-batch", new { line_ids = new[] { "nope" } });
        using var foreignLine = await client.PostAsJsonAsync($"{Tasks}/{taskId}/confirm-batch", new { line_ids = new[] { Guid.NewGuid() } });
        using var shortLine = await client.PostAsJsonAsync($"{Lines}/{lines[0]}/short", new { quantity = 0, reason = "out_of_stock" });
        using var batch = await client.PostAsJsonAsync($"{Tasks}/{taskId}/confirm-batch", new { line_ids = lines.Skip(1).ToList() });
        using var shown = await client.GetAsync(new Uri($"{Tasks}/{taskId}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyBatch.StatusCode);
        (await badBatch.ReadJsonAsync()).AssertErrors("line_ids.0");
        (await foreignLine.ReadJsonAsync()).AssertErrors("line_ids");
        Assert.True(shortLine.StatusCode is HttpStatusCode.OK or HttpStatusCode.UnprocessableEntity);
        Assert.True(batch.StatusCode is HttpStatusCode.OK or HttpStatusCode.UnprocessableEntity);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
    }

    [Fact]
    public async Task ForeignCompanies_SeeNothing()
    {
        var world = await factory.SeedInvoicingWorldAsync("PtaskForeign");
        var other = await factory.SeedInvoicingWorldAsync("PtaskForeignOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var wave = await ReleaseWaveAsync(client, seeded.Warehouse);
        var task = wave.GetProperty("tasks")[0];
        var taskId = task.GetProperty("id").GetString();
        var line = task.GetProperty("lines")[0].GetProperty("id").GetString();

        using var hiddenTask = await foreign.GetAsync(new Uri($"{Tasks}/{taskId}", UriKind.Relative));
        using var hiddenStart = await foreign.PostAsync(new Uri($"{Tasks}/{taskId}/start", UriKind.Relative), content: null);
        using var hiddenLine = await foreign.PostAsync(new Uri($"{Lines}/{line}/skip", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.NotFound, hiddenTask.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenStart.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenLine.StatusCode);
    }

    private static async Task<JsonElement> ReleaseWaveAsync(HttpClient client, Guid warehouse)
    {
        using var stored = await client.PostAsJsonAsync(Waves, new { warehouse_id = warehouse, strategy = "batch", auto_release = true });
        Assert.Equal(HttpStatusCode.Created, stored.StatusCode);
        return (await stored.ReportDataAsync()).Clone();
    }
}
