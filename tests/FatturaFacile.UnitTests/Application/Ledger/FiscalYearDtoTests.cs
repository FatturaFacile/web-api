// <copyright file="FiscalYearDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class FiscalYearDtoTests
{
    private static readonly DateTime Instant = new(2027, 2, 1, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void From_RejectsANullYear() =>
        Assert.Throws<ArgumentNullException>(() => FiscalYearDto.From(null!));

    [Fact]
    public void From_ShowsAnOpenYearWithoutPeriodsWhenTheyWereNotLoaded()
    {
        var year = new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

        var dto = FiscalYearDto.From(year);

        Assert.Equal(("FY2026", "2026-01-01", "2026-12-31", "open", false), (dto.YearCode, dto.StartDate, dto.EndDate, dto.Status, dto.IsLocked));
        Assert.Null(dto.ClosedAt);
        Assert.Null(dto.ReopenedAt);
        Assert.Null(dto.AgmApprovedAt);
        Assert.Null(dto.Periods);
        Assert.DoesNotContain("periods", JsonSerializer.Serialize(dto, JsonSerializerOptions.Web), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void From_ShowsTheClosingTheReopeningAndTheApproval()
    {
        var year = new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var user = Guid.NewGuid();
        year.Close(Instant, user);
        year.Reopen(Instant.AddDays(1), user, "Audit");
        year.Close(Instant.AddDays(2), user);
        year.ApproveAtAgm(Instant.AddDays(3), user, "AGM-1");

        var dto = FiscalYearDto.From(year);

        Assert.Equal(("closed", true, "2027-02-03T09:30:00+00:00"), (dto.Status, dto.IsLocked, dto.ClosedAt));
        Assert.Equal(("2027-02-02T09:30:00+00:00", user, "Audit"), (dto.ReopenedAt, dto.ReopenedBy, dto.ReopenReason));
        Assert.Equal(("2027-02-04T09:30:00+00:00", user, "AGM-1"), (dto.AgmApprovedAt, dto.AgmApprovedBy, dto.AgmResolutionReference));
    }

    [Fact]
    public void From_ListsThePeriodsByNumber()
    {
        var harness = new LedgerHarness();
        var year = harness.AddCalendarYear();
        var shuffled = harness.FiscalPeriods.Items.Reverse().Take(3);

        var dto = FiscalYearDto.From(year, shuffled);

        Assert.Equal([10, 11, 12], dto.Periods!.Select(p => p.PeriodNumber));
    }

    [Fact]
    public void PeriodFrom_ShowsTheFiduciaryLock()
    {
        var period = new FiscalPeriod(Guid.NewGuid(), 4, "April 2026", new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));
        period.AssignTenant(Guid.NewGuid());
        period.LockByFiduciary(Instant, "fiduciary", "Audit");

        var dto = FiscalPeriodDto.From(period);

        Assert.Equal((period.Id, period.TenantId, period.FiscalYearId, 4), (dto.Id, dto.TenantId, dto.FiscalYearId, dto.PeriodNumber));
        Assert.Equal(("April 2026", "2026-04-01", "2026-04-30", "locked_by_fiduciary", true), (dto.PeriodName, dto.StartDate, dto.EndDate, dto.Status, dto.IsFiduciaryLocked));
        Assert.Equal(("2027-02-01T09:30:00+00:00", "fiduciary", "Audit"), (dto.FiduciaryLockedAt, dto.FiduciaryLockedBy, dto.FiduciaryLockReason));
    }

    [Fact]
    public void PeriodFrom_ShowsAnUnlockedPeriodAndRejectsNull()
    {
        var period = new FiscalPeriod(Guid.NewGuid(), 4, "April 2026", new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));

        var dto = FiscalPeriodDto.From(period);

        Assert.False(dto.IsFiduciaryLocked);
        Assert.Null(dto.FiduciaryLockedAt);
        Assert.Throws<ArgumentNullException>(() => FiscalPeriodDto.From(null!));
    }

    [Fact]
    public void ClosingRunFrom_ShowsTheResultWithFourDecimals()
    {
        var run = new FinancialClosingRun(Guid.NewGuid(), Guid.NewGuid(), 1234.5m, Guid.NewGuid(), Instant);
        run.AssignTenant(Guid.NewGuid());
        run.AssignCompany(Guid.NewGuid());

        var dto = FinancialClosingRunDto.From(run);

        Assert.Equal(("year_end", "completed", "1234.5000", "2027-02-01T09:30:00+00:00"), (dto.ClosingType, dto.Status, dto.NetIncomeAmount, dto.ExecutedAt));
        Assert.Equal((run.Id, run.TenantId, run.CompanyId, run.ClosingJournalId, run.ExecutedBy), (dto.Id, dto.TenantId, dto.CompanyId, dto.ClosingJournalId, dto.ExecutedBy));
        Assert.Equal(run.FiscalPeriodId, dto.FiscalPeriodId);
    }

    [Fact]
    public void ClosingRunFrom_ShowsAZeroResultAndRejectsNull()
    {
        var run = new FinancialClosingRun(Guid.NewGuid(), closingJournalId: null, 0m, Guid.NewGuid(), Instant);

        Assert.Equal("0.0000", FinancialClosingRunDto.From(run).NetIncomeAmount);
        Assert.Throws<ArgumentNullException>(() => FinancialClosingRunDto.From(null!));
    }
}
