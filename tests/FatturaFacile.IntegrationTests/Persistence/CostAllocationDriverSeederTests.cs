// <copyright file="CostAllocationDriverSeederTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Infrastructure;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>The shared allocation drivers added at initialization.</summary>
public sealed class CostAllocationDriverSeederTests
{
    /// <summary>The nine default drivers are global rows with known sources and types.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Initialize_SeedsTheNineDriversAsGlobalRows()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            var drivers = await ctx.Set<CostAllocationDriver>().IgnoreQueryFilters().ToListAsync();
            var headcount = drivers.Single(d => string.Equals(d.Code, "headcount", StringComparison.Ordinal));

            Assert.Equal(9, drivers.Count);
            Assert.All(drivers, d => Assert.Null(d.TenantId));
            Assert.All(drivers, d => Assert.Contains(d.SourceModule, DriverSources.All));
            Assert.All(drivers, d => Assert.Contains(d.DriverType, DriverTypes.All));
            Assert.Equal(("Headcount", "n", "PAYROLL_MOD075", "STATISTICAL"), (headcount.Name, headcount.UnitOfMeasure, headcount.SourceModule, headcount.DriverType));
        });
    }

    /// <summary>Running again adds nothing and keeps an edited row as it is.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Initialize_IsIdempotentAndKeepsAnEditedRow()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(async ctx =>
        {
            var driver = await ctx.Set<CostAllocationDriver>().IgnoreQueryFilters().SingleAsync(d => d.Code == "sqm");
            driver.Name = "Edited";
            _ = await ctx.SaveChangesAsync();
        });

        await db.Services.InitializeDatabaseAsync();
        await db.Services.InitializeDatabaseAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            var drivers = await ctx.Set<CostAllocationDriver>().IgnoreQueryFilters().ToListAsync();

            Assert.Equal(9, drivers.Count);
            Assert.Equal("Edited", drivers.Single(d => string.Equals(d.Code, "sqm", StringComparison.Ordinal)).Name);
        });
        Assert.Equal(90, new CostAllocationDriverSeeder(null!).Order);
    }
}
