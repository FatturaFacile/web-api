// <copyright file="InterceptorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Infrastructure.Persistence.Interceptors;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class InterceptorTests
{
    [Fact]
    public async Task UuidV7_AssignsMissingKeysAndRejectsKeyChanges()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        Tenant? tenant = null;
        await db.InGlobalScopeAsync(async ctx => tenant = await TestData.AddTenantAsync(ctx));

        Assert.NotEqual(Guid.Empty, tenant!.Id);
        Assert.Equal(7, tenant.Id.Version);

        await db.InGlobalScopeAsync(async ctx =>
        {
            var stored = await ctx.Tenants.SingleAsync(t => t.Id == tenant.Id);

            // EF Core itself refuses to modify a tracked key; the interceptor is the second line of defense.
            await Assert.ThrowsAnyAsync<InvalidOperationException>(async () =>
            {
                ctx.Entry(stored).Property(nameof(Tenant.Id)).CurrentValue = Guid.CreateVersion7();
                await ctx.SaveChangesAsync();
            });
        });
    }

    [Fact]
    public void Apply_WithoutContext_DoesNothing()
    {
        UuidV7Interceptor.Apply(context: null);
        var tenantStamping = new TenantStampingInterceptor(new Infrastructure.Tenancy.TenantProvider(), new Infrastructure.Tenancy.CompanyBranchProvider(), new TestCurrentUser());
        tenantStamping.Apply(context: null);
        var auditable = new AuditableEntityInterceptor(new TestCurrentUser(), new Infrastructure.Tenancy.SystemDateTimeProvider(TimeProvider.System));
        auditable.Apply(context: null);
        Assert.NotNull(tenantStamping);
    }

    [Fact]
    public async Task TenantStamping_AssignsActiveTenantAndCompanyOnInsert()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.Empty;
        var company = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenant = (await TestData.AddTenantAsync(ctx)).Id;
            company = (await TestData.AddCompanyAsync(ctx, tenant, "C1")).Id;
        });

        var branch = await db.InTenantAsync(tenant, async (ctx, sp) =>
        {
            sp.GetRequiredService<Application.Abstractions.ICompanyBranchProvider>().SetCompanyScope(company, null);
            var created = new Branch("B1", "Branch", Domain.Enums.BranchType.RetailStore);
            ctx.Branches.Add(created);
            await ctx.SaveChangesAsync();
            return created;
        });

        Assert.Equal(tenant, branch.TenantId);
        Assert.Equal(company, branch.CompanyId);
    }

    [Fact]
    public async Task TenantStamping_WithoutTenant_RefusesTenantRows()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => db.InTenantAsync(tenantId: null, async (ctx, _) =>
        {
            ctx.Companies.Add(new Company("X", "X SA"));
            return await ctx.SaveChangesAsync();
        }));

        Assert.Equal("tenant_context_required", error.Code);
    }

    [Fact]
    public async Task TenantStamping_PlatformAdminWithoutTenant_CreatesGlobalRecords()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        db.CurrentUser.IsPlatformAdmin = true;

        var saved = await db.InTenantAsync(tenantId: null, async (ctx, _) =>
        {
            ctx.Translations.Add(new TranslationEntry(LocaleCode.English, "app", "global", "Global"));
            return await ctx.SaveChangesAsync();
        });

        Assert.Equal(1, saved);
    }

    [Fact]
    public async Task TenantStamping_RecordOfAnotherTenant_IsRejectedUnlessPlatformAdmin()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "B")).Id;
        });

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => db.InTenantAsync(tenantA, async (ctx, _) =>
        {
            var foreign = new Company("F", "F SA");
            foreign.AssignTenant(tenantB);
            ctx.Companies.Add(foreign);
            return await ctx.SaveChangesAsync();
        }));
        Assert.Equal("cross_tenant_write", error.Code);

        db.CurrentUser.IsPlatformAdmin = true;
        var saved = await db.InTenantAsync(tenantA, async (ctx, _) =>
        {
            var foreign = new Company("F", "F SA");
            foreign.AssignTenant(tenantB);
            ctx.Companies.Add(foreign);
            return await ctx.SaveChangesAsync();
        });
        Assert.Equal(1, saved);
    }

    [Fact]
    public async Task TenantStamping_GlobalRecordsAreReadOnlyInsideATenant()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx => tenant = (await TestData.AddTenantAsync(ctx)).Id);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => db.InTenantAsync(tenant, async (ctx, _) =>
        {
            var global = await ctx.Translations.IgnoreQueryFilters().FirstAsync(t => t.TenantId == null);
            global.ChangeValue("changed");
            return await ctx.SaveChangesAsync();
        }));

        Assert.Equal("global_record_read_only", error.Code);
    }

    [Fact]
    public async Task TenantStamping_ChangingTheTenantOfARow_IsForbiddenUnlessPrivileged()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        var company = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "B")).Id;
            company = (await TestData.AddCompanyAsync(ctx, tenantA, "C")).Id;
        });

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => db.InTenantAsync(tenantA, async (ctx, _) =>
        {
            var row = await ctx.Companies.IgnoreQueryFilters().SingleAsync(c => c.Id == company);
            row.AssignTenant(tenantB);
            return await ctx.SaveChangesAsync();
        }));
        Assert.Equal("tenant_change_forbidden", error.Code);

        await db.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Companies.IgnoreQueryFilters().SingleAsync(c => c.Id == company);
            row.AssignTenant(tenantB);
            Assert.Equal(1, await ctx.SaveChangesAsync());
        });
    }

    [Fact]
    public async Task TenantStamping_DeletingARowOfTheActiveTenant_IsAllowed()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.Empty;
        var company = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenant = (await TestData.AddTenantAsync(ctx)).Id;
            company = (await TestData.AddCompanyAsync(ctx, tenant, "DEL")).Id;
        });

        var remaining = await db.InTenantAsync(tenant, async (ctx, _) =>
        {
            ctx.Companies.Remove(await ctx.Companies.IgnoreQueryFilters().SingleAsync(c => c.Id == company));
            await ctx.SaveChangesAsync();

            // Companies are soft-deleted: the filtered query no longer sees the row
            return await ctx.Companies.CountAsync();
        });

        Assert.Equal(0, remaining);
    }

    [Fact]
    public async Task Auditable_StampsCreationUpdateAndSoftDeletionWithTheCurrentUser()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var actor = Guid.CreateVersion7();
        db.CurrentUser.UserId = actor;
        Tenant? tenant = null;
        await db.InGlobalScopeAsync(async ctx => tenant = await TestData.AddTenantAsync(ctx));

        Assert.Equal(actor, tenant!.CreatedBy);
        Assert.NotNull(tenant.CreatedAt);
        Assert.Equal(DateTimeKind.Utc, tenant.CreatedAt.Value.Kind);

        await db.InGlobalScopeAsync(async ctx =>
        {
            var stored = await ctx.Tenants.SingleAsync(t => t.Id == tenant.Id);
            stored.Rename("Renamed", "Renamed SA");
            await ctx.SaveChangesAsync();
            Assert.Equal(actor, stored.UpdatedBy);

            ctx.Tenants.Remove(stored);
            await ctx.SaveChangesAsync();
            Assert.Equal(actor, stored.DeletedBy);
            Assert.True(stored.IsDeleted);
        });
    }
}
