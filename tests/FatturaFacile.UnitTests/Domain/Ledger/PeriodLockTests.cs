// <copyright file="PeriodLockTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class PeriodLockTests
{
    private static readonly DateTime Instant = new(2027, 2, 1, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void NewLock_IsLockedAndUpperCasesTheSubledger()
    {
        var periodId = Guid.NewGuid();
        var user = Guid.NewGuid();

        var periodLock = new PeriodLock(periodId, " ar ", user, Instant);

        Assert.Equal((periodId, "AR", true), (periodLock.FiscalPeriodId, periodLock.SubledgerModule, periodLock.IsLocked));
        Assert.Equal((user, Instant), (periodLock.LockedBy, periodLock.LockedAt));
        Assert.Null(periodLock.TenantId);
    }

    [Fact]
    public void NewLock_RejectsABlankSubledger() =>
        Assert.Throws<ArgumentException>(() => new PeriodLock(Guid.NewGuid(), " ", Guid.NewGuid(), Instant));

    [Fact]
    public void UnlockAndLock_ToggleTheLockAndRecordWhoLockedAgain()
    {
        var periodLock = new PeriodLock(Guid.NewGuid(), "GL", Guid.NewGuid(), Instant);
        var other = Guid.NewGuid();

        periodLock.Unlock();
        var unlocked = periodLock.IsLocked;
        periodLock.Lock(other, Instant.AddDays(1));

        Assert.False(unlocked);
        Assert.Equal((true, other, Instant.AddDays(1)), (periodLock.IsLocked, periodLock.LockedBy, periodLock.LockedAt));
    }

    [Fact]
    public void AssignTenant_StoresIt()
    {
        var periodLock = new PeriodLock(Guid.NewGuid(), "GL", Guid.NewGuid(), Instant);
        var tenant = Guid.NewGuid();

        periodLock.AssignTenant(tenant);

        Assert.Equal(tenant, periodLock.TenantId);
    }
}
