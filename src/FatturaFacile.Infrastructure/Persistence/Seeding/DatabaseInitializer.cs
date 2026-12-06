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
        if (mode == DatabaseInitializationMode.EnsureCreated)
        {
            _ = await context.Database.EnsureCreatedAsync(cancellationToken).ConfigureAwait(false);
        }
        else if (mode == DatabaseInitializationMode.Migrate)
        {
            await context.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
        }

        LogSchemaReady(logger, mode);
        using (tenantProvider.BeginGlobalScope())
        {
            foreach (var seeder in seeders.OrderBy(s => s.Order))
            {
                await seeder.SeedAsync(cancellationToken).ConfigureAwait(false);
                LogSeederCompleted(logger, seeder.GetType().Name);
            }
        }
    }

    [LoggerMessage(EventId = 2000, Level = LogLevel.Information, Message = "Database schema ready (initialization mode {Mode})")]
    private static partial void LogSchemaReady(ILogger logger, DatabaseInitializationMode mode);

    [LoggerMessage(EventId = 2001, Level = LogLevel.Information, Message = "Seeder {Seeder} completed")]
    private static partial void LogSeederCompleted(ILogger logger, string seeder);
}
