// <copyright file="ObservabilityAlertingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Observability;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The golden signals, the trace explorer, the service level objectives, the alert rules and the incidents.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ObservabilityAlertingTests(ObservabilityFactory factory) : IClassFixture<ObservabilityFactory>
{
    private const string Admin = "/api/v1/admin/observability";

    /// <summary>Recorded traffic feeds the dashboard, the explorer and the objectives.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Signals_ComeFromTheRecordedTraffic()
    {
        var world = await factory.SeedCatalogWorldAsync("ObsSignals");
        using var owner = await factory.CreateHttpsClient().AuthorizeAsync(world.OwnerEmail);
        using var admin = await factory.CreateHttpsClient().AuthorizeAsync(ApiFactory.AdminEmail);
        using var traffic = await owner.GetAtAsync("/api/v1/security/dashboard");
        await RoundAsync();

        using var golden = await admin.GetAtAsync(Admin + "/golden-signals?window_minutes=60&points=12");
        using var explorer = await admin.GetAtAsync(Admin + $"/explorer?tenant_id={world.Tenant}&status=2xx&route=security");
        using var slo = await admin.GetAtAsync(Admin + "/slo");
        using var saved = await admin.PutAsJsonAsync(Admin + "/slo/core_api", new { availability_target = 99, latency_target_ms = 10000, latency_compliance_target = 90, window_days = 7 });
        using var unknown = await admin.PutAsJsonAsync(Admin + "/slo/nope", new { availability_target = 99, latency_target_ms = 10, latency_compliance_target = 90, window_days = 7 });
        using var invalidSlo = await admin.PutAsJsonAsync(Admin + "/slo/core_api", new { availability_target = 10 });
        using var badGolden = await admin.GetAtAsync(Admin + "/golden-signals?window_minutes=1");
        using var badExplorer = await admin.GetAtAsync(Admin + "/explorer?trace_id=xyz&limit=0");
        using var forbidden = await owner.GetAtAsync(Admin + "/golden-signals");
        using var anonymous = factory.CreateHttpsClient();
        using var unsigned = await anonymous.GetAtAsync(Admin + "/slo");

        var signals = await golden.DataAsync();
        Assert.True(signals.GetProperty("has_data").GetBoolean());
        Assert.True(signals.GetProperty("current").GetProperty("requests").GetInt64() > 0);
        Assert.NotEmpty(signals.GetProperty("series").EnumerateArray());
        Assert.NotEmpty((await explorer.DataAsync()).GetProperty("requests").EnumerateArray());
        var report = (await slo.DataAsync()).EnumerateArray().ToList();
        Assert.Equal(5, report.Count);
        Assert.Equal("no_data", Component(report, "background_workers").GetProperty("status").GetString());
        Assert.Equal("meeting", Component(report, "database").GetProperty("status").GetString());
        var core = await saved.DataAsync();
        Assert.Equal(7, core.GetProperty("objective").GetProperty("window_days").GetInt32());
        Assert.True(core.GetProperty("latency_met").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidSlo.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badGolden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badExplorer.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
    }

    /// <summary>A breached rule opens one incident that can be acknowledged, resolved and published.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Rules_OpenIncidentsThatFollowTheirLifeCycle()
    {
        using var admin = await factory.CreateHttpsClient().AuthorizeAsync(ApiFactory.AdminEmail);
        var rule = new
        {
            name = "Healthy database",
            metric = "health_check_failures",
            @operator = "<",
            threshold = 1,
            window_minutes = 5,
            severity = "critical",
            cooldown_minutes = 0,
        };

        using var created = await admin.PostJsonAsync(Admin + "/alert-rules", rule);
        using var invalid = await admin.PostJsonAsync(Admin + "/alert-rules", new { name = "x", metric = "queue_depth", channels = new[] { new { type = "webhook", target = "https://localhost/x" } } });
        var id = (await created.DataAsync()).GetProperty("id").GetGuid();
        await RoundAsync();
        await RoundAsync();

        using var shown = await admin.GetAtAsync(Admin + $"/alert-rules/{id}");
        using var list = await admin.GetAtAsync(Admin + "/incidents?status=active&severity=critical");
        var incident = Assert.Single((await list.DataAsync()).EnumerateArray().ToList());
        var incidentId = incident.GetProperty("id").GetGuid();
        using var published = await admin.PutAsJsonAsync(Admin + $"/incidents/{incidentId}/publication", new { @public = true, title = "Database" });
        using var untitled = await admin.PutAsJsonAsync(Admin + $"/incidents/{incidentId}/publication", new { @public = true });
        using var acknowledged = await admin.PostJsonAsync(Admin + $"/incidents/{incidentId}/acknowledge", new { });
        using var again = await admin.PostJsonAsync(Admin + $"/incidents/{incidentId}/acknowledge", new { });
        using var resolved = await admin.PostJsonAsync(Admin + $"/incidents/{incidentId}/resolve", new { });
        using var twice = await admin.PostJsonAsync(Admin + $"/incidents/{incidentId}/resolve", new { });
        using var missing = await admin.PostJsonAsync(Admin + $"/incidents/{Guid.CreateVersion7()}/resolve", new { });
        using var updated = await admin.PutAsJsonAsync(Admin + $"/alert-rules/{id}", new { name = "Renamed", metric = "health_check_failures", @operator = ">", threshold = 0, window_minutes = 5, severity = "info", cooldown_minutes = 1, enabled = false });
        using var deleted = await admin.DeleteAtAsync(Admin + $"/alert-rules/{id}");
        using var gone = await admin.GetAtAsync(Admin + $"/alert-rules/{id}");
        using var rules = await admin.GetAtAsync(Admin + "/alert-rules");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(1, (await shown.DataAsync()).GetProperty("open_incidents").GetInt32());
        Assert.Equal(2, incident.GetProperty("occurrences").GetInt32());
        Assert.Equal(HttpStatusCode.OK, published.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, untitled.StatusCode);
        Assert.Equal(HttpStatusCode.OK, acknowledged.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("Renamed", (await updated.DataAsync()).GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.DoesNotContain((await rules.DataAsync()).EnumerateArray(), r => r.GetProperty("id").GetGuid() == id);
    }

    private static JsonElement Component(List<JsonElement> report, string key) =>
        report.Single(r => string.Equals(r.GetProperty("component").GetString(), key, StringComparison.Ordinal));

    private async Task RoundAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        await scope.ServiceProvider.GetRequiredService<SnapshotRecorder>().RecordAsync(CancellationToken.None);
        _ = await scope.ServiceProvider.GetRequiredService<AlertRuleEvaluator>().EvaluateAsync(CancellationToken.None);
    }
}
