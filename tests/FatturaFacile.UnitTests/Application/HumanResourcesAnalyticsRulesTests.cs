// <copyright file="HumanResourcesAnalyticsRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Analytics;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The dates, numbers and query string rules of the workforce analytics.</summary>
public sealed class HumanResourcesAnalyticsRulesTests
{
    /// <summary>The current day follows the clock in UTC.</summary>
    [Fact]
    public void Today_FollowsTheClock()
    {
        var clock = new FixedClock(new DateTimeOffset(2027, 12, 31, 23, 30, 0, TimeSpan.Zero));
        Assert.Equal(new DateOnly(2027, 12, 31), HrAnalyticsCalendar.Today(clock));
        Assert.Throws<ArgumentNullException>(() => HrAnalyticsCalendar.Today(null!));
    }

    /// <summary>The range ends today and starts on the first of the month eleven months before, unless the query says otherwise.</summary>
    [Fact]
    public void Range_DefaultsToTheLastTwelveMonths()
    {
        var today = new DateOnly(2027, 3, 31);
        Assert.Equal((new DateOnly(2026, 4, 1), today), HrAnalyticsCalendar.RangeOf(new HrAnalyticsFilter(null, null, null, null, null), today));
        Assert.Equal((new DateOnly(2027, 1, 5), new DateOnly(2027, 2, 6)), HrAnalyticsCalendar.RangeOf(new HrAnalyticsFilter(new DateOnly(2027, 1, 5), new DateOnly(2027, 2, 6), null, null, null), today));
        Assert.Equal((new DateOnly(2026, 2, 1), new DateOnly(2027, 1, 20)), HrAnalyticsCalendar.RangeOf(new HrAnalyticsFilter(null, new DateOnly(2027, 1, 20), null, null, null), today));
        Assert.Throws<ArgumentNullException>(() => HrAnalyticsCalendar.RangeOf(null!, today));
    }

    /// <summary>An employee is employed from the hire date to the termination date, both days included.</summary>
    [Fact]
    public void Employed_CoversTheHireAndTheTerminationDays()
    {
        var left = new Employee { HireDate = new DateOnly(2020, 1, 10), TerminationDate = new DateOnly(2021, 1, 10) };
        Assert.False(HrAnalyticsCalendar.IsEmployedOn(left, new DateOnly(2020, 1, 9)));
        Assert.True(HrAnalyticsCalendar.IsEmployedOn(left, new DateOnly(2020, 1, 10)));
        Assert.True(HrAnalyticsCalendar.IsEmployedOn(left, new DateOnly(2021, 1, 10)));
        Assert.False(HrAnalyticsCalendar.IsEmployedOn(left, new DateOnly(2021, 1, 11)));
        Assert.True(HrAnalyticsCalendar.IsEmployedOn(new Employee { HireDate = new DateOnly(2020, 1, 10) }, new DateOnly(2040, 1, 1)));
        Assert.Throws<ArgumentNullException>(() => HrAnalyticsCalendar.IsEmployedOn(null!, new DateOnly(2020, 1, 1)));
    }

    /// <summary>A range is cut into months, quarters or years, the first and the last cut to the range.</summary>
    [Fact]
    public void Periods_AreCutToTheRange()
    {
        var months = HrAnalyticsCalendar.Periods(new DateOnly(2027, 1, 15), new DateOnly(2027, 3, 10), HrAnalyticsGranularities.Month);
        Assert.Equal(["2027-01", "2027-02", "2027-03"], months.Select(x => x.Label));
        Assert.Equal(new DateOnly(2027, 1, 15), months[0].Start);
        Assert.Equal(new DateOnly(2027, 1, 31), months[0].End);
        Assert.Equal(new DateOnly(2027, 2, 28), months[1].End);
        Assert.Equal(new DateOnly(2027, 3, 10), months[2].End);

        var quarters = HrAnalyticsCalendar.Periods(new DateOnly(2026, 11, 20), new DateOnly(2027, 5, 5), HrAnalyticsGranularities.Quarter);
        Assert.Equal(["2026-Q4", "2027-Q1", "2027-Q2"], quarters.Select(x => x.Label));
        Assert.Equal(new DateOnly(2026, 12, 31), quarters[0].End);
        Assert.Equal(new DateOnly(2027, 1, 1), quarters[1].Start);
        Assert.Equal(new DateOnly(2027, 3, 31), quarters[1].End);
        Assert.Equal(new DateOnly(2027, 5, 5), quarters[2].End);

        var years = HrAnalyticsCalendar.Periods(new DateOnly(2025, 6, 1), new DateOnly(2027, 2, 1), HrAnalyticsGranularities.Year);
        Assert.Equal(["2025", "2026", "2027"], years.Select(x => x.Label));
        Assert.Equal(new DateOnly(2025, 6, 1), years[0].Start);
        Assert.Equal(new DateOnly(2026, 12, 31), years[1].End);
        Assert.Equal(new DateOnly(2027, 2, 1), years[2].End);

        Assert.Empty(HrAnalyticsCalendar.Periods(new DateOnly(2027, 5, 1), new DateOnly(2027, 4, 1), HrAnalyticsGranularities.Month));
    }

