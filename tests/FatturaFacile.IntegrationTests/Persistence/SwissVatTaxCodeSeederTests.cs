// <copyright file="SwissVatTaxCodeSeederTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissVat;
using FatturaFacile.Infrastructure;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>The shared Swiss VAT tax codes added at initialization.</summary>
public sealed class SwissVatTaxCodeSeederTests
{
    /// <summary>The twelve codes of both epochs are global rows with the official figures.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Initialize_SeedsTheTwelveCodesAsGlobalRows()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            var codes = await ctx.Set<SwissVatTaxCode>().IgnoreQueryFilters().ToListAsync();
            var standard = codes.Single(c => string.Equals(c.Code, "CH_STD_81", StringComparison.Ordinal));
            var historical = codes.Single(c => string.Equals(c.Code, "CH_BEZUG_77", StringComparison.Ordinal));

            Assert.Equal(12, codes.Count);
            Assert.All(codes, c => Assert.Null(c.TenantId));
            Assert.All(codes, c => Assert.True(c.IsActive));
            Assert.Equal((8.10m, "303", new DateOnly(2024, 1, 1), null), (standard.RatePercent, standard.AfcBox, standard.EffectiveFrom, standard.EffectiveTo));
            Assert.Equal((7.70m, "382", true, new DateOnly(2023, 12, 31)), (historical.RatePercent, historical.AfcBox, historical.IsBezugsteuer, historical.EffectiveTo));
        });
    }

    /// <summary>Running again adds nothing and keeps an edited or deleted row as it is.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Initialize_IsIdempotentAndKeepsEditedAndDeletedRows()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(async ctx =>
        {
            var codes = await ctx.Set<SwissVatTaxCode>().IgnoreQueryFilters().ToListAsync();
            var edited = codes.Single(c => string.Equals(c.Code, "CH_STD_81", StringComparison.Ordinal));
            edited.Revise(edited.ToValues() with { Name = "Edited" });
            _ = ctx.Remove(codes.Single(c => string.Equals(c.Code, "CH_RED_26", StringComparison.Ordinal)));
            _ = await ctx.SaveChangesAsync();
        });

        await db.Services.InitializeDatabaseAsync();
        await db.Services.InitializeDatabaseAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            var codes = await ctx.Set<SwissVatTaxCode>().IgnoreQueryFilters().ToListAsync();

            Assert.Equal(12, codes.Count);
            Assert.Equal("Edited", codes.Single(c => string.Equals(c.Code, "CH_STD_81", StringComparison.Ordinal)).Name);
            Assert.NotNull(codes.Single(c => string.Equals(c.Code, "CH_RED_26", StringComparison.Ordinal)).DeletedAt);
        });
        Assert.Equal(89, new SwissVatTaxCodeSeeder(null!).Order);
    }
}
