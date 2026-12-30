// <copyright file="CustomsMasterDataSeederTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class CustomsMasterDataSeederTests
{
    [Fact]
    public async Task Seed_AddsTheGenericCodeTablesOnce()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            await SeedAsync(ctx);
            await SeedAsync(ctx);
        });

        await db.InGlobalScopeAsync(async ctx =>
        {
            var rows = await ctx.Set<CustomsMasterRecord>().IgnoreQueryFilters().AsNoTracking().ToListAsync();
            Assert.Equal(260, rows.Count(r => string.Equals(r.DataType, CustomsMasterDataTypes.Countries, StringComparison.Ordinal)));
            Assert.Equal(406, rows.Count(r => string.Equals(r.DataType, CustomsMasterDataTypes.PackagingTypes, StringComparison.Ordinal)));
            Assert.Equal(95, rows.Count(r => string.Equals(r.DataType, CustomsMasterDataTypes.DocumentTypes, StringComparison.Ordinal)));
            Assert.Equal(761, rows.Count);
            Assert.All(rows, r => Assert.Null(r.TenantId));
            Assert.All(rows, r => Assert.Equal(CustomsMasterDataSeeder.Source, r.Source));
            var andorra = rows.Single(r => string.Equals(r.DataType, CustomsMasterDataTypes.Countries, StringComparison.Ordinal) && string.Equals(r.Code, "AD", StringComparison.Ordinal));
            Assert.Equal("Andorre", andorra.NameFr);
            Assert.Equal(new DateOnly(2999, 12, 31), andorra.ValidTo);
        });
    }

    [Fact]
    public async Task Seed_KeepsEditedRows()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(SeedAsync);
        await db.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<CustomsMasterRecord>().IgnoreQueryFilters().SingleAsync(r => r.DataType == CustomsMasterDataTypes.Countries && r.Code == "AD");
            row.IsActive = false;
            _ = await ctx.SaveChangesAsync();
        });

        await db.InGlobalScopeAsync(SeedAsync);

        await db.InGlobalScopeAsync(async ctx =>
            Assert.False((await ctx.Set<CustomsMasterRecord>().IgnoreQueryFilters().SingleAsync(r => r.DataType == CustomsMasterDataTypes.Countries && r.Code == "AD")).IsActive));
    }

    [Fact]
    public void Order_IsFixed() => Assert.Equal(91, new CustomsMasterDataSeeder(null!).Order);

    private static Task SeedAsync(ApplicationDbContext context) => new CustomsMasterDataSeeder(context).SeedAsync(CancellationToken.None);
}
