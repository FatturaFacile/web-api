// <copyright file="ProductionMigrationConfigurationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// Verifies production database initialization settings and the presence of EF Core migrations.
/// </summary>
/// <param name="factory">The test API factory.</param>
public sealed class ProductionMigrationConfigurationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>
    /// Verifies that appsettings.Production.json configures PostgreSQL with <see cref="DatabaseInitializationMode.Migrate"/>
    /// and disables development data seeding.
    /// </summary>
    [Fact]
    public void AppsettingsProduction_ConfiguresMigrateAndDisablesDevelopmentSeeding()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Production.json", optional: false)
            .Build();

        var options = configuration.GetSection(PersistenceOptions.SectionName).Get<PersistenceOptions>();

        Assert.NotNull(options);
        Assert.Equal(DatabaseProvider.PostgreSql, options.Provider);
        Assert.Equal(DatabaseInitializationMode.Migrate, options.Initialization);
        Assert.False(options.SeedDevelopmentData);
    }

    /// <summary>
    /// Verifies that <see cref="ApplicationDbContext"/> discovers the generated InitialCreate migration.
    /// </summary>
    [Fact]
    public void ApplicationDbContext_IncludesInitialCreateMigration()
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var migrations = dbContext.Database.GetMigrations().ToList();

        Assert.NotEmpty(migrations);
        Assert.Contains(migrations, m => m.EndsWith("_InitialCreate", StringComparison.Ordinal));
    }
}
