// <copyright file="AccountingPeriodCalendarTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain;

/// <summary>
/// The invariants of the fiscal calendar: periods without gaps or overlaps, leap years, week-based calendars and the state machine.
/// </summary>
public sealed class AccountingPeriodCalendarTests
{
    public static TheoryData<string, int, int, bool> Calendars => new()
    {
        { FiscalCalendarTypes.CalendarYear, 1, 6, true },
        { FiscalCalendarTypes.CalendarYear, 7, 6, true },
        { FiscalCalendarTypes.FourFourFive, 1, 6, true },
        { FiscalCalendarTypes.FourFourFive, 2, 0, false },
        { FiscalCalendarTypes.FiftyTwoFiftyThree, 1, 6, true },
        { FiscalCalendarTypes.FiftyTwoFiftyThree, 10, 5, false },
    };

    [Theory]
    [MemberData(nameof(Calendars))]
    public void Generate_PeriodsCoverEveryYearWithoutGapsAndYearsFollowEachOther(string type, int startMonth, int weekEndDay, bool lastWeekday)
    {
        var calendar = Calendar(type, startMonth, (DayOfWeek)weekEndDay, lastWeekday);
        var previousEnd = FiscalCalendarGenerator.Generate(calendar, 1999).EndDate;

        for (var year = 2000; year <= 2060; year++)
        {
            var plan = FiscalCalendarGenerator.Generate(calendar, year);

            Assert.Equal(12, plan.Periods.Count);
            Assert.True(PeriodSequence.Covers(plan.Periods, plan.StartDate, plan.EndDate));
            Assert.Equal(previousEnd.AddDays(1), plan.StartDate);
            previousEnd = plan.EndDate;
        }
    }

    [Theory]
    [InlineData(2026, 28)]
    [InlineData(2028, 29)]
    [InlineData(2100, 28)]
    [InlineData(2400, 29)]
    public void Generate_CalendarYear_FollowsTheLeapYears(int year, int february)
    {
        var plan = FiscalCalendarGenerator.Generate(Calendar(FiscalCalendarTypes.CalendarYear), year);

        Assert.Equal(new DateOnly(year, 2, february), plan.Periods[1].EndDate);
        Assert.Equal((new DateOnly(year, 1, 1), new DateOnly(year, 12, 31)), (plan.StartDate, plan.EndDate));
    }

    [Fact]
    public void Generate_AShiftedStartMonth_IsNamedByTheYearItEnds()
    {
        var plan = FiscalCalendarGenerator.Generate(Calendar(FiscalCalendarTypes.CalendarYear, startMonth: 7), 2027);

        Assert.Equal((new DateOnly(2026, 7, 1), new DateOnly(2027, 6, 30)), (plan.StartDate, plan.EndDate));
    }

    [Fact]
    public void Generate_FourFourFive_HasWeekPatternAndTheExtraWeekInTheLastPeriod()
    {
        var calendar = Calendar(FiscalCalendarTypes.FourFourFive);
        var lengths = new HashSet<int>();

        for (var year = 2020; year <= 2040; year++)
        {
            var plan = FiscalCalendarGenerator.Generate(calendar, year);
            var weeks = plan.Periods.Select(p => (p.EndDate.DayNumber - p.StartDate.DayNumber + 1) / 7).ToList();
            var total = plan.EndDate.DayNumber - plan.StartDate.DayNumber + 1;
            _ = lengths.Add(total);

            Assert.Equal(new[] { 4, 4, 5, 4, 4, 5, 4, 4, 5, 4, 4 }, weeks.Take(11));
            Assert.Equal(total == 371 ? 6 : 5, weeks[11]);
            Assert.Equal(DayOfWeek.Saturday, plan.EndDate.DayOfWeek);
        }

        Assert.Equal(new[] { 364, 371 }, lengths.Order());
    }

    [Fact]
    public void Generate_TheAdjustmentPeriod_IsTheLastDayOfTheYear()
    {
        var calendar = Calendar(FiscalCalendarTypes.CalendarYear);
        calendar.HasSpecialPeriod = true;

        var plan = FiscalCalendarGenerator.Generate(calendar, 2026);
        var special = plan.Periods[^1];

        Assert.Equal(13, plan.Periods.Count);
        Assert.Equal((13, plan.EndDate, plan.EndDate), (special.Number, special.StartDate, special.EndDate));
    }

