// <copyright file="FiscalCalendarRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class FiscalCalendarRulesTests
{
    [Fact]
    public void Limits_FollowTheLaravelRequests()
    {
        Assert.Equal((20, 100, 1, 12, 13), (FiscalCalendarRules.YearCodeMaxLength, FiscalCalendarRules.PeriodNameMaxLength, FiscalCalendarRules.FirstPeriodNumber, FiscalCalendarRules.LastRegularPeriodNumber, FiscalCalendarRules.AdjustmentPeriodNumber));
        Assert.Equal((3, 500, 190), (FiscalCalendarRules.ReopenReasonMinLength, FiscalCalendarRules.ReopenReasonMaxLength, FiscalCalendarRules.ResolutionReferenceMaxLength));
        Assert.Equal((190, 1000, 1000), (FiscalCalendarRules.TaskTitleMaxLength, FiscalCalendarRules.TaskDescriptionMaxLength, FiscalCalendarRules.TaskNoteMaxLength));
    }

    [Fact]
    public void SubledgerModules_ListTheSevenSubledgersAClosingLocks() =>
        Assert.Equal(["GL", "AR", "AP", "INVENTORY", "PAYROLL", "FIXED_ASSETS", "PROJECTS"], FiscalCalendarRules.SubledgerModules);

    [Fact]
    public void YearEndStages_ListTheFourStagesInOrder() =>
        Assert.Equal(["period_lock", "net_result", "closing", "opening"], FiscalCalendarRules.YearEndStages);

    [Fact]
    public void Statuses_HaveTheLaravelValues()
    {
        Assert.Equal(("open", "closed"), (FiscalYearStatuses.Open, FiscalYearStatuses.Closed));
        Assert.Equal(("open", "closed", "hard_locked", "locked_by_fiduciary"), (FiscalPeriodStatuses.Open, FiscalPeriodStatuses.Closed, FiscalPeriodStatuses.HardLocked, FiscalPeriodStatuses.LockedByFiduciary));
        Assert.Equal(["open", "done", "waived"], PeriodCloseTaskStatuses.All);
    }

    [Theory]
    [InlineData("open", true)]
    [InlineData("done", true)]
    [InlineData("waived", true)]
    [InlineData("OPEN", false)]
    [InlineData("closed", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValid_AcceptsOnlyTheThreeTaskStatuses(string? value, bool expected) =>
        Assert.Equal(expected, PeriodCloseTaskStatuses.IsValid(value));
}
