// <copyright file="PrintSystemTemplateUpgradeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// Seeding the system print templates again brings a changed or outdated template back to its definition.
/// </summary>
public sealed class PrintSystemTemplateUpgradeTests
{
    [Fact]
    public async Task OutdatedTemplates_GetANewVersionAndTheirZonesBack()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var zoned = PrintSystemTemplateCatalog.All.First(d => d.Zones.Count > 0);
        var others = PrintSystemTemplateCatalog.All.Where(d => !string.Equals(d.Key, zoned.Key, StringComparison.Ordinal)).Take(3).ToArray();

        await db.InGlobalScopeAsync(async context =>
        {
            var templates = await context.Set<PrintDocumentTemplate>().IgnoreQueryFilters().Where(t => t.SystemKey != null).ToDictionaryAsync(t => t.SystemKey!);
            var id = templates[zoned.Key].Id;
            templates[zoned.Key].LayoutSchemaJson = "{}";
            context.Set<ProtectedRegulatoryZone>().Add(new ProtectedRegulatoryZone { TemplateId = id, ZoneType = "stray" });
            templates[others[0].Key].DocumentType = "stray";
            templates[others[1].Key].PageSize = "stray";
            templates[others[2].Key].CustomWidthMm = 1;
            _ = await context.SaveChangesAsync();

            await new PrintSystemTemplateSeeder(context).SeedAsync(CancellationToken.None);

            var zones = await context.Set<ProtectedRegulatoryZone>().IgnoreQueryFilters().Where(z => z.TemplateId == id && z.DeletedAt == null).ToListAsync();
            Assert.Equal(zoned.Zones.Select(z => z.Type).Order(StringComparer.Ordinal), zones.Select(z => z.ZoneType).Order(StringComparer.Ordinal));
            Assert.Equal(2, templates[zoned.Key].VersionNumber);
            Assert.Equal(zoned.LayoutSchemaJson, templates[zoned.Key].LayoutSchemaJson);
            Assert.Equal(others[0].DocumentType, templates[others[0].Key].DocumentType);
            Assert.Equal(others[1].PageSize, templates[others[1].Key].PageSize);
            Assert.Equal(others[2].CustomWidthMm, templates[others[2].Key].CustomWidthMm);
            Assert.All(others, d => Assert.Equal(2, templates[d.Key].VersionNumber));
        });
    }

    [Fact]
    public async Task Migrate_WithAQuietLogger_AppliesTheMigrationsOnce()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var initializer = new DatabaseInitializer(
            context,
            [],
            scope.ServiceProvider.GetRequiredService<ITenantProvider>(),
            Options.Create(new PersistenceOptions { Initialization = DatabaseInitializationMode.Migrate }),
            NullLogger<DatabaseInitializer>.Instance);

        await initializer.InitializeAsync();
        await initializer.InitializeAsync();

        Assert.Empty(await context.Database.GetPendingMigrationsAsync());
    }
}
