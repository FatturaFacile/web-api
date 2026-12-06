// <copyright file="FiscalCalendarErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class FiscalCalendarErrorsTests
{
    [Fact]
    public void TheNotFoundErrors_CarryTheirCodes()
    {
        Assert.Equal(("ledger_fiscal_year_not_found", "The fiscal year does not exist."), (FiscalCalendarErrors.YearMissing().Code, FiscalCalendarErrors.YearMissing().Message));
        Assert.Equal("ledger_fiscal_period_not_found", FiscalCalendarErrors.PeriodMissing().Code);
        Assert.Equal("ledger_period_close_task_not_found", FiscalCalendarErrors.TaskMissing().Code);
        Assert.Equal("ledger_closing_stage_not_found", FiscalCalendarErrors.StageMissing().Code);
        Assert.Equal("ledger_closing_period_not_found", FiscalCalendarErrors.ClosingPeriodMissing().Code);
    }

    [Fact]
    public void CloseBlocked_NamesThePeriodAndJoinsTheIssues()
    {
        var error = FiscalCalendarErrors.CloseBlocked("March 2026", ["Draft journals not yet posted (2).", "Blocking close tasks still open (1)."]);

        Assert.Equal(FiscalCalendarErrors.PeriodCloseBlocked, error.Code);
        Assert.Equal("Cannot close fiscal period [March 2026]: Draft journals not yet posted (2). Blocking close tasks still open (1).", error.Message);
        Assert.Equal("March 2026", error.Parameters["period"]);
        Assert.Equal("Draft journals not yet posted (2). Blocking close tasks still open (1).", error.Parameters["issues"]);
    }

    [Fact]
    public void CloseBlocked_RejectsNullIssues() =>
        Assert.Throws<ArgumentNullException>(() => FiscalCalendarErrors.CloseBlocked("March", null!));

    [Fact]
    public void ThePeriodConflicts_NameThePeriodAndTheYear()
    {
        var yearClosed = FiscalCalendarErrors.PeriodYearIsClosed("March 2026", "FY2026");
        var locked = FiscalCalendarErrors.ChecklistLocked("March 2026");

        Assert.Equal((FiscalCalendarErrors.PeriodYearClosed, "Cannot reopen fiscal period [March 2026]: parent fiscal year [FY2026] is closed."), (yearClosed.Code, yearClosed.Message));
        Assert.Equal(("March 2026", "FY2026"), (yearClosed.Parameters["period"], yearClosed.Parameters["year"]));
        Assert.Equal((FiscalCalendarErrors.PeriodChecklistLocked, "Fiscal period [March 2026] is closed: its checklist cannot change."), (locked.Code, locked.Message));
        Assert.Equal("March 2026", locked.Parameters["period"]);
    }

    [Fact]
    public void TheYearConflicts_NameTheYear()
    {
        var closed = FiscalCalendarErrors.AlreadyClosed("FY2026");
        var open = FiscalCalendarErrors.PeriodsStillOpen("FY2026", 3);
        var approved = FiscalCalendarErrors.ApprovedAtAgm("FY2026");
        var notClosed = FiscalCalendarErrors.NotClosed("FY2026");
        var notClosedForAgm = FiscalCalendarErrors.NotClosedForAgm("FY2026");
        var notClosedForCarry = FiscalCalendarErrors.NotClosedForCarryForward("FY2026");

        Assert.Equal((FiscalCalendarErrors.YearAlreadyClosed, "Fiscal year [FY2026] is already closed."), (closed.Code, closed.Message));
        Assert.Equal((FiscalCalendarErrors.YearPeriodsOpen, "Cannot close fiscal year [FY2026]: 3 fiscal periods are still open."), (open.Code, open.Message));
        Assert.Equal(3, open.Parameters["count"]);
        Assert.Equal(FiscalCalendarErrors.YearApprovedAtAgm, approved.Code);
        Assert.Contains("approved by the General Assembly", approved.Message, StringComparison.Ordinal);
        Assert.Equal((FiscalCalendarErrors.YearNotClosed, "Fiscal year [FY2026] is not closed."), (notClosed.Code, notClosed.Message));
        Assert.Equal(FiscalCalendarErrors.YearNotClosedForAgm, notClosedForAgm.Code);
        Assert.Equal(FiscalCalendarErrors.YearNotClosedForCarryForward, notClosedForCarry.Code);
        Assert.All(new[] { closed, approved, notClosed, notClosedForAgm, notClosedForCarry }, e => Assert.Equal("FY2026", e.Parameters["year"]));
    }

    [Fact]
    public void OutOfOrder_NamesTheStages()
    {
        var error = FiscalCalendarErrors.OutOfOrder("FY2026", 3, 2);

        Assert.Equal((FiscalCalendarErrors.StageOutOfOrder, "Stage 3 of the closing of fiscal year [FY2026] cannot run before stage 2 is completed."), (error.Code, error.Message));
        Assert.Equal((3, 2), (error.Parameters["stage"], error.Parameters["previous"]));
    }
}