    /// <summary>A range with more than 240 periods is refused.</summary>
    [Fact]
    public void Periods_AreLimited()
    {
        Assert.Equal(240, HrAnalyticsCalendar.Periods(new DateOnly(2000, 1, 1), new DateOnly(2019, 12, 31), HrAnalyticsGranularities.Month).Count);
        var tooLong = Assert.Throws<FieldRuleViolationException>(() => HrAnalyticsCalendar.Periods(new DateOnly(2000, 1, 1), new DateOnly(2030, 1, 1), HrAnalyticsGranularities.Month));
        Assert.Equal("hr_analytics_range_too_long", tooLong.Code);
        Assert.Equal("from", tooLong.Field);
    }

    /// <summary>Only the days from Monday to Friday count.</summary>
    [Fact]
    public void Weekdays_SkipTheWeekend()
    {
        Assert.Equal(5, HrAnalyticsCalendar.Weekdays(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 7)));
        Assert.Equal(0, HrAnalyticsCalendar.Weekdays(new DateOnly(2027, 3, 6), new DateOnly(2027, 3, 7)));
        Assert.Equal(11, HrAnalyticsCalendar.Weekdays(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 15)));
        Assert.Equal(1, HrAnalyticsCalendar.Weekdays(new DateOnly(2027, 3, 3), new DateOnly(2027, 3, 3)));
        Assert.Equal(3, HrAnalyticsCalendar.Weekdays(new DateOnly(2027, 3, 5), new DateOnly(2027, 3, 9)));
    }

    /// <summary>Numbers are rounded to two decimals with halves away from zero, and a rate needs a base.</summary>
    [Fact]
    public void Numbers_AreRounded()
    {
        Assert.Equal(0.13m, HrAnalyticsCalendar.Round(0.125m));
        Assert.Equal(0.13m, HrAnalyticsCalendar.Round(0.125d));
        Assert.Equal(-0.13m, HrAnalyticsCalendar.Round(-0.125m));
        Assert.Equal(33.33m, HrAnalyticsCalendar.Rate(1m, 3m));
        Assert.Null(HrAnalyticsCalendar.Rate(1m, 0m));
        Assert.Equal(0m, HrAnalyticsCalendar.Rate(0m, 5m));
    }

    /// <summary>The query string is checked like the Laravel form request, whichever analysis reads it.</summary>
    [Fact]
    public void Validator_ChecksTheSharedQueryString()
    {
        var valid = new GetHeadcountAnalyticsQueryValidator().Validate(new GetHeadcountAnalyticsQuery(new HrAnalyticsFilter(new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 1), null, "quarter", 365)));
        Assert.True(valid.IsValid);
        Assert.True(new GetTurnoverAnalyticsQueryValidator().Validate(new GetTurnoverAnalyticsQuery(new HrAnalyticsFilter(null, null, null, null, null))).IsValid);

        var invalid = new GetUpcomingExpiriesAnalyticsQueryValidator().Validate(new GetUpcomingExpiriesAnalyticsQuery(new HrAnalyticsFilter(new DateOnly(2027, 2, 1), new DateOnly(2027, 1, 1), null, "week", 0)));
        Assert.Equal(["granularity", "days", "to"], invalid.Errors.Select(x => x.PropertyName));
        Assert.Equal("The to field must be a date after or equal to from.", invalid.Errors[2].ErrorMessage);

        var tooMany = new GetTenureAnalyticsQueryValidator().Validate(new GetTenureAnalyticsQuery(new HrAnalyticsFilter(null, null, null, null, 366)));
        Assert.Equal("The days field must be between 1 and 365.", Assert.Single(tooMany.Errors).ErrorMessage);
        Assert.False(new GetAbsenteeismAnalyticsQueryValidator().Validate(new GetAbsenteeismAnalyticsQuery(new HrAnalyticsFilter(null, null, null, "decade", null))).IsValid);
        Assert.False(new GetPositionsAnalyticsQueryValidator().Validate(new GetPositionsAnalyticsQuery(new HrAnalyticsFilter(null, null, null, null, -1))).IsValid);
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
