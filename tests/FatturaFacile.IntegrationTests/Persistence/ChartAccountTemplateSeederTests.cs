// <copyright file="ChartAccountTemplateSeederTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Infrastructure;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class ChartAccountTemplateSeederTests
{
    [Fact]
    public async Task Initialize_SeedsTheSixStandardChartsAsGlobalRows()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            var templates = await ctx.Set<ChartAccountTemplate>().IgnoreQueryFilters().ToListAsync();

            Assert.Equal(ChartTemplateKeys.All.Order(StringComparer.Ordinal), templates.Select(t => t.Key).Order(StringComparer.Ordinal));
            Assert.All(templates, t => Assert.Null(t.TenantId));
            Assert.All(templates, t => Assert.True(t.IsActive));
            var swiss = templates.Single(t => string.Equals(t.Key, ChartTemplateKeys.SwissSme, StringComparison.Ordinal));
            Assert.Equal(("CH", "CHF"), (swiss.Country, swiss.Currency));
            Assert.NotNull(swiss.DefaultMappingsJson);
        });
    }

    [Fact]
    public async Task Initialize_IsIdempotentAndRefreshesAChangedTemplate()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(async ctx =>
        {
            var template = await ctx.Set<ChartAccountTemplate>().IgnoreQueryFilters().SingleAsync(t => t.Key == ChartTemplateKeys.FrenchPcg);
            template.Refresh("tampered", "XX", "XXX", "{}", "[]", null, isActive: false);
            await ctx.SaveChangesAsync();
        });

        await db.Services.InitializeDatabaseAsync();
        await db.Services.InitializeDatabaseAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            var templates = await ctx.Set<ChartAccountTemplate>().IgnoreQueryFilters().ToListAsync();
            var french = templates.Single(t => string.Equals(t.Key, ChartTemplateKeys.FrenchPcg, StringComparison.Ordinal));
            Assert.Equal(6, templates.Count);
            Assert.True(french.IsActive);
            Assert.Equal("FR", french.Country);
            Assert.NotEqual("[]", french.NodesJson);
        });
    }

    [Fact]
    public void SeedData_ReadsTheSixTemplatesWithTheirNodes()
    {
        var templates = SeedData.ReadChartTemplates();

        Assert.Equal(6, templates.Count);
        Assert.All(templates.Values, t => Assert.NotEqual(System.Text.Json.JsonValueKind.Undefined, t.Nodes.ValueKind));
    }
}
