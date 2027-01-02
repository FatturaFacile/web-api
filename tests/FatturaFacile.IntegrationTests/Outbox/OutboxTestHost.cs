// <copyright file="OutboxTestHost.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Contracts;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Infrastructure;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Npgsql;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>
/// The Infrastructure layer over a private database (a SQLite file, or a PostgreSQL database built by the migrations), so
/// that concurrent scopes use their own connections, with a clock the test moves and the consumers the test registers.
/// </summary>
public sealed class OutboxTestHost : IAsyncDisposable
{
    private readonly string _directory;

    private OutboxTestHost(string directory, ServiceProvider services, OutboxTestClock clock)
    {
        _directory = directory;
        Services = services;
        Clock = clock;
    }

    public ServiceProvider Services { get; }

    public OutboxTestClock Clock { get; }

    public OutboxOptions Options => Services.GetRequiredService<IOptions<OutboxOptions>>().Value;

    public Guid Tenant { get; private set; }

    public static async Task<OutboxTestHost> CreateAsync(Action<IServiceCollection>? configure = null, string provider = OutboxProviders.Sqlite)
    {
        var directory = Directory.CreateTempSubdirectory("fatturafacile-outbox").FullName;
        var postgreSql = string.Equals(provider, OutboxProviders.PostgreSql, StringComparison.Ordinal);
        var database = $"outbox_{Guid.CreateVersion7():N}";
        var connectionString = postgreSql
            ? new NpgsqlConnectionStringBuilder(OutboxProviders.PostgreSqlServer) { Database = database, Pooling = false }.ConnectionString
            : $"Data Source={Path.Combine(directory, "outbox.sqlite")};Pooling=False";
        if (postgreSql && !string.IsNullOrWhiteSpace(OutboxProviders.PostgreSqlTemplate))
        {
            await CopyDatabaseAsync(OutboxProviders.PostgreSqlTemplate, database);
        }

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["Persistence:Provider"] = provider,
                ["Persistence:ConnectionString"] = connectionString,
                ["Persistence:Initialization"] = postgreSql ? "Migrate" : "EnsureCreated",
            })
            .Build();
        var clock = new OutboxTestClock();
        var services = new ServiceCollection();
        _ = services.AddLogging();
        _ = services.AddSingleton<ICurrentUserService>(new TestCurrentUser());
        _ = services.AddSingleton<TimeProvider>(clock);
        configure?.Invoke(services);
        _ = services.AddInfrastructure(configuration, options => _ = postgreSql
            ? options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsAssembly(InfrastructureLayerRegistration.PostgreSqlMigrationsAssembly))
            : options.UseSqlite(connectionString, sqlite => sqlite.MigrationsAssembly(InfrastructureLayerRegistration.SqliteMigrationsAssembly)));

        var host = new OutboxTestHost(directory, services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true }), clock);
        await host.Services.InitializeDatabaseAsync();
        host.Tenant = await host.AddTenantAsync("Outbox");
        return host;
    }

    public async Task<Guid> AddTenantAsync(string name)
    {
        await using var scope = Services.CreateAsyncScope();
        using (scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope())
        {
            var tenant = await TestData.AddTenantAsync(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(), name);
            return tenant.Id;
        }
    }

    public async Task<T> InTenantAsync<T>(Guid tenant, Func<ApplicationDbContext, IServiceProvider, Task<T>> action)
    {
        await using var scope = Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenant);
        return await action(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(), scope.ServiceProvider);
    }

    /// <summary>Raises events and saves them, as a command handler does.</summary>
    /// <param name="events">The events, all of one tenant.</param>
    /// <returns>The number of rows saved.</returns>
    public Task<int> SaveEventsAsync(params IDomainEvent[] events) => InTenantAsync(events[0].TenantId, (context, services) =>
    {
        var collector = services.GetRequiredService<IDomainEventCollector>();
        foreach (var domainEvent in events)
        {
            collector.Collect(domainEvent);
        }

        return context.SaveChangesAsync();
    });

    public InvoiceIssued Invoice(Guid? aggregate = null, Guid? tenant = null) => new()
    {
        AggregateId = aggregate ?? Guid.CreateVersion7(),
        TenantId = tenant ?? Tenant,
        OccurredAt = Clock.GetUtcNow(),
        InvoiceNumber = "2026-0001",
        CustomerId = Guid.CreateVersion7(),
        Currency = "CHF",
        TotalAmount = 100m,
    };

    public async Task<IReadOnlyList<OutboxMessage>> MessagesAsync() => await InTenantAsync(Tenant, (context, _) =>
        context.OutboxMessages.IgnoreQueryFilters().AsNoTracking().OrderBy(m => m.Sequence).ToListAsync());

    public OutboxRelay Relay(IEventPublisher? publisher = null) => new(
        Services.GetRequiredService<IServiceScopeFactory>(),
        publisher ?? Services.GetRequiredService<IEventPublisher>(),
        Services.GetRequiredService<IOptions<OutboxOptions>>(),
        new OutboxRelayState(Clock),
        Clock,
        NullLogger<OutboxRelay>.Instance);

    public async ValueTask DisposeAsync()
    {
        await using (var scope = Services.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            if (context.Database.IsNpgsql())
            {
                _ = await context.Database.EnsureDeletedAsync();
            }
        }

        await Services.DisposeAsync();
        SqliteConnection.ClearAllPools();
        Directory.Delete(_directory, recursive: true);
    }

    /// <summary>
    /// Copies a migrated database: applying every migration to every test database takes far longer than the test itself.
    /// Identifiers cannot be parameters, and both names come from the test run, not from a user.
    /// </summary>
    /// <param name="template">The migrated database.</param>
    /// <param name="database">The database to create.</param>
    /// <returns>A task.</returns>
    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Database names of the test run.")]
    private static async Task CopyDatabaseAsync(string template, string database)
    {
        var builder = new NpgsqlConnectionStringBuilder(OutboxProviders.PostgreSqlServer) { Pooling = false };
        await using var connection = new NpgsqlConnection(builder.ConnectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = $"CREATE DATABASE \"{database}\" TEMPLATE \"{template}\"";
        _ = await command.ExecuteNonQueryAsync();
    }
}
