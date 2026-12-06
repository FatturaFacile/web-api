// <copyright file="FiscalYearTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class FiscalYearTests
{
    private static readonly DateTime Instant = new(2027, 2, 1, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void NewYear_IsOpenAndUnlockedAndTrimsTheCode()
    {
        var year = new FiscalYear("  FY2026 ", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

        Assert.Equal(("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)), (year.YearCode, year.StartDate, year.EndDate));
        Assert.Equal((FiscalYearStatuses.Open, false, false, false), (year.Status, year.IsLocked, year.IsClosed, year.IsApprovedAtAgm));
        Assert.Null(year.TenantId);
        Assert.Null(year.CompanyId);
        Assert.Null(year.ClosedAt);
        Assert.Null(year.ReopenedAt);
        Assert.Null(year.AgmApprovedAt);
    }

    [Fact]
    public void NewYear_RejectsABlankOrTooLongCodeAndAnEndNotAfterTheStart()
    {
        Assert.Throws<ArgumentException>(() => new FiscalYear(" ", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FiscalYear(new string('y', FiscalCalendarRules.YearCodeMaxLength + 1), new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)));
        Assert.Throws<ArgumentException>(() => new FiscalYear("FY", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 1)));
        Assert.Throws<ArgumentException>(() => new FiscalYear("FY", new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 1)));
    }

    [Theory]
    [InlineData(2026, 1, 1, 2026, 12, 31, true)]
    [InlineData(2026, 4, 1, 2027, 3, 31, false)]
    [InlineData(2026, 1, 2, 2026, 12, 31, false)]
    [InlineData(2026, 1, 1, 2026, 11, 30, false)]
    [InlineData(2026, 1, 1, 2027, 12, 31, false)]
    public void IsCalendarYear_IsTrueOnlyFromJanuaryFirstToDecemberThirtyFirstOfOneYear(int fromYear, int fromMonth, int fromDay, int toYear, int toMonth, int toDay, bool expected)
    {
        var year = new FiscalYear("FY", new DateOnly(fromYear, fromMonth, fromDay), new DateOnly(toYear, toMonth, toDay));

        Assert.Equal(expected, year.IsCalendarYear);
    }

    [Fact]
    public void Close_ClosesAndLocksTheYearAndRecordsWhoAndWhen()
    {
        var year = new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var user = Guid.NewGuid();

        year.Close(Instant, user);

        Assert.Equal((FiscalYearStatuses.Closed, true, true), (year.Status, year.IsLocked, year.IsClosed));
        Assert.Equal((Instant, user), (year.ClosedAt, year.ClosedBy));
    }

    [Fact]
    public void Reopen_OpensAndUnlocksTheYearAndRecordsTheReason()
    {
        var year = new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var user = Guid.NewGuid();
        year.Close(Instant, user);

        year.Reopen(Instant.AddDays(1), user, "  Audit adjustments ");

        Assert.Equal((FiscalYearStatuses.Open, false), (year.Status, year.IsLocked));
        Assert.Equal((Instant.AddDays(1), user, "Audit adjustments"), (year.ReopenedAt, year.ReopenedBy, year.ReopenReason));
        Assert.Equal(Instant, year.ClosedAt);
    }

    [Fact]
    public void Reopen_RejectsABlankReasonAndLeavesTheYearAsItWas()
    {
        var year = new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        year.Close(Instant, Guid.NewGuid());

        Assert.Throws<ArgumentException>(() => year.Reopen(Instant, Guid.NewGuid(), " "));
        Assert.Throws<ArgumentOutOfRangeException>(() => year.Reopen(Instant, Guid.NewGuid(), new string('r', FiscalCalendarRules.ReopenReasonMaxLength + 1)));

        Assert.Equal((FiscalYearStatuses.Closed, true), (year.Status, year.IsLocked));
    }

    [Fact]
    public void ApproveAtAgm_LocksTheYearAndRecordsTheApproval()
    {
        var year = new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var user = Guid.NewGuid();

        year.ApproveAtAgm(Instant, user, " AGM-2027/01 ");

        Assert.True(year.IsApprovedAtAgm);
        Assert.True(year.IsLocked);
        Assert.Equal((Instant, user, "AGM-2027/01"), (year.AgmApprovedAt, year.AgmApprovedBy, year.AgmResolutionReference));
    }

    [Fact]
    public void ApproveAtAgm_AcceptsNoReferenceAndRejectsATooLongOne()
    {
        var year = new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

        Assert.Throws<ArgumentOutOfRangeException>(() => year.ApproveAtAgm(Instant, Guid.NewGuid(), new string('x', FiscalCalendarRules.ResolutionReferenceMaxLength + 1)));
        year.ApproveAtAgm(Instant, Guid.NewGuid(), " ");

        Assert.Null(year.AgmResolutionReference);
    }

    [Fact]
    public void AssignTenantAndCompany_StoreThem()
    {
        var year = new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        year.AssignTenant(tenant);
        year.AssignCompany(company);

        Assert.Equal((tenant, company), (year.TenantId, year.CompanyId));
    }
}
