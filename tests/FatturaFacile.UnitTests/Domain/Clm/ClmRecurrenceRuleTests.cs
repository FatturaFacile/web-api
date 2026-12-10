// <copyright file="ClmRecurrenceRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;

namespace FatturaFacile.UnitTests.Domain.Clm;

public sealed class ClmRecurrenceRuleTests
{
    [Theory]
    [InlineData("FREQ=DAILY", "2027-01-31", "2027-02-01")]
    [InlineData("FREQ=WEEKLY;INTERVAL=2", "2027-01-31", "2027-02-14")]
    [InlineData("FREQ=MONTHLY", "2027-01-31", "2027-02-28")]
    [InlineData("freq=monthly;interval=3", "2027-01-31", "2027-04-30")]
    [InlineData("FREQ=QUARTERLY", "2027-01-15", "2027-04-15")]
    [InlineData("FREQ=YEARLY", "2028-02-29", "2029-02-28")]
    [InlineData(" FREQ=YEARLY ; INTERVAL=0 ", "2027-06-01", "2028-06-01")]
    public void NextDue_AddsTheIntervalWithoutOverflowingTheMonth(string rule, string current, string expected)
    {
        var parsed = ClmRecurrenceRule.Parse(rule);

        Assert.NotNull(parsed);
        Assert.Equal(DateOnly.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), parsed.NextDue(DateOnly.Parse(current, System.Globalization.CultureInfo.InvariantCulture)));
    }

    [Theory]
    [InlineData("FREQ=MONTHLY;UNTIL=20270215", "2027-01-31", "2027-02-28", true)]
    [InlineData("FREQ=MONTHLY;UNTIL=2027-03-31", "2027-01-31", "2027-02-28", false)]
    [InlineData("FREQ=MONTHLY;UNTIL=20270331T000000Z", "2027-01-31", "2027-02-28", false)]
    public void NextDue_StopsAfterTheEndDay(string rule, string current, string next, bool ended)
    {
        var parsed = ClmRecurrenceRule.Parse(rule);

        Assert.NotNull(parsed);
        var result = parsed.NextDue(DateOnly.Parse(current, System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(ended ? null : DateOnly.Parse(next, System.Globalization.CultureInfo.InvariantCulture), result);
    }

    [Fact]
    public void Parse_ReadsTheIntervalCountAndEndDay()
    {
        var parsed = ClmRecurrenceRule.Parse("FREQ=MONTHLY;INTERVAL=3;COUNT=12;UNTIL=20281231");

        Assert.Equal(new ClmRecurrenceRule("MONTHLY", 3, 12, new DateOnly(2028, 12, 31)), parsed);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("INTERVAL=2")]
    [InlineData("FREQ=HOURLY")]
    [InlineData("FREQ=MONTHLY;UNTIL=nonsense")]
    [InlineData("no equals sign")]
    public void Parse_RejectsWhatIsNotARule(string? rule) =>
        Assert.Null(ClmRecurrenceRule.Parse(rule));

    [Fact]
    public void Parse_TreatsAnUnreadableIntervalAsOne()
    {
        var parsed = ClmRecurrenceRule.Parse("FREQ=DAILY;INTERVAL=abc;COUNT=x");

        Assert.Equal(new ClmRecurrenceRule("DAILY", 1, null, null), parsed);
    }

    [Fact]
    public void NextDue_OutsideTheCalendar_IsNull()
    {
        var parsed = ClmRecurrenceRule.Parse("FREQ=YEARLY");

        Assert.NotNull(parsed);
        Assert.Null(parsed.NextDue(DateOnly.MaxValue));
        Assert.Null(ClmRecurrenceRule.Parse("FREQ=WEEKLY;INTERVAL=2147483647")!.NextDue(new DateOnly(2027, 1, 1)));
    }
}
