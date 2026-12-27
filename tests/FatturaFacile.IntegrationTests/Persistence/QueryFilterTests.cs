// <copyright file="QueryFilterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class QueryFilterTests
{
    [Fact]
    public async Task TenantFilter_ShowsOnlyRowsOfTheActiveTenant()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedTwoTenantsAsync(db);

        var codesA = await db.InTenantAsync(tenantA, (ctx, _) => ctx.Companies.Select(c => c.Code).ToListAsync());
        var codesNone = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.Companies.Select(c => c.Code).ToListAsync());
        var all = await db.InTenantAsync(tenantB, (ctx, _) => ctx.Companies.IgnoreQueryFilters().CountAsync());

        Assert.Equal(["A1"], codesA);
        Assert.Empty(codesNone);
        Assert.Equal(2, all);
    }

    [Fact]
    public async Task GlobalRecordFilter_AddsTenantOverridesToGlobalRows()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedTwoTenantsAsync(db);
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.Translations.Add(new TranslationEntry(LocaleCode.English, "app", "title", "Global"));
            var overrideA = new TranslationEntry(LocaleCode.English, "app", "title", "Tenant A");
            overrideA.AssignTenant(tenantA);
            ctx.Translations.Add(overrideA);
            await ctx.SaveChangesAsync();
        });

        var visibleA = await db.InTenantAsync.IgnoreQueryFilters()(tenantA, (ctx, _) => ctx.Translations.CountAsync(t => t.Group == "app"));
        var visibleB = await db.InTenantAsync.IgnoreQueryFilters()(tenantB, (ctx, _) => ctx.Translations.CountAsync(t => t.Group == "app"));
        var visibleNone = await db.InTenantAsync.IgnoreQueryFilters()(tenantId: null, (ctx, _) => ctx.Translations.CountAsync(t => t.Group == "app"));

        Assert.Equal(2, visibleA);
        Assert.Equal(1, visibleB);
        Assert.Equal(1, visibleNone);
    }

    [Fact]
    public async Task CompanyFilter_RestrictsToActiveOrAllowedCompaniesAndKeepsSharedRows()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.Empty;
        var companyA = Guid.Empty;
        var companyB = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenant = (await TestData.AddTenantAsync(ctx)).Id;
            companyA = (await TestData.AddCompanyAsync(ctx, tenant, "CA")).Id;
            companyB = (await TestData.AddCompanyAsync(ctx, tenant, "CB")).Id;
            await TestData.AddBranchAsync(ctx, tenant, companyA, "BA");
            await TestData.AddBranchAsync(ctx, tenant, companyB, "BB");
            await TestData.AddBranchAsync(ctx, tenant, null, "SH");
        });

        var unscoped = await db.InTenantAsync.IgnoreQueryFilters()(tenant, (ctx, _) => ctx.Branches.CountAsync());
        var active = await db.InTenantAsync(tenant, (ctx, sp) =>
        {
            sp.GetRequiredService<ICompanyBranchProvider>().SetCompanyScope(companyA, null);
            return ctx.Branches.OrderBy(b => b.BranchCode).Select(b => b.BranchCode).ToListAsync();
        });
        var allowed = await db.InTenantAsync(tenant, (ctx, sp) =>
        {
            sp.GetRequiredService<ICompanyBranchProvider>().SetCompanyScope(null, [companyB]);
            return ctx.Branches.OrderBy(b => b.BranchCode).Select(b => b.BranchCode).ToListAsync();
        });
        var ignored = await db.InTenantAsync(tenant, (ctx, sp) =>
        {
            sp.GetRequiredService<ICompanyBranchProvider>().SetCompanyScope(companyA, null);
            return ctx.Branches.IgnoreQueryFilters([QueryFilterNames.Company]).CountAsync();
        });

        Assert.Equal(3, unscoped);
        Assert.Equal(["BA", "SH"], active);
        Assert.Equal(["BB", "SH"], allowed);
        Assert.Equal(3, ignored);
    }

    [Fact]
    public async Task SoftDeleteFilter_HidesDeletedRowsUnlessIgnored()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenantId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, "Gone");
            tenantId = tenant.Id;
            ctx.Tenants.Remove(tenant);
            await ctx.SaveChangesAsync();
        });

        var visible = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.Tenants.AnyAsync(t => t.Id == tenantId));
        var stored = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.Tenants.IgnoreQueryFilters().SingleAsync(t => t.Id == tenantId));

        Assert.False(visible);
        Assert.NotNull(stored.DeletedAt);
    }

    [Fact]
    public void IsFiltered_DetectsFilteredEntityTypes()
    {
        Assert.True(QueryFilterBuilder.IsFiltered(typeof(Company)));
        Assert.True(QueryFilterBuilder.IsFiltered(typeof(Tenant)));
        Assert.False(QueryFilterBuilder.IsFiltered(typeof(IdempotencyRecord)));
    }

    private static async Task<(Guid TenantA, Guid TenantB)> SeedTwoTenantsAsync(SqliteTestDatabase db)
    {
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "B")).Id;
            await TestData.AddCompanyAsync(ctx, tenantA, "A1");
            await TestData.AddCompanyAsync(ctx, tenantB, "B1");
        });
        return (tenantA, tenantB);
    }
}
