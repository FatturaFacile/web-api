// <copyright file="QualityMaintenanceMonitoringTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Api.QualityMaintenance;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Condition monitoring, indicators and the maintenance schedules over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class QualityMaintenanceMonitoringTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rules = "/api/v1/qmc/condition-rules";
    private const string Readings = "/api/v1/qmc/readings";
    private const string Kpis = "/api/v1/qmc/kpis";

    /// <summary>A rule is saved, checked, listed, changed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Rules_AreSaved_Checked_AndDeleted()
    {
        var world = await factory.SeedInventoryWorldAsync("QmcRules");
        var asset = await factory.AddAssetAsync(world.Tenant, "QR-1");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var rule = await client.CreateAsync(Rules, new { asset_id = asset, name = "Vibration", parameter_code = "vib", direction = "above", warning_threshold = 5, critical_threshold = 8 });
        var item = $"{Rules}/{rule.Id()}";
        using var empty = await client.PostAsJsonAsync(Rules, new { });
        using var incoherent = await client.PutAsJsonAsync(item, new { warning_threshold = 9 });
        using var foreignPlan = await client.PutAsJsonAsync(item, new { plan_id = Guid.NewGuid() });
        using var moved = await client.PutAsJsonAsync(item, new { asset_id = asset });
        using var unknownAsset = await client.PostAsJsonAsync(Rules, new { asset_id = Guid.NewGuid(), name = "X", parameter_code = "x", direction = "below", warning_threshold = 2, critical_threshold = 1 });
        using var denied = await reader.PostAsJsonAsync(Rules, new { asset_id = asset });
        using var changed = await client.PutAsJsonAsync(item, new { unit = "mm/s", cooldown_hours = 2 });
        using var listed = await reader.GetAtAsync($"{Rules}?asset_id={asset}&is_active=true&q=vib");
        using var shown = await reader.GetAtAsync(item);
        using var deleted = await client.DeleteAsync(new Uri(item, UriKind.Relative));
        using var gone = await reader.GetAtAsync(item);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, incoherent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignPlan.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, moved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownAsset.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("mm/s", (await changed.ReadJsonAsync()).GetProperty("data").GetProperty("unit").GetString());
        Assert.Equal([rule.Id()], (await listed.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A critical reading degrades the plant and opens one predictive work order.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CriticalReadings_OpenOneWorkOrder()
    {
        var world = await factory.SeedInventoryWorldAsync("QmcReadings");
        var asset = await factory.AddAssetAsync(world.Tenant, "QR-2");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rule = await client.CreateAsync(Rules, new { asset_id = asset, name = "Temperature", parameter_code = "temp", direction = "above", warning_threshold = 70, critical_threshold = 90, auto_work_order = true });
        var ruleId = rule.GetProperty("id").GetString();

        using var batch = await client.PostAsJsonAsync(Readings, new { readings = new[] { new { rule_id = ruleId, value = 95 }, new { rule_id = ruleId, value = 99 } } });
        using var profile = await client.GetAtAsync($"/api/v1/qmc/assets/{asset}/profile");
        using var unknown = await client.PostAsJsonAsync(Readings, new { rule_id = Guid.NewGuid(), value = 1 });
        using var empty = await client.PostAsJsonAsync(Readings, new { });
        using var wrong = await client.PostAsJsonAsync(Readings, new { rule_id = ruleId, value = "high" });
        using var listed = await client.GetAtAsync($"{Readings}?asset_id={asset}&rule_id={ruleId}&status=critical&source=manual&from=2020-01-01&to=2100-01-01");
        using var overview = await client.GetAtAsync($"{Kpis}/overview");
        using var normal = await client.PostAsJsonAsync(Readings, new { rule_id = ruleId, value = 20, source = "sensor" });
        _ = await client.PutAsJsonAsync($"{Rules}/{ruleId}", new { is_active = false });
        using var inactive = await client.PostAsJsonAsync(Readings, new { rule_id = ruleId, value = 20 });

        Assert.Equal(HttpStatusCode.Created, batch.StatusCode);
        var stored = (await batch.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Single(stored, x => x.GetProperty("work_order_id").ValueKind == System.Text.Json.JsonValueKind.String);
        Assert.Equal("degraded", (await profile.ReadJsonAsync()).GetProperty("data").GetProperty("operational_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Contains((await overview.ReadJsonAsync()).GetProperty("data").GetProperty("alerts").EnumerateArray(), x => string.Equals(x.GetProperty("type").GetString(), "condition_critical", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.Created, normal.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactive.StatusCode);
    }

    /// <summary>The indicators are empty without data and reject a bad period.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Kpis_AreAnswered()
    {
        var world = await factory.SeedInventoryWorldAsync("QmcKpis");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var qms = await reader.GetAtAsync($"{Kpis}/qms?from=2026-01-01&to=2026-03-31");
        using var cmms = await reader.GetAtAsync($"{Kpis}/cmms");
        using var reversed = await reader.GetAtAsync($"{Kpis}/qms?from=2026-02-01&to=2026-01-01");
        using var garbage = await reader.GetAtAsync($"{Kpis}/overview?from=never");

        var quality = (await qms.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, quality.GetProperty("inspections_completed").GetInt32());
        Assert.Equal(0, quality.GetProperty("overdue_capa_8d").GetInt32());
        Assert.Equal(0, (await cmms.ReadJsonAsync()).GetProperty("data").GetProperty("failures").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, garbage.StatusCode);
    }

    /// <summary>A run opens the work order of a due plan once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Schedules_OpenDuePlansOnce()
    {
        var world = await factory.SeedInventoryWorldAsync("QmcSchedules");
        var asset = await factory.AddAssetAsync(world.Tenant, "QR-3");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync("/api/v1/qmc/plans", new { asset_id = asset, name = "Overdue", recurrence_unit = "weekly", next_due_date = "2020-01-01", checklist = new[] { new { title = "Check" } } });
        var runner = factory.Services.GetRequiredService<QmcScheduleRunner>();

        var preview = await runner.RunAsync(dryRun: true, CancellationToken.None);
        var first = await runner.RunAsync(dryRun: false, CancellationToken.None);
        var second = await runner.RunAsync(dryRun: false, CancellationToken.None);

        Assert.Equal(1, preview[world.Tenant].WorkOrdersCreated);
        Assert.Empty(preview[world.Tenant].WorkOrderIds);
        Assert.Single(first[world.Tenant].WorkOrderIds);
        Assert.Equal(1, second[world.Tenant].SkippedOpenWorkOrder);
        Assert.Equal(0, second[world.Tenant].WorkOrdersCreated);
    }

    /// <summary>The next run is today before 04:10 and tomorrow from then on.</summary>
    /// <param name="hour">The hour.</param>
    /// <param name="minute">The minute.</param>
    /// <param name="expectedMinutes">The wait expected.</param>
    [Theory]
    [InlineData(4, 0, 10)]
    [InlineData(4, 10, 1440)]
    [InlineData(5, 10, 1380)]
    public void DelayUntilNextRun_IsPositive(int hour, int minute, int expectedMinutes) =>
        Assert.Equal(TimeSpan.FromMinutes(expectedMinutes), QmcScheduleHostedService.DelayUntilNextRun(new DateTime(2026, 1, 1, hour, minute, 0, DateTimeKind.Utc)));
}
