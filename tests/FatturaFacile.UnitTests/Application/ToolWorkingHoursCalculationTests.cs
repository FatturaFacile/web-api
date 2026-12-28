// <copyright file="ToolWorkingHoursCalculationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.WorkingHours;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Worked hours: night shifts, equal times, targets, holidays and pay.</summary>
public sealed class ToolWorkingHoursCalculationTests
{
    private static readonly DateOnly Monday = new(2026, 3, 2);

    /// <summary>Equal start and end are never 24 hours; other entries say what is wrong.</summary>
    /// <param name="start">The start.</param>
    /// <param name="end">The end.</param>
    /// <param name="pause">The break.</param>
    /// <param name="status">The expected status.</param>
    /// <param name="minutes">The expected minutes.</param>
    [Theory]
    [InlineData("08:00", "17:00", 60, WorkingHoursStatuses.Ok, 480)]
    [InlineData("22:00", "6:00", 30, WorkingHoursStatuses.Ok, 450)]
    [InlineData("08:00", "08:00", 0, WorkingHoursStatuses.SameTime, null)]
    [InlineData("08:00", "09:00", 61, WorkingHoursStatuses.PauseExceedsShift, null)]
    [InlineData("08:00", "09:00", 60, WorkingHoursStatuses.Ok, 0)]
    [InlineData("08:00", null, 0, WorkingHoursStatuses.Incomplete, null)]
    [InlineData("", "", 0, WorkingHoursStatuses.Empty, null)]
    public void Day_HasAStatus(string? start, string? end, int pause, string status, int? minutes)
    {
        var result = WorkingHoursCalculation.Calculate(Input(days: [new WorkingHoursDayInput(Monday, start, end, pause)]));

        Assert.Equal(status, result.Days[0].Status);
        Assert.Equal(minutes, result.Days[0].Minutes);
        Assert.Equal(minutes ?? 0, result.TotalMinutes);
    }

    /// <summary>A period starts on the Monday of the anchor or covers its month.</summary>
    /// <param name="period">The period.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    [Theory]
    [InlineData(WorkingHoursPeriods.Week, "2026-03-02", "2026-03-08")]
    [InlineData(WorkingHoursPeriods.TwoWeeks, "2026-03-02", "2026-03-15")]
    [InlineData(WorkingHoursPeriods.Month, "2026-03-01", "2026-03-31")]
    public void Range_FollowsThePeriod(string period, string from, string to)
    {
        var range = WorkingHoursCalculation.Range(period, new DateOnly(2026, 3, 8));

        Assert.Equal((DateOnly.Parse(from, System.Globalization.CultureInfo.InvariantCulture), DateOnly.Parse(to, System.Globalization.CultureInfo.InvariantCulture)), range);
    }

    /// <summary>The pay adds holiday compensation, holiday supplement and the 13th salary share, each in cents.</summary>
    [Fact]
    public void Wage_IsComposed()
    {
        var days = Enumerable.Range(0, 5).Select(i => new WorkingHoursDayInput(Monday.AddDays(i), "08:00", "17:00", 60)).ToList();

        var result = WorkingHoursCalculation.Calculate(Input(days: days, contract: 40m, rate: 25m, holiday: 3m, thirteenth: true));

        Assert.Equal(2400, result.TargetMinutes);
        Assert.Equal(0, result.BalanceMinutes);
        Assert.Equal(40m, result.TotalDecimalHours);
        Assert.Equal(5, result.DaysWorked);
        Assert.Equal(
            new WorkingHoursWageDto(25m, 8.33m, 3m, 8.33m, 1000m, 83.30m, 30m, 92.74m, 1206.04m, 30.15m),
            result.Wage);
    }

    /// <summary>A public holiday on a weekday lowers the target only when holidays are excluded.</summary>
    /// <param name="exclude">Whether holidays are excluded.</param>
    /// <param name="target">The expected target in minutes.</param>
    [Theory]
    [InlineData(true, 1920)]
    [InlineData(false, 2400)]
    public void Target_FollowsHolidays(bool exclude, int target)
    {
        var input = new WorkingHoursInput
        {
            Period = WorkingHoursPeriods.Week,
            Anchor = new DateOnly(2026, 5, 1),
            Canton = "TI",
            ExcludeHolidays = exclude,
            ContractWeeklyHours = 40m,
        };

        var result = WorkingHoursCalculation.Calculate(input);

        Assert.Equal(1, result.HolidayCount);
        Assert.Equal(target, result.TargetMinutes);
        Assert.Equal(-target, result.BalanceMinutes);
        Assert.True(result.Days.Single(d => d.Date == new DateOnly(2026, 5, 1)).Holiday);
        Assert.Null(result.Wage);
    }

    /// <summary>Bad periods, times, duplicate days and unknown cantons are refused.</summary>
    [Fact]
    public void Validator_RefusesInvalidInput()
    {
        var validator = new CalculateWorkingHoursQueryValidator();
        var bad = new WorkingHoursInput
        {
            Period = "year",
            Canton = "XX",
            VacationWeeks = 3,
            HolidayPercent = 51m,
            HourlyRate = -1m,
            Days = [new WorkingHoursDayInput(Monday, "25:00", null, 0)],
        };
        var twice = Input(days: [new WorkingHoursDayInput(Monday, null, null, null), new WorkingHoursDayInput(Monday, null, null, null)]);

        var errors = validator.Validate(new CalculateWorkingHoursQuery(bad)).Errors.Select(e => e.PropertyName).Order();

        Assert.Equal(["anchor", "canton", "days", "holiday_percent", "hourly_rate", "period", "vacation_weeks"], errors);
        Assert.False(validator.Validate(new CalculateWorkingHoursQuery(twice)).IsValid);
        Assert.True(validator.Validate(new CalculateWorkingHoursQuery(Input())).IsValid);
    }

    private static WorkingHoursInput Input(
        IReadOnlyList<WorkingHoursDayInput>? days = null,
        decimal? contract = null,
        decimal? rate = null,
        decimal? holiday = null,
        bool thirteenth = false) =>
        new()
        {
            Period = WorkingHoursPeriods.Week,
            Anchor = Monday,
            Canton = "TI",
            Days = days,
            ContractWeeklyHours = contract,
            HourlyRate = rate,
            HolidayPercent = holiday,
            Thirteenth = thirteenth,
        };
}
