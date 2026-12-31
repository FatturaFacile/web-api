// <copyright file="CustomsOriginReferenceSeederTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class CustomsOriginReferenceSeederTests
{
    [Fact]
    public async Task Seed_AddsTheAgreementsAndTariffCodesOnce()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            await SeedAsync(ctx);
            await SeedAsync(ctx);
        });

        await db.InGlobalScopeAsync(async ctx =>
        {
            var agreements = await ctx.FreeTradeAgreements.AsNoTracking().ToListAsync();
            var codes = await ctx.CustomsTaricCodes.AsNoTracking().ToListAsync();
            Assert.Equal(
                ["CH-EU-1972", "CH-UK-FTA", "EFTA-CONVENTION", "EU-UK-TCA", "PEM-REVISED-2025"],
                agreements.Select(a => a.Code).Order(StringComparer.Ordinal));
            var rex = agreements.Single(a => string.Equals(a.Code, "EU-UK-TCA", StringComparison.Ordinal));
            Assert.True(rex.SupportsRex);
            Assert.Null(rex.ValueThresholdChf);
            Assert.Equal(6000m, rex.ValueThresholdEur);
            Assert.All(agreements, a => Assert.Equal(4, a.DeclarationTemplates.Count));
            Assert.Equal(16, codes.Count);
            Assert.All(codes, c => Assert.Equal(CustomsOriginReferenceSeeder.Source, c.Source));
            var screws = codes.Single(c => string.Equals(c.Code, "7318159590", StringComparison.Ordinal));
            Assert.Equal(TaricCodeLevels.Taric10, screws.Level);
            Assert.Equal(3.7m, screws.DutyRatePercent);
            Assert.Equal("anti_dumping_watch", Assert.Single(screws.Measures).Type);
        });
    }

    [Fact]
    public async Task Seed_KeepsEditedAndDeletedRows()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(SeedAsync);
        await db.InGlobalScopeAsync(async ctx =>
        {
            var edited = await ctx.FreeTradeAgreements.SingleAsync(a => a.Code == "CH-UK-FTA");
            edited.SetNotes("Edited");
            ctx.CustomsTaricCodes.Remove(await ctx.CustomsTaricCodes.SingleAsync(c => c.Code == "90213100"));
            _ = await ctx.SaveChangesAsync();
        });

        await db.InGlobalScopeAsync(SeedAsync);

        await db.InGlobalScopeAsync(async ctx =>
        {
            Assert.Equal("Edited", (await ctx.FreeTradeAgreements.SingleAsync(a => a.Code == "CH-UK-FTA")).Notes);
            Assert.False(await ctx.CustomsTaricCodes.AnyAsync(c => c.Code == "90213100"));
        });
    }

    [Fact]
    public void Order_IsFixed() => Assert.Equal(90, new CustomsOriginReferenceSeeder(null!, TimeProvider.System).Order);

    private static Task SeedAsync(ApplicationDbContext context) =>
        new CustomsOriginReferenceSeeder(context, TimeProvider.System).SeedAsync(CancellationToken.None);
}
