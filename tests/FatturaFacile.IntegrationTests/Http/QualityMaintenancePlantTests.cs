// <copyright file="QualityMaintenancePlantTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Plant assets, maintenance plans and the closure of 8D reports over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class QualityMaintenancePlantTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Assets = "/api/v1/qmc/assets";
    private const string Plans = "/api/v1/qmc/plans";
    private const string Reports = "/api/v1/qmc/eight-d";

    /// <summary>A profile is saved, filtered and nested, and meters only grow.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Assets_AreProfiled_Metered_AndListed()
    {
        var world = await factory.SeedInventoryWorldAsync("QmcPlant");
        var asset = await factory.AddAssetAsync(world.Tenant, "QP-1");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var item = $"{Assets}/{asset}";

        using var defaults = await reader.GetAtAsync($"{item}/profile");
        using var denied = await reader.PutAsJsonAsync($"{item}/profile", new { criticality = "high" });
        using var invalid = await client.PutAsJsonAsync($"{item}/profile", new { criticality = "x", spare_parts = new[] { new { product_id = Guid.NewGuid(), quantity = 1 } } });
        using var saved = await client.PutAsJsonAsync($"{item}/profile", new { criticality = "high", manufacturer = "ACME", technical_specs = new { power = "3kW" } });
        using var metered = await client.PostAsJsonAsync($"{item}/meter", new { operating_hours = 10, cycle_count = 5 });
        using var lower = await client.PostAsJsonAsync($"{item}/meter", new { operating_hours = 1 });
        using var empty = await client.PostAsJsonAsync($"{item}/meter", new { });
        using var listed = await reader.GetAtAsync($"{Assets}?criticality=high&q=qp&node_type=machine&status=operational");
        using var tree = await reader.GetAtAsync($"{Assets}?tree=1");
        using var history = await reader.GetAtAsync($"{item}/history");
        using var readings = await reader.GetAtAsync($"{item}/readings?from=2020-01-01&to=2030-01-01&status=normal");
        using var missing = await reader.GetAtAsync($"{Assets}/{Guid.NewGuid()}/profile");

        Assert.Equal("medium", (await defaults.ReadJsonAsync()).GetProperty("data").GetProperty("criticality").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal("10.00", (await metered.ReadJsonAsync()).GetProperty("data").GetProperty("operating_hours").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lower.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, tree.StatusCode);
        Assert.Equal(2, (await history.ReadJsonAsync()).GetProperty("data").GetProperty("meter_readings").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, readings.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>A plan is created, changed and opens one work order with its checklist.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Plans_AreSaved_AndOpenOneWorkOrder()
    {
        var world = await factory.SeedInventoryWorldAsync("QmcPlans");
        var asset = await factory.AddAssetAsync(world.Tenant, "QP-2");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var plan = await client.CreateAsync(Plans, new { asset_id = asset, name = "Lubrication", recurrence_unit = "weekly", recurrence_interval = 2, loto_required = true, required_skills = new[] { "mechanic" }, checklist = new[] { new { title = "Grease" } } });
        var item = $"{Plans}/{plan.Id()}";
        using var invalid = await client.PostAsJsonAsync(Plans, new { trigger_type = "meter" });
        using var denied = await reader.PostAsJsonAsync(Plans, new { name = "No", asset_id = asset });
        using var changed = await client.PutAsJsonAsync(item, new { strategy = "predictive", recurrence_interval = 3 });
        using var listed = await reader.GetAtAsync($"{Plans}?asset_id={asset}&strategy=predictive&is_active=true&q=lubri");
        using var shown = await reader.GetAtAsync(item);
        using var generated = await client.PostAtAsync($"{item}/generate-work-order");
        using var again = await client.PostAtAsync($"{item}/generate-work-order");
        using var missing = await reader.GetAtAsync($"{Plans}/{Guid.NewGuid()}");

        Assert.Equal(14, plan.GetProperty("frequency_days").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(21, (await changed.ReadJsonAsync()).GetProperty("data").GetProperty("frequency_days").GetInt32());
        Assert.Equal([plan.Id()], (await listed.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.Created, generated.StatusCode);
        var order = (await generated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("predictive", order.GetProperty("kind").GetString());
        Assert.Equal(1, order.GetProperty("tasks_total").GetInt32());
        Assert.True(order.GetProperty("stops_asset").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>A report is verified and closed only at the right disciplines, and can be cancelled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EightD_IsVerified_Closed_AndCancelled()
    {
        var world = await factory.SeedPurchasesWorldAsync("QmcClosure");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ncr = (await client.CreateAsync("/api/v1/qmc/ncrs", new { title = "Crack" })).Id();
        var opened = await client.CreateAsync(Reports, new { ncr_ids = new[] { ncr } });
        var item = $"{Reports}/{opened.Id()}";
        var leader = opened.GetProperty("leader_id").GetString();

        using var early = await client.PostAsJsonAsync($"{item}/verify-effectiveness", new { result = "effective" });
        using var earlyClose = await client.PostAtAsync($"{item}/close");

        _ = await client.PutAsJsonAsync($"{item}/disciplines/1", new { leader_id = leader });
        _ = await client.PostAtAsync($"{item}/advance");
        _ = await client.PutAsJsonAsync($"{item}/disciplines/2", new { what = "Crack", how_many = "1" });
        _ = await client.PostAtAsync($"{item}/advance");
        _ = await client.CreateAsync($"{item}/actions", new { discipline = 3, type = "containment", title = "Sort" });
        _ = await client.PostAtAsync($"{item}/advance");
        _ = await client.PutAsJsonAsync($"{item}/disciplines/4", new { why_chain = new[] { "Load" }, escape_point = "Test" });
        _ = await client.PostAtAsync($"{item}/advance");
        var corrective = await client.CreateAsync($"{item}/actions", new { discipline = 5, type = "corrective", title = "Reinforce" });
        _ = await client.PostAtAsync($"{item}/advance");
        var all = (await (await client.GetAtAsync(item)).ReadJsonAsync()).GetProperty("data").GetProperty("actions");
        foreach (var action in all.EnumerateArray())
        {
            _ = await client.PostAsJsonAsync($"{item}/actions/{action.Id()}/complete", new { evidence_notes = "Done" });
        }

        _ = await client.PostAtAsync($"{item}/advance");
        _ = await client.PutAsJsonAsync($"{item}/disciplines/7", new { items = new[] { new { type = "sop", description = "Update" } } });
        _ = await client.PostAtAsync($"{item}/advance");
        using var verified = await client.PostAsJsonAsync($"{item}/verify-effectiveness", new { result = "effective", notes = "Ok" });
        using var closed = await client.PostAsJsonAsync($"{item}/close", new { recognition_notes = "Well done" });
        using var cancelClosed = await client.PostAtAsync($"{item}/cancel");
        var other = await client.CreateAsync(Reports, new { origin = "audit", title = "Audit" });
        using var cancelled = await client.PostAsJsonAsync($"{Reports}/{other.Id()}/cancel", new { reason = "Duplicate" });

        Assert.NotNull(corrective.GetProperty("capa_action_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlyClose.StatusCode);
        Assert.Equal(HttpStatusCode.OK, verified.StatusCode);
        Assert.Equal("verified", (await closed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelClosed.StatusCode);
        Assert.Equal("cancelled", (await cancelled.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }
}
