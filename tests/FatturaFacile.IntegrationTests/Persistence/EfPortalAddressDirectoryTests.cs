// <copyright file="EfPortalAddressDirectoryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Infrastructure.Crm;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class EfPortalAddressDirectoryTests
{
    [Fact]
    public async Task IsSlugTakenAsync_OnlyConsidersOtherTenants()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedAsync(db);

        var fromOther = await db.InTenantAsync(tenantB, (ctx, sp) => Directory(ctx, sp).IsSlugTakenAsync("acme", CancellationToken.None));
        var fromOwner = await db.InTenantAsync(tenantA, (ctx, sp) => Directory(ctx, sp).IsSlugTakenAsync("acme", CancellationToken.None));
        var unknown = await db.InTenantAsync(tenantB, (ctx, sp) => Directory(ctx, sp).IsSlugTakenAsync("free", CancellationToken.None));

        Assert.True(fromOther);
        Assert.False(fromOwner);
        Assert.False(unknown);
    }

    [Fact]
    public async Task IsDomainTakenAsync_OnlyConsidersOtherTenants()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedAsync(db);

        var fromOther = await db.InTenantAsync(tenantB, (ctx, sp) => Directory(ctx, sp).IsDomainTakenAsync("acme.example.com", CancellationToken.None));
        var fromOwner = await db.InTenantAsync(tenantA, (ctx, sp) => Directory(ctx, sp).IsDomainTakenAsync("acme.example.com", CancellationToken.None));
        var unknown = await db.InTenantAsync(tenantB, (ctx, sp) => Directory(ctx, sp).IsDomainTakenAsync("free.example.com", CancellationToken.None));

        Assert.True(fromOther);
        Assert.False(fromOwner);
        Assert.False(unknown);
    }

    [Fact]
    public async Task Lookups_RejectNullArguments()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InTenantAsync(tenantId: null, async (ctx, sp) =>
        {
            var directory = Directory(ctx, sp);
            _ = await Assert.ThrowsAsync<ArgumentNullException>(() => directory.IsSlugTakenAsync(null!, CancellationToken.None));
            _ = await Assert.ThrowsAsync<ArgumentNullException>(() => directory.IsDomainTakenAsync(null!, CancellationToken.None));
            return 0;
        });
    }

    private static EfPortalAddressDirectory Directory(Infrastructure.Persistence.ApplicationDbContext context, IServiceProvider services) =>
        new(context, services.GetRequiredService<ITenantProvider>());

    private static async Task<(Guid TenantA, Guid TenantB)> SeedAsync(SqliteTestDatabase db)
    {
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "Tenant A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "Tenant B")).Id;
            var setting = new PortalSetting();
            setting.AssignTenant(tenantA);
            setting.SetAddress("acme", "acme.example.com");
            ctx.PortalSettings.Add(setting);
            await ctx.SaveChangesAsync();
        });
        return (tenantA, tenantB);
    }
}
