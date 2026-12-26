// <copyright file="ScheduleTimesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Schedules;
using FatturaFacile.Domain.Analytics;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class ScheduleTimesTests
{
    [Theory]
    [InlineData("0 7 * * *")]
    [InlineData("*/15 8-18 * * mon-fri")]
    [InlineData("0 0 1,15 jan,jul *")]
    [InlineData("5/10 * * * 7")]
    [InlineData("0 0 29 2 *")]
    public void Parse_AcceptsValidExpressions(string expression) => Assert.NotNull(CronSchedule.Parse(expression));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0 7 * *")]
    [InlineData("0 7 * * * *")]
    [InlineData("60 * * * *")]
    [InlineData("* 24 * * *")]
    [InlineData("* * 0 * *")]
    [InlineData("* * * 13 *")]
    [InlineData("* * * * 8")]
    [InlineData("*/0 * * * *")]
    [InlineData("5-1 * * * *")]
    [InlineData("1/2/3 * * * *")]
    [InlineData("a * * * *")]
    [InlineData("0 0 31 2 *")]
    public void Parse_RefusesInvalidExpressions(string? expression) => Assert.Null(CronSchedule.Parse(expression));

    [Fact]
    public void Next_UsesTheOffsetOfTheZoneOnBothSidesOfAClockChange()
    {
        var zone = ScheduleTimes.Zone("Europe/Zurich")!;

        var runs = CronSchedule.Parse("0 7 * * *")!.Next(zone, new DateTime(2026, 3, 27, 12, 0, 0, DateTimeKind.Utc), 3);

        Assert.Equal(TimeSpan.FromHours(1), runs[0].Offset);
        Assert.Equal(TimeSpan.FromHours(2), runs[2].Offset);
        Assert.All(runs, r => Assert.Equal(7, r.Hour));
    }

    [Fact]
    public void Next_SkipsTheMissingHour()
    {
        var runs = CronSchedule.Parse("30 2 * * *")!.Next(ScheduleTimes.Zone("Europe/Zurich")!, new DateTime(2026, 3, 28, 12, 0, 0, DateTimeKind.Utc), 1);

        Assert.Equal(30, runs[0].Day);
    }

    [Fact]
    public void Next_RunsOnEitherDayFieldWhenBothAreRestricted()
    {
        var runs = CronSchedule.Parse("0 0 13 * fri")!.Next(TimeZoneInfo.Utc, new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc), 3);

        Assert.Equal([6, 13, 20], runs.Select(r => r.Day));
    }

    [Theory]
    [InlineData("daily", null, null, "2026-03-11")]
    [InlineData("weekly", 1, null, "2026-03-16")]
    [InlineData("weekly", 7, null, "2026-03-15")]
    [InlineData("monthly", null, 5, "2026-04-05")]
    public void Plan_SetsTheNextRunOfADatedSchedule(string frequency, int? dayOfWeek, int? dayOfMonth, string expected)
    {
        var schedule = new ExportSchedule { Frequency = frequency, DayOfWeek = dayOfWeek, DayOfMonth = dayOfMonth, Timezone = "UTC" };

        ScheduleTimes.Plan(schedule, new DateTime(2026, 3, 10, 12, 0, 0, DateTimeKind.Utc));

        Assert.Equal(DateOnly.ParseExact(expected, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), schedule.NextRunOn);
        Assert.Equal(ScheduleTimes.DatedHour, schedule.NextRunAt!.Value.Hour);
    }

    [Fact]
    public void Zone_IsNullWhenUnknown() => Assert.Null(ScheduleTimes.Zone("Mars/Olympus"));
}
