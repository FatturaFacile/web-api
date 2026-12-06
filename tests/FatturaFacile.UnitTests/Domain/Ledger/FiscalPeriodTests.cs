// <copyright file="FiscalPeriodTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class FiscalPeriodTests
{
    private static readonly DateTime Instant = new(2027, 2, 1, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void NewPeriod_IsOpenAndTrimsTheName()
    {
        var yearId = Guid.NewGuid();

        var period = new FiscalPeriod(yearId, 3, "  March 2026 ", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31));

        Assert.Equal((yearId, 3, "March 2026"), (period.FiscalYearId, period.PeriodNumber, period.PeriodName));
        Assert.Equal((new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31)), (period.StartDate, period.EndDate));
        Assert.Equal((FiscalPeriodStatuses.Open, false, false), (period.Status, period.IsClosed, period.IsFiduciaryLocked));
        Assert.Null(period.FiduciaryLockedAt);
        Assert.Null(period.FiduciaryLockedBy);
        Assert.Null(period.FiduciaryLockReason);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(12)]
    [InlineData(13)]
    public void NewPeriod_AcceptsTheNumbersFromOneToThirteen(int number)
    {
        var period = new FiscalPeriod(Guid.NewGuid(), number, "P", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));

        Assert.Equal(number, period.PeriodNumber);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(14)]
    [InlineData(-1)]
    public void NewPeriod_RejectsANumberOutsideOneToThirteen(int number) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new FiscalPeriod(Guid.NewGuid(), number, "P", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)));

    [Fact]
    public void NewPeriod_RejectsABlankOrTooLongNameAndAnEndNotAfterTheStart()
    {
        Assert.Throws<ArgumentException>(() => new FiscalPeriod(Guid.NewGuid(), 1, " ", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FiscalPeriod(Guid.NewGuid(), 1, new string('p', FiscalCalendarRules.PeriodNameMaxLength + 1), new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)));
        Assert.Throws<ArgumentException>(() => new FiscalPeriod(Guid.NewGuid(), 1, "P", new DateOnly(2026, 1, 31), new DateOnly(2026, 1, 31)));
    }

    [Fact]
    public void CloseAndReopen_ChangeTheStatus()
    {
        var period = new FiscalPeriod(Guid.NewGuid(), 1, "P", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));

        period.Close();
        var closed = (period.Status, period.IsClosed);
        period.Reopen();

        Assert.Equal((FiscalPeriodStatuses.Closed, true), closed);
        Assert.Equal((FiscalPeriodStatuses.Open, false), (period.Status, period.IsClosed));
    }

    [Fact]
    public void LockByFiduciary_RecordsTheLockAndMarksThePeriodLocked()
    {
        var period = new FiscalPeriod(Guid.NewGuid(), 1, "P", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));

        period.LockByFiduciary(Instant, " fiduciary@example.com ", " Audit ");

        Assert.Equal((FiscalPeriodStatuses.LockedByFiduciary, true, false), (period.Status, period.IsFiduciaryLocked, period.IsClosed));
        Assert.Equal((Instant, "fiduciary@example.com", "Audit"), (period.FiduciaryLockedAt, period.FiduciaryLockedBy, period.FiduciaryLockReason));
    }

    [Fact]
    public void IsFiduciaryLocked_IsTrueForTheLockInstantAloneAndRejectsBadInputs()
    {
        var period = new FiscalPeriod(Guid.NewGuid(), 1, "P", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));

        Assert.Throws<ArgumentException>(() => period.LockByFiduciary(Instant, " ", reason: null));
        Assert.Throws<ArgumentOutOfRangeException>(() => period.LockByFiduciary(Instant, "who", new string('r', FiscalCalendarRules.TaskNoteMaxLength + 1)));
        period.LockByFiduciary(Instant, "who", reason: null);
        period.Reopen();

        Assert.True(period.IsFiduciaryLocked);
        Assert.Null(period.FiduciaryLockReason);
    }

    [Fact]
    public void AssignTenantAndCompany_StoreThem()
    {
        var period = new FiscalPeriod(Guid.NewGuid(), 1, "P", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        period.AssignTenant(tenant);
        period.AssignCompany(company);

        Assert.Equal((tenant, company), (period.TenantId, period.CompanyId));
    }
}
