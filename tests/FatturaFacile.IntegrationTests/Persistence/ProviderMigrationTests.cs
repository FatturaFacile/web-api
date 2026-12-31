// <copyright file="ProviderMigrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Infrastructure;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// SQLite and PostgreSQL have their own migrations. A model change without a migration in both makes one of these fail.
/// </summary>
public sealed class ProviderMigrationTests
{
    /// <summary>The SQLite migrations build the schema and match the model.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task SqliteMigrations_ApplyAndMatchTheModel()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);

        await db.InGlobalScopeAsync(async context =>
        {
            await context.Database.MigrateAsync();

            Assert.False(context.Database.HasPendingModelChanges());
            Assert.Empty(await context.Database.GetPendingMigrationsAsync());
            Assert.False(await context.ToolDocuments.AnyAsync());

            await context.GetService<IMigrator>().MigrateAsync(Migration.InitialDatabase);
            Assert.Empty(await context.Database.GetAppliedMigrationsAsync());
        });
    }

    /// <summary>The PostgreSQL migrations match the model and use native column types; no server is needed.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task PostgreSqlMigrations_MatchTheModelAndUseNativeTypes()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=localhost;Database=unused", npgsql => npgsql.MigrationsAssembly(InfrastructureLayerRegistration.PostgreSqlMigrationsAssembly))
            .UseApplicationServiceProvider(scope.ServiceProvider)
            .Options;
        await using var context = new ApplicationDbContext(
            options,
            scope.ServiceProvider.GetRequiredService<ITenantProvider>(),
            scope.ServiceProvider.GetRequiredService<ICompanyBranchProvider>());

        var migrator = context.GetService<IMigrator>();
        var script = migrator.GenerateScript();
        var rollback = migrator.GenerateScript(context.Database.GetMigrations().Last(), Migration.InitialDatabase);

        Assert.False(context.Database.HasPendingModelChanges());
        Assert.Contains("CREATE TABLE tool_documents", script, StringComparison.Ordinal);
        Assert.Contains("uuid NOT NULL", script, StringComparison.Ordinal);
        Assert.Contains("timestamp with time zone", script, StringComparison.Ordinal);
        Assert.Contains("boolean NOT NULL", script, StringComparison.Ordinal);
        Assert.Contains("DROP TABLE tool_documents", rollback, StringComparison.Ordinal);
    }
}
