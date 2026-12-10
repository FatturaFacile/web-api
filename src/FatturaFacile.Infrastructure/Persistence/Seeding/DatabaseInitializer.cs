// <copyright file="DatabaseInitializer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Default <see cref="IDatabaseInitializer"/>: the seeders run in order inside a global tenant scope.
/// </summary>
/// <param name="context">The context.</param>
/// <param name="seeders">The seeders.</param>
/// <param name="tenantProvider">The tenant provider (global scope).</param>
/// <param name="options">The persistence settings.</param>
/// <param name="logger">The logger.</param>
public sealed partial class DatabaseInitializer(
    ApplicationDbContext context,
    IEnumerable<IDataSeeder> seeders,
    ITenantProvider tenantProvider,
    IOptions<PersistenceOptions> options,
    ILogger<DatabaseInitializer> logger) : IDatabaseInitializer
{
    /// <inheritdoc/>
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var mode = options.Value.Initialization;
        var providerName = context.Database.ProviderName ?? "Unknown";
        LogInitializationStarting(logger, providerName, mode);

        try
        {
            await PrepareSchemaAsync(mode, providerName, cancellationToken).ConfigureAwait(false);
            LogSchemaReady(logger, providerName, mode);

            var orderedSeeders = seeders.OrderBy(s => s.Order).ToList();
            using (tenantProvider.BeginGlobalScope())
            {
                foreach (var seeder in orderedSeeders)
                {
                    await seeder.SeedAsync(cancellationToken).ConfigureAwait(false);
                    LogSeederCompleted(logger, seeder.GetType().Name);
                }
            }

            LogInitializationCompleted(logger, providerName, orderedSeeders.Count);
        }
        catch (Exception ex)
        {
            LogInitializationFailed(logger, providerName, mode, ex);
            throw;
        }
    }

    [LoggerMessage(EventId = 2000, Level = LogLevel.Information, Message = "Starting database initialization (provider {Provider}, mode {Mode})")]
    private static partial void LogInitializationStarting(ILogger logger, string provider, DatabaseInitializationMode mode);

    [LoggerMessage(EventId = 2001, Level = LogLevel.Information, Message = "Database schema ready (provider {Provider}, initialization mode {Mode})")]
    private static partial void LogSchemaReady(ILogger logger, string provider, DatabaseInitializationMode mode);

    [LoggerMessage(EventId = 2002, Level = LogLevel.Information, Message = "Database EnsureCreated completed (provider {Provider}, created {Created})")]
    private static partial void LogEnsureCreatedResult(ILogger logger, string provider, bool created);

    [LoggerMessage(EventId = 2003, Level = LogLevel.Information, Message = "Applying {Count} pending EF Core migration(s) on {Provider}: {Migrations}")]
    private static partial void LogApplyingMigrations(ILogger logger, string provider, int count, string migrations);

    [LoggerMessage(EventId = 2004, Level = LogLevel.Information, Message = "Applied {Count} EF Core migration(s) on {Provider}")]
    private static partial void LogMigrationsApplied(ILogger logger, string provider, int count);

    [LoggerMessage(EventId = 2005, Level = LogLevel.Information, Message = "No pending EF Core migrations found on {Provider}")]
    private static partial void LogNoPendingMigrations(ILogger logger, string provider);

    [LoggerMessage(EventId = 2006, Level = LogLevel.Information, Message = "Seeder {Seeder} completed")]
    private static partial void LogSeederCompleted(ILogger logger, string seeder);

    [LoggerMessage(EventId = 2007, Level = LogLevel.Information, Message = "Database initialization completed (provider {Provider}, seeders executed {SeederCount})")]
    private static partial void LogInitializationCompleted(ILogger logger, string provider, int seederCount);

    [LoggerMessage(EventId = 2008, Level = LogLevel.Error, Message = "Database initialization failed (provider {Provider}, mode {Mode})")]
    private static partial void LogInitializationFailed(ILogger logger, string provider, DatabaseInitializationMode mode, Exception exception);

    private async Task PrepareSchemaAsync(DatabaseInitializationMode mode, string providerName, CancellationToken cancellationToken)
    {
        switch (mode)
        {
            case DatabaseInitializationMode.EnsureCreated:
                var created = await context.Database.EnsureCreatedAsync(cancellationToken).ConfigureAwait(false);
                LogEnsureCreatedResult(logger, providerName, created);
                break;

            case DatabaseInitializationMode.Migrate:
                var pending = (await context.Database.GetPendingMigrationsAsync(cancellationToken).ConfigureAwait(false)).ToArray();
                if (pending.Length > 0)
                {
                    if (logger.IsEnabled(LogLevel.Information))
                    {
                        var migrations = string.Join(", ", pending);
                        LogApplyingMigrations(logger, providerName, pending.Length, migrations);
                    }

                    await context.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
                    LogMigrationsApplied(logger, providerName, pending.Length);
                }
                else
                {
                    LogNoPendingMigrations(logger, providerName);
                    await context.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
                }

                break;

            case DatabaseInitializationMode.None:
                break;

            default:
                throw new InvalidOperationException($"Unsupported database initialization mode '{mode}'.");
        }
    }
}