    [Fact]
    public void Generate_RefusesUnknownShapesAndImpossibleValues()
    {
        _ = Assert.Throws<ArgumentNullException>(() => FiscalCalendarGenerator.Generate(null!, 2026));
        _ = Assert.Throws<ArgumentException>(() => FiscalCalendarGenerator.Generate(Calendar("lunar"), 2026));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => FiscalCalendarGenerator.Generate(Calendar(FiscalCalendarTypes.CalendarYear), 1900));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => FiscalCalendarGenerator.Generate(Calendar(FiscalCalendarTypes.CalendarYear), 9999));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => FiscalCalendarGenerator.Generate(Calendar(FiscalCalendarTypes.CalendarYear, startMonth: 0), 2026));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => FiscalCalendarGenerator.Generate(Calendar(FiscalCalendarTypes.CalendarYear, startMonth: 13), 2026));
    }

    [Fact]
    public void PeriodSequence_DetectsOverlapsAndGaps()
    {
        var january = new CalendarPeriodSpan(1, "January", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        var february = new CalendarPeriodSpan(2, "February", new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28));
        var end = february.EndDate;

        Assert.True(PeriodSequence.Covers([february, january], january.StartDate, end));
        Assert.False(PeriodSequence.Covers([january], january.StartDate, end));
        Assert.False(PeriodSequence.Covers([january, february with { StartDate = new DateOnly(2026, 2, 2) }], january.StartDate, end));
        Assert.True(PeriodSequence.Overlaps(january.StartDate, january.EndDate, january.EndDate, end));
        Assert.False(PeriodSequence.Overlaps(january.StartDate, january.EndDate, february.StartDate, end));
    }

    [Theory]
    [InlineData(FiscalPeriodStatuses.Open, FiscalPeriodStatuses.SoftClosed, true)]
    [InlineData(FiscalPeriodStatuses.SoftClosed, FiscalPeriodStatuses.Closed, true)]
    [InlineData(FiscalPeriodStatuses.Closed, FiscalPeriodStatuses.Open, true)]
    [InlineData(FiscalPeriodStatuses.Open, FiscalPeriodStatuses.Closed, false)]
    [InlineData(FiscalPeriodStatuses.SoftClosed, FiscalPeriodStatuses.Open, false)]
    [InlineData(FiscalPeriodStatuses.Closed, FiscalPeriodStatuses.SoftClosed, false)]
    public void StateMachine_AllowsOnlyTheOrderedMoves(string from, string to, bool allowed) =>
        Assert.Equal(allowed, PeriodStatusMachine.CanTransition(from, to));

    [Theory]
    [InlineData(FiscalPeriodStatuses.Open, false, true)]
    [InlineData(FiscalPeriodStatuses.SoftClosed, false, false)]
    [InlineData(FiscalPeriodStatuses.SoftClosed, true, true)]
    [InlineData(FiscalPeriodStatuses.Closed, true, false)]
    [InlineData(FiscalPeriodStatuses.LockedByFiduciary, true, false)]
    public void StateMachine_OnlyPrivilegedRolesPostIntoASoftClosedPeriod(string status, bool privileged, bool accepted) =>
        Assert.Equal(accepted, PeriodStatusMachine.AcceptsPostings(status, privileged));

    [Fact]
    public void Period_EveryStatusChangeAndPostingAdvancesItsCounters()
    {
        var period = new FiscalPeriod(Guid.CreateVersion7(), 1, "January", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));

        period.RecordPosting();
        period.SoftClose();
        period.SoftClose();
        period.Close();

        Assert.Equal((1L, 2L, false), (period.PostingSequence, period.RowVersion, period.IsSpecial));
        _ = Assert.Throws<InvalidOperationException>(period.SoftClose);
        period.Reopen();
        period.RegisterLockChange();
        Assert.Equal((FiscalPeriodStatuses.Open, 4L), (period.Status, period.RowVersion));
    }

    [Fact]
    public void Period_OnlyTheAdjustmentPeriodMayLastASingleDay()
    {
        var day = new DateOnly(2026, 12, 31);

        Assert.True(new FiscalPeriod(Guid.CreateVersion7(), 13, "Adjustments", day, day).IsSpecial);
        _ = Assert.Throws<ArgumentException>(() => new FiscalPeriod(Guid.CreateVersion7(), 12, "December", day, day));
    }

    private static FiscalCalendar Calendar(string type, int startMonth = 1, DayOfWeek weekEndDay = DayOfWeek.Saturday, bool lastWeekday = true) =>
        new() { CalendarType = type, StartMonth = startMonth, WeekEndDay = weekEndDay, EndsOnLastWeekdayOfMonth = lastWeekday };
}
