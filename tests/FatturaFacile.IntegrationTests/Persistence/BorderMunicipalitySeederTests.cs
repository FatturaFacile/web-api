// <copyright file="BorderMunicipalitySeederTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>The border municipalities of the Italy-Switzerland agreement.</summary>
public sealed class BorderMunicipalitySeederTests
{
    /// <summary>The municipalities are seeded once, and a changed one is left as it is.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Municipalities_AreSeededOnce_AndNotOverwritten()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(async context =>
        {
            await SeedAsync(context);
            var como = await context.Set<BorderMunicipality>().SingleAsync(m => string.Equals(m.IstatCode, "013075", StringComparison.Ordinal));
            como.MunicipalityName = "Changed";
            _ = await context.SaveChangesAsync();
            await SeedAsync(context);
        });

        await db.InGlobalScopeAsync(async context =>
        {
            var all = await context.Set<BorderMunicipality>().ToListAsync();
            Assert.Equal(51, all.Count);
            Assert.Equal("Changed", all.Single(m => string.Equals(m.IstatCode, "013075", StringComparison.Ordinal)).MunicipalityName);
            var baceno = all.Single(m => string.Equals(m.IstatCode, "103006", StringComparison.Ordinal));
            Assert.Equal(("Baceno", "VB", "VS", true, "2024"), (baceno.MunicipalityName, baceno.ProvinceCode, baceno.CantonCode, baceno.IsWithin20Km, baceno.AgreementListVersion));
        });
    }

    private static Task SeedAsync(ApplicationDbContext context) => new BorderMunicipalitySeeder(context).SeedAsync(CancellationToken.None);
}
