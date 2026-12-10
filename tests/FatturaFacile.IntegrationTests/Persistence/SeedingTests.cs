// <copyright file="SeedingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class SeedingTests
{
    private static readonly Dictionary<string, string?> DevelopmentSettings = new(StringComparer.Ordinal)
    {
        ["Persistence:SeedDevelopmentData"] = "true",
        ["Persistence:DevelopmentAdmin:Email"] = "admin@seed.test",
        ["Persistence:DevelopmentAdmin:Password"] = TestData.Password,
    };

    [Fact]
    public async Task Initialize_SeedsRolesModulesAndTranslationsIdempotently()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var first = await CountsAsync(db);

        await db.Services.InitializeDatabaseAsync();
        var second = await CountsAsync(db);

        Assert.True(first.Roles > 0);
        Assert.Equal(SeedData.ReadModulePermissions().Modules.Count * 2, first.Modules);
        Assert.Equal(SeedData.ReadCoreTranslations().Sum(l => l.Value.Count), first.Translations);
        Assert.Equal(first, second);

        await db.InGlobalScopeAsync(async ctx =>
        {
            var locales = await ctx.Translations
                .IgnoreQueryFilters()
                .Where(t => t.TenantId == null && t.DeletedAt == null)
                .Select(t => t.Locale)
                .Distinct()
                .ToListAsync();
            Assert.Contains("it-CH", locales);
            Assert.Contains("de-CH", locales);
            Assert.Contains("fr-CH", locales);
            Assert.Contains("en", locales);
            Assert.Contains("it-IT", locales);
        });
    }

    [Fact]
    public async Task ModulePermissionSeeder_RestoresChangedRules()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(async ctx =>
        {
            var rule = await ctx.ModulePermissions.FirstAsync(p => p.Module == "multi_branch" && p.Access == ModuleAccessLevel.Write);
            rule.Replace(["nobody"], []);
            await ctx.SaveChangesAsync();
        });

        await db.Services.InitializeDatabaseAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            var rule = await ctx.ModulePermissions.FirstAsync(p => p.Module == "multi_branch" && p.Access == ModuleAccessLevel.Write);
            Assert.Contains(TenantRoles.Owner, rule.AllowedRoles);
        });
    }

    [Fact]
    public async Task DevelopmentSeeder_CreatesTheAdministratorOnce()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(DevelopmentSettings);
        await db.Services.InitializeDatabaseAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            var admin = await ctx.Users.SingleAsync(u => u.NormalizedEmail == "ADMIN@SEED.TEST");
            Assert.True(admin.IsPlatformAdmin);
            Assert.NotNull(admin.ActiveTenantId);
            Assert.Equal(1, await ctx.TenantMemberships.IgnoreQueryFilters().CountAsync(m => m.UserId == admin.Id && m.Role == TenantRoles.Owner));
            Assert.Equal(1, await ctx.Branches.IgnoreQueryFilters().CountAsync());
        });
    }

    [Theory]
    [InlineData("false", "admin@seed.test", "secret")]
    [InlineData("true", "", "secret")]
    [InlineData("true", "admin@seed.test", "")]
    public async Task DevelopmentSeeder_SkipsWhenDisabledOrIncomplete(string enabled, string email, string password)
    {
        await using var db = await SqliteTestDatabase.CreateAsync(new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["Persistence:SeedDevelopmentData"] = enabled,
            ["Persistence:DevelopmentAdmin:Email"] = email,
            ["Persistence:DevelopmentAdmin:Password"] = password,
        });

        await db.InGlobalScopeAsync(async ctx => Assert.False(await ctx.Users.IgnoreQueryFilters().AnyAsync()));
    }

    [Fact]
    public async Task Initialize_WithNoneMode_LeavesTheSchemaToTheCaller()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(new Dictionary<string, string?>(StringComparer.Ordinal) { ["Persistence:Initialization"] = "None" }, initialize: false);

        await Assert.ThrowsAnyAsync<Exception>(() => db.Services.InitializeDatabaseAsync());
    }

    [Fact]
    public async Task Initialize_WithMigrateMode_RunsTheMigrator()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(new Dictionary<string, string?>(StringComparer.Ordinal) { ["Persistence:Initialization"] = "Migrate" }, initialize: false);

        // No migration is shipped yet: EF Core reports the pending model changes instead of creating the schema.
        await Assert.ThrowsAnyAsync<Exception>(() => db.Services.InitializeDatabaseAsync());
    }

    [Fact]
    public void SeedHelpers_ParseKeysAndRoleNames()
    {
        Assert.Equal(("problems", "not_found"), TranslationSeeder.Split("problems.not_found"));
        Assert.Equal((TranslationEntry.DefaultGroup, "plain"), TranslationSeeder.Split("plain"));
        Assert.Equal("Accountant Readonly", SystemRoleSeeder.DisplayName("accountant_readonly"));
        Assert.DoesNotContain(TenantRoles.Wildcard, SystemRoleSeeder.RoleKeys(SeedData.ReadModulePermissions()));
        Assert.Throws<InvalidOperationException>(() => SeedData.Read<object>("missing.resource"));
        Assert.Throws<ArgumentNullException>(() => SystemRoleSeeder.RoleKeys(null!));
    }

    [Fact]
    public async Task Registration_SelectsThePostgreSqlProviderFromConfiguration()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["Persistence:Provider"] = "PostgreSql",
                ["Persistence:ConnectionString"] = "Host=localhost;Database=unused",
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure(configuration);
        services.AddHealthChecks().AddInfrastructureHealthChecks();
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", context.Database.ProviderName);
        Assert.Throws<ArgumentNullException>(() => InfrastructureLayerRegistration.AddInfrastructure(null!, configuration));
        Assert.Throws<ArgumentNullException>(() => services.AddInfrastructure(null!));
        Assert.Throws<ArgumentNullException>(() => InfrastructureLayerRegistration.AddInfrastructureHealthChecks(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => InfrastructureLayerRegistration.InitializeDatabaseAsync(null!));
    }

    [Fact]
    public async Task Registration_WithPostgreSqlAndMigrateMode_ResolvesInitializerAndAllSeedersInScope()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["Persistence:Provider"] = "PostgreSql",
                ["Persistence:ConnectionString"] = "Host=localhost;Port=1;Database=unused;Timeout=1",
                ["Persistence:Initialization"] = "Migrate",
            })
            .Build();
        var recordingLogger = new RecordingLogger<DatabaseInitializer>();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ILogger<DatabaseInitializer>>(recordingLogger);
        services.AddInfrastructure(configuration);
        await using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });

        await using var scope = provider.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var initializer = scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();
        var seeders = scope.ServiceProvider.GetServices<IDataSeeder>().ToList();

        Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", context.Database.ProviderName);
        Assert.IsType<DatabaseInitializer>(initializer);
        Assert.Contains(seeders, s => s is SystemRoleSeeder);
        Assert.Contains(seeders, s => s is ModulePermissionSeeder);
        Assert.Contains(seeders, s => s is TranslationSeeder);
        Assert.Contains(seeders, s => s is DevelopmentDataSeeder);

        _ = await Assert.ThrowsAnyAsync<Exception>(() => provider.InitializeDatabaseAsync());
        Assert.Contains(recordingLogger.Entries, entry => entry.Level == LogLevel.Information && entry.Message.Contains("Npgsql.EntityFrameworkCore.PostgreSQL", StringComparison.Ordinal));
        Assert.Contains(recordingLogger.Entries, entry => entry.Level == LogLevel.Error && entry.Message.Contains("Database initialization failed", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Initialize_LogsStructuredStepsAndRejectsUnsupportedMode()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        var recordingLogger = new RecordingLogger<DatabaseInitializer>();

        await using var scope = db.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var seeders = scope.ServiceProvider.GetServices<IDataSeeder>();
        var tenantProvider = scope.ServiceProvider.GetRequiredService<FatturaFacile.Application.Abstractions.ITenantProvider>();
        var initializer = new DatabaseInitializer(
            context,
            seeders,
            tenantProvider,
            Microsoft.Extensions.Options.Options.Create(new PersistenceOptions { Initialization = DatabaseInitializationMode.EnsureCreated }),
            recordingLogger);

        await initializer.InitializeAsync();

        Assert.Contains(recordingLogger.Entries, entry => entry.Level == LogLevel.Information && entry.Message.Contains("Starting database initialization", StringComparison.Ordinal));
        Assert.Contains(recordingLogger.Entries, entry => entry.Level == LogLevel.Information && entry.Message.Contains("Seeder TranslationSeeder completed", StringComparison.Ordinal));
        Assert.Contains(recordingLogger.Entries, entry => entry.Level == LogLevel.Information && entry.Message.Contains("Database initialization completed", StringComparison.Ordinal));

        var invalidInitializer = new DatabaseInitializer(
            context,
            seeders,
            tenantProvider,
            Microsoft.Extensions.Options.Options.Create(new PersistenceOptions { Initialization = (DatabaseInitializationMode)999 }),
            recordingLogger);

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => invalidInitializer.InitializeAsync());
        Assert.Contains(recordingLogger.Entries, entry => entry.Level == LogLevel.Error && entry.Message.Contains("Database initialization failed", StringComparison.Ordinal));
    }

    private static async Task<(int Roles, int Modules, int Translations)> CountsAsync(SqliteTestDatabase db)
    {
        var counts = (0, 0, 0);
        await db.InGlobalScopeAsync(async ctx => counts = (
            await ctx.TenantRoles.IgnoreQueryFilters().CountAsync(),
            await ctx.ModulePermissions.CountAsync(),
            await ctx.Translations.IgnoreQueryFilters().CountAsync()));
        return counts;
    }
}
