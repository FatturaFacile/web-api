// <copyright file="AdventureParksSeedingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class AdventureParksSeedingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task TheStandardWorkshopsAreSeededInFourLanguages_AndSeedingAgainChangesNothing()
    {
        using var client = factory.CreateHttpsClient();

        var (first, second, rows) = await factory.InGlobalScopeAsync(async context =>
        {
            var seeder = new AdventureParksWorkshopSeeder(context);
            await seeder.SeedAsync(CancellationToken.None);
            var before = await context.Set<EducationalWorkshop>().IgnoreQueryFilters().CountAsync(w => w.TenantId == null);
            await seeder.SeedAsync(CancellationToken.None);
            var all = await context.Set<EducationalWorkshop>().IgnoreQueryFilters().Where(w => w.TenantId == null).ToListAsync();
            return (before, all.Count, all);
        });

        Assert.Equal(4, first);
        Assert.Equal(4, second);
        Assert.All(rows, row =>
        {
            Assert.Equal(["de", "en", "fr", "it"], [.. row.NameTranslations.Keys.Order(StringComparer.Ordinal)]);
            Assert.Equal(["de", "en", "fr", "it"], [.. row.DescriptionTranslations.Keys.Order(StringComparer.Ordinal)]);
            Assert.True(row.IsActive);
        });
        Assert.Equal(12m, rows.Single(row => string.Equals(row.Code, "JUNIOR_ADVENTURE", StringComparison.Ordinal)).PricePerStudent);
        Assert.Equal(8m, rows.Single(row => string.Equals(row.Code, "BREAD_GRAIN", StringComparison.Ordinal)).PricePerStudent);
    }

    [Fact]
    public async Task TheSeederRestoresAChangedStandardWorkshop()
    {
        using var client = factory.CreateHttpsClient();

        var price = await factory.InGlobalScopeAsync(async context =>
        {
            var garden = await context.Set<EducationalWorkshop>().IgnoreQueryFilters().SingleAsync(w => w.TenantId == null && w.Code == "GARDEN");
            garden.PricePerStudent = 99m;
            await context.SaveChangesAsync();
            await new AdventureParksWorkshopSeeder(context).SeedAsync(CancellationToken.None);
            return (await context.Set<EducationalWorkshop>().IgnoreQueryFilters().SingleAsync(w => w.TenantId == null && w.Code == "GARDEN")).PricePerStudent;
        });

        Assert.Equal(6m, price);
    }

    [Fact]
    public async Task TheWaiverTextsAreSeededInFourLanguages_AndSeedingAgainChangesNothing()
    {
        using var client = factory.CreateHttpsClient();

        var (first, second, rows) = await factory.InGlobalScopeAsync(async context =>
        {
            var seeder = new AdventureParksWaiverSeeder(context);
            await seeder.SeedAsync(CancellationToken.None);
            var before = await context.Set<WaiverTemplate>().IgnoreQueryFilters().CountAsync(t => t.TenantId == null);
            await seeder.SeedAsync(CancellationToken.None);
            var all = await context.Set<WaiverTemplate>().IgnoreQueryFilters().Where(t => t.TenantId == null).ToListAsync();
            return (before, all.Count, all);
        });

        Assert.Equal(4, first);
        Assert.Equal(4, second);
        Assert.Equal(76, new AdventureParksWaiverSeeder(null!).Order);
        Assert.Equal(["de", "en", "fr", "it"], [.. rows.Select(r => r.Locale).Order(StringComparer.Ordinal)]);
        Assert.All(rows, row =>
        {
            Assert.Equal(AdventureParksDefaults.WaiverVersionId, row.VersionId);
            Assert.False(string.IsNullOrWhiteSpace(row.Title));
            Assert.NotEmpty(row.Paragraphs);
            Assert.NotEmpty(row.Rules);
        });
    }

    [Fact]
    public async Task TheSeederRestoresAChangedWaiverText()
    {
        using var client = factory.CreateHttpsClient();

        var (original, restored) = await factory.InGlobalScopeAsync(async context =>
        {
            var german = await context.Set<WaiverTemplate>().IgnoreQueryFilters().SingleAsync(t => t.TenantId == null && t.Locale == "de");
            var title = german.Title;
            german.Title = "Changed";
            await context.SaveChangesAsync();
            await new AdventureParksWaiverSeeder(context).SeedAsync(CancellationToken.None);
            var again = await context.Set<WaiverTemplate>().IgnoreQueryFilters().SingleAsync(t => t.TenantId == null && t.Locale == "de");
            return (title, again.Title);
        });

        Assert.Equal(original, restored);
    }
}
