// <copyright file="ApiFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The API host over a private shared-cache in-memory SQLite database, seeded with the development administrator.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@api.test";

    private readonly string _connectionString = $"Data Source=file:ff-{Guid.NewGuid():N}?mode=memory&cache=shared";
    private readonly SqliteConnection _keepAlive;

    public ApiFactory()
    {
        // The in-memory database lives as long as one connection stays open.
        _keepAlive = new SqliteConnection(_connectionString);
        _keepAlive.Open();
    }

    protected virtual string EnvironmentName => "Testing";

    public HttpClient CreateHttpsClient(bool handleCookies = true) => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        HandleCookies = handleCookies,
        AllowAutoRedirect = false,
    });

    public async Task<T> InGlobalScopeAsync<T>(Func<ApplicationDbContext, Task<T>> action)
    {
        await using var scope = Services.CreateAsyncScope();
        using (scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope())
        {
            return await action(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
        }
    }

    protected virtual void ConfigureSettings(IDictionary<string, string?> settings)
    {
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var settings = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["Persistence:Provider"] = "Sqlite",
            ["Persistence:ConnectionString"] = _connectionString,
            ["Persistence:Initialization"] = "EnsureCreated",
            ["Persistence:SeedDevelopmentData"] = "true",
            ["Persistence:DevelopmentAdmin:Email"] = AdminEmail,
            ["Persistence:DevelopmentAdmin:Password"] = TestData.Password,
            ["Tenancy:RequireRequestContext"] = "false",
            ["AuditLedger:AllowDevelopmentFallbackKey"] = "true",
            ["AuditStorage:Directory"] = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-audit", Guid.NewGuid().ToString("N")),
            ["RateLimiting:PermitsPerMinute"] = "100000",
            ["RateLimiting:AuthPermitsPerMinute"] = "100000",
            ["RateLimiting:RfqPortalPermitsPerMinute"] = "100000",
            ["RateLimiting:ChildcareFamilyPermitsPerMinute"] = "100000",
            ["HrDocumentStorage:Directory"] = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-hr-documents", Guid.NewGuid().ToString("N")),
            ["RfqStorage:Directory"] = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-rfq", Guid.NewGuid().ToString("N")),
            ["SafetySheetStorage:Directory"] = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-safety-sheets", Guid.NewGuid().ToString("N")),
            ["PrintAssetStorage:Directory"] = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-print-assets", Guid.NewGuid().ToString("N")),
            ["SdiStorage:Directory"] = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-sdi", Guid.NewGuid().ToString("N")),
            ["SignatureStorage:Directory"] = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-signatures", Guid.NewGuid().ToString("N")),
            ["RateLimiting:ElectronicSignaturePortalPermitsPerMinute"] = "100000",
            ["RateLimiting:ElectronicSignatureChallengePermitsPerMinute"] = "100000",
            ["Observability:CaptureEnabled"] = "false",
            ["Observability:ProbesEnabled"] = "false",
            ["Observability:SnapshotsEnabled"] = "false",
            ["Cors:AllowedOrigins:0"] = "https://spa.test",
            ["Serilog:MinimumLevel:Default"] = "Warning",
            ["Auth:AccessTokenLifetimeMinutes"] = 30.ToString(CultureInfo.InvariantCulture),
        };
        ConfigureSettings(settings);

        builder.UseEnvironment(EnvironmentName);
        foreach (var (key, value) in settings)
        {
            builder.UseSetting(key, value);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _keepAlive.Dispose();
        }

        base.Dispose(disposing);
    }
}
