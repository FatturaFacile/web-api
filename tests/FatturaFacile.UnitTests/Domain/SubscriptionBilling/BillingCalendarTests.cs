// <copyright file="BillingCalendarTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.UnitTests.Domain.SubscriptionBilling;

public sealed class BillingCalendarTests
{
    [Theory]
    [InlineData("monthly", 1, 1)]
    [InlineData("quarterly", 1, 3)]
    [InlineData("semiannual", 2, 12)]
    [InlineData("annual", 1, 12)]
    [InlineData("yearly", 1, 12)]
    [InlineData("multi_year", 1, 24)]
    [InlineData("monthly", 0, 1)]
    public void MonthsPerPeriod_MultipliesTheIntervalByTheCount(string interval, int count, int expected)
    {
        Assert.Equal(expected, BillingCalendar.MonthsPerPeriod(interval, count));
        Assert.Equal(expected, BillingCalendar.MrrDivisor(interval, count));
    }

    [Fact]
    public void MonthsPerPeriod_RefusesAnUnknownInterval() =>
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => BillingCalendar.MonthsPerPeriod("weekly", 1));

    [Fact]
    public void Period_Anniversary_RunsFromTheStartToTheDayBeforeTheNextAnniversary()
    {
        var anchor = new DateOnly(2027, 1, 31);

        var first = BillingCalendar.Period(anchor, anchor, BillingIntervals.Monthly, 1, BillingAlignments.Anniversary);
        var second = BillingCalendar.Period(anchor, new DateOnly(2027, 2, 28), BillingIntervals.Monthly, 1, BillingAlignments.Anniversary);

        Assert.Equal((anchor, new DateOnly(2027, 2, 27)), first);
        Assert.Equal((new DateOnly(2027, 2, 28), new DateOnly(2027, 3, 30)), second);
    }

    [Theory]
    [InlineData("monthly", "2027-03-15", "2027-04-01")]
    [InlineData("quarterly", "2027-05-10", "2027-07-01")]
    [InlineData("semiannual", "2027-02-01", "2027-07-01")]
    [InlineData("annual", "2027-09-09", "2028-01-01")]
    [InlineData("multi_year", "2027-09-09", "2029-01-01")]
    public void NextPeriodStart_Calendar_StartsOnTheFirstDayOfTheNextCalendarPeriod(string interval, string day, string expected)
    {
        var date = DateOnly.Parse(day, System.Globalization.CultureInfo.InvariantCulture);

        var next = BillingCalendar.NextPeriodStart(date, date, interval, 1, BillingAlignments.Calendar);

        Assert.Equal(DateOnly.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), next);
    }

    [Fact]
    public void NextPeriodStart_Anniversary_ClampsTheMonthEnd_AndSkipsPastAnchors()
    {
        var anchor = new DateOnly(2027, 1, 31);

        var next = BillingCalendar.NextPeriodStart(anchor, new DateOnly(2027, 4, 15), BillingIntervals.Monthly, 1, BillingAlignments.Anniversary);

        Assert.Equal(new DateOnly(2027, 4, 30), next);
    }

    [Fact]
    public void NextPeriodStart_Anniversary_FallsBackWhenTheStartIsBeyondTheSearch()
    {
        var anchor = new DateOnly(2000, 1, 1);

        var next = BillingCalendar.NextPeriodStart(anchor, new DateOnly(2200, 1, 1), BillingIntervals.Monthly, 1, BillingAlignments.Anniversary);

        Assert.Equal(new DateOnly(2200, 2, 1), next);
    }
}
