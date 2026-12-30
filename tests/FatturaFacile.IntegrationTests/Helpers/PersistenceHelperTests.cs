// <copyright file="PersistenceHelperTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Sync;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Infrastructure.BulkOperations;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Mobile;
using FatturaFacile.Infrastructure.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Helpers;

/// <summary>The small adapters over the database and the user manager.</summary>
public sealed class PersistenceHelperTests
{
    private static readonly Guid Tenant = Guid.CreateVersion7();

    [Fact]
    public async Task UserLocale_IsWrittenForAKnownUser()
    {
        var user = new ApplicationUser();
        var users = Users(user, IdentityResult.Success);

        await new UserLocaleWriter(users.Object).SetAsync(Guid.NewGuid(), "de-CH", default);

        Assert.Equal("de-CH", user.Locale);
        users.Verify(u => u.UpdateAsync(user), Times.Once);
    }

    [Fact]
    public async Task UserLocale_AMissingUserOrAFailedUpdateIsRefused()
    {
        var missing = new UserLocaleWriter(Users(user: null, IdentityResult.Success).Object);
        var failing = new UserLocaleWriter(Users(new ApplicationUser(), IdentityResult.Failed()).Object);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => missing.SetAsync(Guid.NewGuid(), "en", default));
        var conflict = await Assert.ThrowsAsync<ConflictException>(() => failing.SetAsync(Guid.NewGuid(), "en", default));

        Assert.Equal("user_update_failed", conflict.Code);
    }

    [Fact]
    public async Task SbcFigures_AverageNothingIsZeroAndMoneyIsAddedInCents()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await SeedShiftsAsync(db, Guid.NewGuid(), Guid.NewGuid());

        var (empty, average, sum, count) = await db.InTenantAsync(Tenant, async (context, _) =>
        {
            var figures = new EfSbcFigures(context);
            return (
                await figures.AverageAsync<EmployeeShift>(s => s.Notes == "none", s => s.StartsAt.Day, default),
                await figures.AverageAsync<EmployeeShift>(s => s.Notes == null, s => s.StartsAt.Day, default),
                await figures.SumAsync<EmployeeShift>(s => s.Notes == null, s => s.Notes == null ? 1.5m : 0m, default),
                await figures.CountAsync<EmployeeShift>(s => s.Notes == null, default));
        });

        Assert.Equal((0m, 2m, 3m, 2), (empty, average, sum, count));
    }

    [Fact]
    public async Task MobileSync_AnUnknownEntityHasNoRecordsAndAnUndatedRecordIsTheOldest()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var user = Guid.NewGuid();
        await SeedShiftsAsync(db, user, Guid.NewGuid());

        var (unknown, shifts) = await db.InTenantAsync(Tenant, async (context, _) =>
        {
            await context.Set<EmployeeShift>().ExecuteUpdateAsync(s => s
                .SetProperty(e => e.UpdatedAt, (DateTime?)null)
                .SetProperty(e => e.CreatedAt, (DateTime?)null));
            var reader = new EfMobileSyncReader(context);
            return (
                await reader.ReadAsync(new MobileSyncQuery("products", user, Since: null, After: null, 10), default),
                await reader.ReadAsync(new MobileSyncQuery(MobileSyncCatalog.EmployeeShifts, user, Since: null, After: null, 10), default));
        });

        Assert.Same(MobileSyncBatch.Empty, unknown);
        Assert.Equal(DateTime.UnixEpoch, Assert.Single(shifts.Rows).UpdatedAt);
        Assert.False(shifts.HasMore);
    }

    [Fact]
    public async Task References_AreCountedAndRepointedWithinOneCompany()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var removed = Guid.NewGuid();
        var other = Guid.NewGuid();
        await SeedShiftsAsync(db, removed, other);

        var (counted, elsewhere, moved, users, found) = await db.InTenantAsync(Tenant, async (context, _) =>
        {
            var query = new ReferenceQuery<EmployeeShift>();

            // A column of a table whose own records are merged: not nullable, so nothing is cleared first.
            var column = new ReferenceColumn("UserId", Nullable: false, TenantNullable: true, Tenant, PointsAtOwnType: true);
            var countedRows = await query.CountAsync(context, column, [removed], default);
            var elsewhereRows = await query.CountAsync(context, column with { TenantId = Guid.NewGuid() }, [removed], default);
            var movedRows = await query.RepointAsync(context, column, [removed], other, default);
            var owners = await context.Set<EmployeeShift>().AsNoTracking().Select(s => s.UserId).ToListAsync();
            var referenced = await query.FindAsync(context, "UserId", [other], excludeSelf: true, default);
            return (countedRows, elsewhereRows, movedRows, owners, referenced);
        });

        Assert.Equal((1, 0, 1), (counted, elsewhere, moved));
        Assert.All(users, u => Assert.Equal(other, u));
        Assert.Equal([other], found);
    }

    private static Mock<UserManager<ApplicationUser>> Users(ApplicationUser? user, IdentityResult update)
    {
        var users = new Mock<UserManager<ApplicationUser>>(Mock.Of<IUserStore<ApplicationUser>>(), null, null, null, null, null, null, null, null);
        users.Setup(u => u.FindByIdAsync(It.IsAny<string>())).ReturnsAsync(user);
        users.Setup(u => u.UpdateAsync(It.IsAny<ApplicationUser>())).ReturnsAsync(update);
        return users;
    }

    private static Task SeedShiftsAsync(SqliteTestDatabase db, Guid first, Guid second) =>
        db.InTenantAsync(Tenant, async (context, _) =>
        {
            // The tenant, the users and the work sites are not under test here.
            await context.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = OFF");
            context.AddRange(Shift(first, 1), Shift(second, 3));
            return await context.SaveChangesAsync();
        });

    private static EmployeeShift Shift(Guid user, int day) =>
        new()
        {
            UserId = user,
            StartsAt = new DateTime(2026, 3, day, 8, 0, 0, DateTimeKind.Utc),
            EndsAt = new DateTime(2026, 3, day, 16, 0, 0, DateTimeKind.Utc),
        };
}
