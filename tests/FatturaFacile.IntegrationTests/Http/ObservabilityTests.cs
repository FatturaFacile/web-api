// <copyright file="ObservabilityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Api.Observability;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Siem;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The performance profiler, the institutional connectors and the background failure capture.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ObservabilityTests(ObservabilityFactory factory) : IClassFixture<ObservabilityFactory>
{
    private const string Profiler = "/api/v1/admin/observability/profiler";

    private const string Connectors = "/api/v1/admin/observability/connectors";

    private static readonly Action<ILogger, Guid, Exception?> Failure =
        LoggerMessage.Define<Guid>(LogLevel.Error, new EventId(1, "RunnerFailed"), "Run of tenant {TenantId} failed");

    /// <summary>Requests and statements are captured and reported to platform administrators only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Profiler_ReportsTheCapturedActivity()
    {
        var world = await factory.SeedCatalogWorldAsync("ObsProfiler");
        using var owner = await factory.CreateHttpsClient().AuthorizeAsync(world.OwnerEmail);
        using var admin = await factory.CreateHttpsClient().AuthorizeAsync(ApiFactory.AdminEmail);
        using var anonymous = factory.CreateHttpsClient();
        using var traffic = await owner.GetAtAsync("/api/v1/security/dashboard");

        using var endpoints = await admin.GetAtAsync(Profiler + "/slow-endpoints?limit=100");
        using var queries = await admin.GetAtAsync(Profiler + "/slow-queries?hours=1&limit=100");
        using var noisy = await admin.GetAtAsync(Profiler + "/noisy-neighbors");
        using var statements = await admin.GetAtAsync(Profiler + "/statements");
        using var forbidden = await owner.GetAtAsync(Profiler + "/slow-queries");
        using var unsigned = await anonymous.GetAtAsync(Profiler + "/slow-endpoints");
        using var invalid = await admin.GetAtAsync(Profiler + "/slow-queries?hours=0&limit=1000");

        Assert.Contains((await endpoints.DataAsync()).EnumerateArray(), r => r.GetProperty("route").GetString()!.EndsWith("security/dashboard", StringComparison.Ordinal));
        var captured = (await queries.DataAsync()).EnumerateArray().ToList();
        Assert.NotEmpty(captured);
        Assert.All(captured, q => Assert.DoesNotContain("observability_", q.GetProperty("sql").GetString(), StringComparison.OrdinalIgnoreCase));
        Assert.Contains((await noisy.DataAsync()).EnumerateArray(), r => r.GetProperty("tenant_id").GetGuid() == world.Tenant);
        var report = await statements.DataAsync();
        Assert.False(report.GetProperty("available").GetBoolean());
        Assert.Equal("not_postgres", report.GetProperty("reason").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>Thresholds are validated, stored and read back.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AreUpdatedPartially()
    {
        using var admin = await factory.CreateHttpsClient().AuthorizeAsync(ApiFactory.AdminEmail);

        using var saved = await admin.PutAsJsonAsync(Profiler + "/settings", new { retention_days = 30 });
        using var read = await admin.GetAtAsync(Profiler + "/settings");
        using var invalid = await admin.PutAsJsonAsync(Profiler + "/settings", new { retention_days = 0, n_plus_one_threshold = 1 });

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var settings = await read.DataAsync();
        Assert.Equal(30, settings.GetProperty("retention_days").GetInt32());
        Assert.Equal(2, settings.GetProperty("n_plus_one_threshold").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>Probes change the state, maintenance is announced, and companies do not see technical details.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Connectors_AreProbedAndAnnounced()
    {
        var world = await factory.SeedCatalogWorldAsync("ObsConnectors");
        using var reader = await factory.CreateHttpsClient().AuthorizeAsync(world.ReaderEmail);
        using var admin = await factory.CreateHttpsClient().AuthorizeAsync(ApiFactory.AdminEmail);

        factory.Probe.Up = false;
        for (var i = 0; i < 3; i++)
        {
            using var probe = await admin.PostJsonAsync(Connectors + "/probe", new { key = "vies" });
            Assert.Equal(HttpStatusCode.OK, probe.StatusCode);
        }

        using var index = await admin.GetAtAsync(Connectors);
        using var history = await admin.GetAtAsync(Connectors + "/vies/history?hours=2");
        using var maintenance = await admin.PutAsJsonAsync(Connectors + "/sdi/maintenance", new { maintenance = true, message = "Planned" });
        using var summary = await reader.GetAtAsync("/api/v1/system/connector-status");
        using var unknown = await admin.GetAtAsync(Connectors + "/nope/history");
        using var unknownMaintenance = await admin.PutAsJsonAsync(Connectors + "/nope/maintenance", new { maintenance = true });
        using var invalid = await admin.PutAsJsonAsync(Connectors + "/sdi/maintenance", new { });
        using var badProbe = await admin.PostJsonAsync(Connectors + "/probe", new { key = "nope" });
        using var forbidden = await reader.GetAtAsync(Connectors);
        factory.Probe.Up = true;

        var vies = (await index.DataAsync()).EnumerateArray().Single(c => string.Equals(c.GetProperty("key").GetString(), "vies", StringComparison.Ordinal));
        Assert.Equal("outage", vies.GetProperty("status").GetString());
        Assert.Equal("HTTP 503", vies.GetProperty("last_error").GetString());
        Assert.Equal(24, vies.GetProperty("history").GetArrayLength());
        Assert.Equal(3, (await history.DataAsync()).GetProperty("checks").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, maintenance.StatusCode);
        var shown = await summary.DataAsync();
        Assert.Equal("outage", shown.GetProperty("overall").GetString());
        var sdi = shown.GetProperty("connectors").EnumerateArray().Single(c => string.Equals(c.GetProperty("key").GetString(), "sdi", StringComparison.Ordinal));
        Assert.Equal("maintenance", sdi.GetProperty("status").GetString());
        Assert.Equal("Planned", sdi.GetProperty("maintenance_message").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownMaintenance.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badProbe.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    /// <summary>An error logged by a background runner becomes a technical error of its company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task BackgroundFailures_AreRecorded()
    {
        var tenant = Guid.CreateVersion7();
        var logger = factory.Services.GetRequiredService<ILoggerFactory>().CreateLogger("FatturaFacile.Api.Tests.SampleRunner");
        LogRunnerFailure(logger, new InvalidOperationException("boom"), tenant);

        List<TechnicalErrorLog> rows = [];
        for (var i = 0; i < 100 && rows.Count == 0; i++)
        {
            await Task.Delay(50);
            rows = await factory.InGlobalScopeAsync(db => db.Set<TechnicalErrorLog>().IgnoreQueryFilters().Where(e => e.TenantId == tenant).ToListAsync());
        }

        var row = Assert.Single(rows);
        Assert.Equal(ServiceComponents.QueueWorker, row.ServiceComponent);
        Assert.Equal("SampleRunner", row.RequestRoute);
        Assert.NotNull(factory.Services.GetRequiredService<BackgroundFailureSink>());
        Assert.False(await factory.InGlobalScopeAsync(db => db.Set<SlowQueryCapture>().AnyAsync(q => q.SqlText.Contains("observability_"))));
    }

    private static void LogRunnerFailure(ILogger logger, Exception exception, Guid tenant) => Failure(logger, tenant, exception);
}
