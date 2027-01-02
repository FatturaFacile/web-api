// <copyright file="SqliteTestDatabase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Infrastructure;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Infrastructure services over a private in-memory SQLite database (one open connection per instance). The Infrastructure
/// layer is registered on its own: some of its gateways need Application, Identity and API services, so the container is not
/// validated on build (the API host validates the whole graph) and only what a test resolves is created.
/// </summary>
public sealed class SqliteTestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection _connection;

    private SqliteTestDatabase(SqliteConnection connection, ServiceProvider services, TestCurrentUser currentUser)
    {
        _connection = connection;
        Services = services;
        CurrentUser = currentUser;
    }

    public ServiceProvider Services { get; }

    public TestCurrentUser CurrentUser { get; }

    public static async Task<SqliteTestDatabase> CreateAsync(IDictionary<string, string?>? settings = null, bool initialize = true)
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var values = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["Persistence:Provider"] = "Sqlite",
            ["Persistence:Initialization"] = "EnsureCreated",
        };
        foreach (var (key, value) in settings ?? new Dictionary<string, string?>(StringComparer.Ordinal))
        {
            values[key] = value;
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        var currentUser = new TestCurrentUser();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ICurrentUserService>(currentUser);
        services.AddInfrastructure(configuration, options => options.UseSqlite(connection, sqlite => sqlite.MigrationsAssembly(InfrastructureLayerRegistration.SqliteMigrationsAssembly)));

        var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        var database = new SqliteTestDatabase(connection, provider, currentUser);
        if (initialize)
        {
            await provider.InitializeDatabaseAsync();
        }

        return database;
    }

    public AsyncServiceScope CreateScope() => Services.CreateAsyncScope();

    public async Task InGlobalScopeAsync(Func<ApplicationDbContext, Task> action)
    {
        await using var scope = CreateScope();
        using (scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope())
        {
            await action(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
        }
    }

    public async Task<T> InTenantAsync<T>(Guid? tenantId, Func<ApplicationDbContext, IServiceProvider, Task<T>> action)
    {
        await using var scope = CreateScope();
        scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
        return await action(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(), scope.ServiceProvider);
    }

    public async ValueTask DisposeAsync()
    {
        await Services.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
