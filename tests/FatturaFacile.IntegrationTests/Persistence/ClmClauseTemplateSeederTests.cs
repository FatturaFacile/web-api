// <copyright file="ClmClauseTemplateSeederTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class ClmClauseTemplateSeederTests
{
    [Fact]
    public async Task Seed_AddsTheGlobalTemplatesOnce()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            await SeedAsync(ctx);
            await SeedAsync(ctx);
        });

        await db.InGlobalScopeAsync(async ctx =>
        {
            var rows = await ctx.Set<ClmClauseTemplate>().IgnoreQueryFilters().AsNoTracking().OrderBy(t => t.SortOrder).ToListAsync();
            Assert.Equal(
                ["CLM-PAY-30", "CLM-AUTO-RENEW", "CLM-LIAB-CAP", "CLM-JURISDICTION", "CLM-SLA-999", "CLM-IDX-CH-LIK", "CLM-IDX-IT-ISTAT"],
                rows.Select(t => t.Code));
            Assert.All(rows, t => Assert.Null(t.TenantId));
            Assert.All(rows, t => Assert.Equal(4, ClmJson.ParseMap(t.TitleTranslations)!.Count));
            Assert.All(rows, t => Assert.Equal(4, ClmJson.ParseMap(t.BodyTranslations)!.Count));
            Assert.Equal(3, rows.Count(t => t.IsOnerousArt1341));
        });
    }

    [Fact]
    public async Task Seed_KeepsDeletedTemplatesDeleted()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(SeedAsync);
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.Remove(await ctx.Set<ClmClauseTemplate>().IgnoreQueryFilters().SingleAsync(t => t.Code == "CLM-SLA-999"));
            _ = await ctx.SaveChangesAsync();
        });

        await db.InGlobalScopeAsync(SeedAsync);

        // The deleted template stays as the only row of its code, still deleted
        await db.InGlobalScopeAsync(async ctx =>
        {
            var template = await ctx.Set<ClmClauseTemplate>().IgnoreQueryFilters().SingleAsync(t => t.Code == "CLM-SLA-999");
            Assert.NotNull(template.DeletedAt);
        });
    }

    [Fact]
    public void Order_IsFixed() => Assert.Equal(92, new ClmClauseTemplateSeeder(null!).Order);

    private static Task SeedAsync(ApplicationDbContext context) => new ClmClauseTemplateSeeder(context).SeedAsync(CancellationToken.None);
}
