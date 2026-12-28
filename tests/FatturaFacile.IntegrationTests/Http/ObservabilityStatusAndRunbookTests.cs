// <copyright file="ObservabilityStatusAndRunbookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using FatturaFacile.Api.Observability;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Observability;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The runbooks, the maintenance windows, the public status page and the scrape endpoint.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ObservabilityStatusAndRunbookTests(ObservabilityFactory factory) : IClassFixture<ObservabilityFactory>
{
    private const string Admin = "/api/v1/admin/observability";

    /// <summary>A runbook is created, linked to a rule, changed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Runbooks_AreManagedAndDetachedOnDelete()
    {
        var world = await factory.SeedCatalogWorldAsync("ObsRunbooks");
        using var owner = await factory.CreateHttpsClient().AuthorizeAsync(world.OwnerEmail);
        using var admin = await factory.CreateHttpsClient().AuthorizeAsync(ApiFactory.AdminEmail);
        var body = new
        {
            title = "Database down",
            steps = new[] { new { title = "Check the server", detail = "Connections" } },
            escalation = new[] { new { level = 1, contact = "ops", after_minutes = 5 } },
            oncall = new { rotation = "weekly", timezone = "Europe/Zurich", members = new[] { new { name = "Ada" } } },
        };

        using var created = await admin.PostJsonAsync(Admin + "/runbooks", body);
        using var invalid = await admin.PostJsonAsync(Admin + "/runbooks", new { title = "x", oncall = new { timezone = "Nowhere/City" } });
        var id = (await created.DataAsync()).GetProperty("id").GetGuid();
        using var rule = await admin.PostJsonAsync(Admin + "/alert-rules", new { name = "Linked", metric = "health_check_failures", @operator = ">", threshold = 100, window_minutes = 5, severity = "info", cooldown_minutes = 0, runbook_id = id });
        var ruleId = (await rule.DataAsync()).GetProperty("id").GetGuid();
        using var shown = await admin.GetAtAsync(Admin + $"/runbooks/{id}");
        using var updated = await admin.PutAsJsonAsync(Admin + $"/runbooks/{id}", new { title = "Renamed", steps = new[] { new { title = "Restart" } } });
        using var list = await admin.GetAtAsync(Admin + "/runbooks");
        using var forbidden = await owner.GetAtAsync(Admin + "/runbooks");
        using var anonymous = factory.CreateHttpsClient();
        using var unsigned = await anonymous.GetAtAsync(Admin + "/runbooks");
        using var deleted = await admin.DeleteAtAsync(Admin + $"/runbooks/{id}");
        using var gone = await admin.GetAtAsync(Admin + $"/runbooks/{id}");
        using var missing = await admin.PutAsJsonAsync(Admin + $"/runbooks/{id}", body);
        using var detached = await admin.GetAtAsync(Admin + $"/alert-rules/{ruleId}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(1, (await shown.DataAsync()).GetProperty("rule_count").GetInt32());
        var changed = await updated.DataAsync();
        Assert.Equal("Renamed", changed.GetProperty("title").GetString());
        Assert.Equal("weekly", changed.GetProperty("oncall").GetProperty("rotation").GetString());
        Assert.Contains((await list.DataAsync()).EnumerateArray(), r => r.GetProperty("id").GetGuid() == id);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, (await detached.DataAsync()).GetProperty("runbook_id").ValueKind);
    }

    /// <summary>A running window puts its components in maintenance on the public page.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MaintenanceWindows_ShowOnThePublicStatusPage()
    {
        var world = await factory.SeedCatalogWorldAsync("ObsStatus");
        using var owner = await factory.CreateHttpsClient().AuthorizeAsync(world.OwnerEmail);
        using var admin = await factory.CreateHttpsClient().AuthorizeAsync(ApiFactory.AdminEmail);
        using var anonymous = factory.CreateHttpsClient();
        var now = DateTimeOffset.UtcNow;
        var window = new { title = "Upgrade", components = new[] { "core_api" }, starts_at = now.AddHours(-1), ends_at = now.AddHours(1) };

        using var created = await admin.PostJsonAsync(Admin + "/maintenance-windows", window);
        using var invalid = await admin.PostJsonAsync(Admin + "/maintenance-windows", new { title = "x", components = new[] { "nope" }, starts_at = now, ends_at = now.AddHours(-1) });
        using var forbidden = await owner.PostJsonAsync(Admin + "/maintenance-windows", window);
        var id = (await created.DataAsync()).GetProperty("id").GetGuid();
        await RollupAsync();
        using var running = await anonymous.GetAtAsync("/api/v1/public/status");
        using var list = await admin.GetAtAsync(Admin + "/maintenance-windows");
        using var updated = await admin.PutAsJsonAsync(Admin + $"/maintenance-windows/{id}", new { title = "Later", starts_at = now.AddDays(1), ends_at = now.AddDays(2) });
        using var upcoming = await anonymous.GetAtAsync("/api/v1/public/status");
        using var deleted = await admin.DeleteAtAsync(Admin + $"/maintenance-windows/{id}");
        using var missing = await admin.DeleteAtAsync(Admin + $"/maintenance-windows/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        var page = await running.DataAsync();
        var core = page.GetProperty("components").EnumerateArray().Single(c => string.Equals(c.GetProperty("key").GetString(), "core_api", StringComparison.Ordinal));
        Assert.Equal("maintenance", core.GetProperty("status").GetString());
        Assert.Equal(90, core.GetProperty("history").GetArrayLength());
        Assert.NotEmpty(page.GetProperty("maintenance").GetProperty("active").EnumerateArray());
        Assert.NotEmpty((await list.DataAsync()).EnumerateArray());
        Assert.Equal("core_api", (await updated.DataAsync()).GetProperty("components")[0].GetString());
        Assert.Contains((await upcoming.DataAsync()).GetProperty("maintenance").GetProperty("upcoming").EnumerateArray(), w => w.GetProperty("id").GetGuid() == id);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>Only the holder of the token reads the metrics.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Metrics_NeedTheScrapeToken()
    {
        using var anonymous = factory.CreateHttpsClient();
        using var traffic = await anonymous.GetAtAsync("/api/v1/public/status");
        using var refused = await anonymous.GetAtAsync("/metrics");
        anonymous.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "wrong");
        using var wrong = await anonymous.GetAtAsync("/metrics");
        anonymous.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "scrape-test-token");
        using var scraped = await anonymous.GetAtAsync("/metrics");

        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.OK, scraped.StatusCode);
        Assert.Equal("text/plain", scraped.Content.Headers.ContentType?.MediaType);
        var text = await scraped.Content.ReadAsStringAsync();
        Assert.Contains("fatturafacile_http_requests_total{method=\"GET\",route=\"/api/v", text, StringComparison.Ordinal);
        Assert.Contains("fatturafacile_database_up 1", text, StringComparison.Ordinal);
    }

    /// <summary>Addresses and ranges are matched, also for mapped IPv4 addresses.</summary>
    /// <param name="address">The caller.</param>
    /// <param name="expected">Whether it may scrape.</param>
    [Theory]
    [InlineData("10.1.2.3", true)]
    [InlineData("::ffff:10.1.2.3", true)]
    [InlineData("192.168.1.5", true)]
    [InlineData("192.168.1.6", false)]
    public void Access_MatchesAddresses(string address, bool expected) =>
        Assert.Equal(expected, MetricsScrapeAccess.IsAllowed(["10.0.0.0/8", "192.168.1.5"], IPAddress.Parse(address)));

    /// <summary>Without a token or an allowed address the endpoint does not exist.</summary>
    [Fact]
    public void Access_IsAbsentWhenNotConfigured() =>
        Assert.Equal(StatusCodes.Status404NotFound, MetricsScrapeAccess.Check(new ObservabilityOptions(), new DefaultHttpContext().Request));

    private async Task RollupAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        await scope.ServiceProvider.GetRequiredService<SnapshotRecorder>().RecordAsync(CancellationToken.None);
        await scope.ServiceProvider.GetRequiredService<StatusDailyRollup>().RecordAsync(CancellationToken.None);
    }
}
