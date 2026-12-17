// <copyright file="QualityMaintenanceWorkOrderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Maintenance work orders of the technicians over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class QualityMaintenanceWorkOrderTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Orders = "/api/v1/qmc/work-orders";

    /// <summary>A breakdown is worked, completed and verified, and the plant follows.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Breakdown_IsStarted_Completed_AndVerified()
    {
        var world = await factory.SeedInventoryWorldAsync("QmcWorkOrders");
        var asset = await factory.AddAssetAsync(world.Tenant, "QW-1");
        var product = await factory.AddProductAsync(world.Tenant, "QW-SPARE");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var created = await client.CreateAsync(Orders, new { asset_id = asset, kind = "breakdown", title = "Spindle", tasks = new[] { new { title = "Replace" } } });
        var item = $"{Orders}/{created.Id()}";
        var task = created.GetProperty("tasks")[0].Id();
        var profile = await DataAsync(reader, $"/api/v1/qmc/assets/{asset}/profile");

        using var denied = await reader.PostAtAsync($"{item}/start");
        using var notWaiting = await client.PostAtAsync($"{item}/wait-parts");
        using var started = await client.PostAtAsync($"{item}/start");
        using var waiting = await client.PostAtAsync($"{item}/wait-parts");
        using var issued = await client.PostAsJsonAsync($"{item}/parts", new { product_id = product, quantity = 1 });
        using var downtime = await client.PostAsJsonAsync($"{item}/downtime", new { minutes = 90 });
        using var noMinutes = await client.PostAsJsonAsync($"{item}/downtime", new { minutes = 0 });
        using var pending = await client.PostAtAsync($"{item}/complete");
        using var earlyVerify = await client.PostAtAsync($"{item}/verify");
        using var toggled = await client.PostAsJsonAsync($"{item}/tasks/{task}/toggle", new { notes = "Ok" });
        using var unknownTask = await client.PostAtAsync($"{item}/tasks/{Guid.NewGuid()}/toggle");
        using var completed = await client.PostAsJsonAsync($"{item}/complete", new { cause = "Wear", remedy = "New bearing", labor_cost = 50 });
        using var again = await client.PostAtAsync($"{item}/complete");
        using var verified = await client.PostAtAsync($"{item}/verify");
        using var verifiedTwice = await client.PostAtAsync($"{item}/verify");

        Assert.Equal("breakdown", profile.GetProperty("operational_status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notWaiting.StatusCode);
        Assert.Equal("in_progress", await StatusAsync(started));
        Assert.Equal("waiting_parts", await StatusAsync(waiting));
        Assert.Equal("in_progress", await StatusAsync(issued));
        Assert.Equal(HttpStatusCode.OK, downtime.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noMinutes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, pending.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlyVerify.StatusCode);
        Assert.Equal(HttpStatusCode.OK, toggled.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownTask.StatusCode);
        Assert.Equal("completed", await StatusAsync(completed));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("verified", await StatusAsync(verified));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, verifiedTwice.StatusCode);
    }

    /// <summary>Drafts are planned, filtered, grouped on the board and cancelled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Drafts_AreChanged_Listed_AndCancelled()
    {
        var world = await factory.SeedInventoryWorldAsync("QmcBoard");
        var asset = await factory.AddAssetAsync(world.Tenant, "QW-2");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var created = await client.CreateAsync(Orders, new { asset_id = asset, kind = "safety_compliance", draft = true, title = "Guards" });
        var item = $"{Orders}/{created.Id()}";

        using var invalid = await client.PostAsJsonAsync(Orders, new { kind = "x", technician_ids = new[] { "nobody" }, ncr_id = Guid.NewGuid() });
        using var changed = await client.PutAsJsonAsync($"{item}/details", new { priority = "high", symptom = "Loose", technician_ids = Array.Empty<Guid>() });
        using var prohibited = await client.PutAsJsonAsync($"{item}/details", new { kind = "corrective" });
        using var listed = await reader.GetAtAsync($"{Orders}?status=draft&kind=safety_compliance&priority=high&asset_id={asset}&q=guard&from=2000-01-01&to=2100-01-01");
        using var board = await reader.GetAtAsync($"{Orders}?group_by=status");
        using var cancelled = await client.PostAsJsonAsync($"{item}/cancel", new { reason = "Not needed" });
        using var closed = await client.PutAsJsonAsync($"{item}/details", new { title = "Late" });
        using var missing = await reader.GetAtAsync($"{Orders}/{Guid.NewGuid()}");

        Assert.Equal("draft", created.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, prohibited.StatusCode);
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await board.ReadJsonAsync()).GetProperty("data").GetProperty("draft").GetArrayLength());
        Assert.Equal("cancelled", await StatusAsync(cancelled));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<string?> StatusAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString();
}
