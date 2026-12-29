// <copyright file="EfUnitOfWorkUniqueViolationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class EfUnitOfWorkUniqueViolationTests
{
    private static readonly DateOnly End = new(2026, 11, 30);

    [Fact]
    public async Task SaveChanges_ADuplicateUniqueKeyIsReportedAsAUniqueConstraintViolation()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = await AddTenantAsync(db);
        _ = await SaveRunAsync(db, tenant);

        var (translated, inner, tracked) = await db.InTenantAsync(tenant, async (ctx, sp) =>
        {
            ctx.Set<GrIrClosingRun>().Add(NewRun(tenant));
            var unitOfWork = sp.GetRequiredService<IUnitOfWork>();

            var error = await Assert.ThrowsAsync<UniqueConstraintViolationException>(() => unitOfWork.SaveChangesAsync());

            return (error, error.InnerException, ctx.ChangeTracker.Entries().Count());
        });

        Assert.IsType<DbUpdateException>(inner);
        Assert.Equal(0, tracked);
        Assert.Contains("already exists", translated.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SaveChanges_AfterTheViolationTheWinnerCanBeReadAndTheUnitOfWorkIsUsable()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = await AddTenantAsync(db);
        var winner = await SaveRunAsync(db, tenant);

        var rows = await db.InTenantAsync(tenant, async (ctx, sp) =>
        {
            ctx.Set<GrIrClosingRun>().Add(NewRun(tenant));
            var unitOfWork = sp.GetRequiredService<IUnitOfWork>();
            _ = await Assert.ThrowsAsync<UniqueConstraintViolationException>(() => unitOfWork.SaveChangesAsync());

            ctx.Set<GrIrClosingRun>().Add(NewRun(tenant, "2026-12"));
            _ = await unitOfWork.SaveChangesAsync();
            return await ctx.Set<GrIrClosingRun>().OrderBy(r => r.PeriodKey).Select(r => r.PeriodKey).ToListAsync();
        });

        Assert.Equal(["2026-11", "2026-12"], rows);
        Assert.NotEqual(Guid.Empty, winner);
    }

    [Fact]
    public async Task SaveChanges_ATenantMayStoreItsOwnClosingOfTheSamePeriod()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        _ = await SaveRunAsync(db, await AddTenantAsync(db));

        var other = await SaveRunAsync(db, await AddTenantAsync(db));

        Assert.NotEqual(Guid.Empty, other);
    }

    private static GrIrClosingRun NewRun(Guid tenant, string period = "2026-11")
    {
        var run = new GrIrClosingRun(period, End, "EUR");
        run.AssignTenant(tenant);
        run.Close(("oic", "clearing", "accrued"), 0m, 0, DateTime.UtcNow, null);
        return run;
    }

    private static async Task<Guid> AddTenantAsync(SqliteTestDatabase db)
    {
        var id = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx => id = (await TestData.AddTenantAsync(ctx)).Id);
        return id;
    }

    private static async Task<Guid> SaveRunAsync(SqliteTestDatabase db, Guid tenant)
    {
        var id = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var run = NewRun(tenant);
            ctx.Set<GrIrClosingRun>().Add(run);
            _ = await ctx.SaveChangesAsync();
            id = run.Id;
        });
        return id;
    }
}
