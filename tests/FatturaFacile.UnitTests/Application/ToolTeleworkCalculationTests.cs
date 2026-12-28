// <copyright file="ToolTeleworkCalculationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Application.Tools.Telework;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The telework share: exactly on a limit, half days, absences, trips and the calendar.</summary>
public sealed class ToolTeleworkCalculationTests
{
    /// <summary>Ticino has 250 working days in 2026; two absences leave 248, so 62 days at home are exactly 25 %.</summary>
    /// <param name="homeDays">The full days at home.</param>
    /// <param name="halfDays">The half days at home.</param>
    /// <param name="share">The expected share.</param>
    /// <param name="level">The expected level.</param>
    /// <param name="daysLeft">The expected days left.</param>
    [Theory]
    [InlineData(62, 0, "25.00", TeleworkLevels.Ok, "0")]
    [InlineData(61, 1, "24.80", TeleworkLevels.Ok, "0.5")]
    [InlineData(62, 1, "25.21", TeleworkLevels.Tax, "-0.5")]
    [InlineData(63, 0, "25.41", TeleworkLevels.Tax, "-1")]
    [InlineData(123, 1, "49.80", TeleworkLevels.Tax, "-61.5")]
    [InlineData(124, 0, "50.00", TeleworkLevels.Social, "-62")]
    public void Share_IsExactOnTheLimits(int homeDays, int halfDays, string share, string level, string daysLeft)
    {
        var result = TeleworkCalculation.Calculate(Input(homeDays, halfDays, offDays: 2), FrontierRules.Default);

        Assert.Equal(248, result.Totals.WorkDays);
        Assert.Equal(decimal.Parse(share, CultureInfo.InvariantCulture), result.Totals.SharePercent);
        Assert.Equal(level, result.Totals.Level);
        Assert.Equal(decimal.Parse(daysLeft, CultureInfo.InvariantCulture), result.DaysLeft);
    }

    /// <summary>The limits and the calendar come with the answer.</summary>
    [Fact]
    public void Result_CarriesRulesMonthsAndCalendar()
    {
        var result = TeleworkCalculation.Calculate(Input(62, 0, offDays: 2), FrontierRules.Default);

        Assert.Equal(new TeleworkRulesDto(new DateOnly(2024, 1, 1), 25m, 50m, 45), result.Rules);
        Assert.Equal(0m, result.HoursLeft);
        Assert.Equal(1984m, result.Totals.WorkHours);
        Assert.Equal(496m, result.Totals.HomeHours);
        Assert.Equal(12, result.Months.Count);
        Assert.Equal(result.Totals.WorkDays, result.Months.Sum(m => m.WorkDays));
        Assert.Equal(365, result.Calendar.Count);
        var newYear = result.Calendar[0];
        Assert.True(newYear.Holiday);
        Assert.Equal(TeleworkDayKinds.None, newYear.Kind);
    }

    /// <summary>More days without return than tolerated are flagged; holidays and weekdays can be changed.</summary>
    /// <param name="trips">The trip days.</param>
    /// <param name="exceeded">Whether the limit is exceeded.</param>
    [Theory]
    [InlineData(45, false)]
    [InlineData(46, true)]
    public void Trips_AreLimited(int trips, bool exceeded)
    {
        var days = WorkingDays().Take(trips).Select(d => new TeleworkDayInput(d, TeleworkDayKinds.Trip)).ToList();

        var result = TeleworkCalculation.Calculate(new TeleworkInput { Year = 2026, Days = days }, FrontierRules.Default);

        Assert.Equal(exceeded, result.TripLimitExceeded);
        Assert.Equal(0m, result.Totals.SharePercent);
    }

    /// <summary>Other weekdays and working holidays change the number of working days; no working day means no share.</summary>
    [Fact]
    public void Workdays_AreConfigurable()
    {
        var withHolidays = TeleworkCalculation.Calculate(new TeleworkInput { Year = 2026, ExcludeHolidays = false }, FrontierRules.Default);
        var saturday = TeleworkCalculation.Calculate(new TeleworkInput { Year = 2026, Workdays = [6], ExcludeHolidays = false, WeeklyHours = 8m }, FrontierRules.Default);
        var none = TeleworkCalculation.Calculate(
            new TeleworkInput { Year = 2026, Workdays = [1], Days = [.. Mondays().Select(d => new TeleworkDayInput(d, TeleworkDayKinds.Off))] },
            FrontierRules.Default);

        Assert.Equal(261, withHolidays.Totals.WorkDays);
        Assert.Equal(52, saturday.Totals.WorkDays);
        Assert.Equal(416m, saturday.Totals.WorkHours);
        Assert.Null(none.Totals.SharePercent);
        Assert.Equal(TeleworkLevels.Ok, none.Totals.Level);
    }

    /// <summary>Years before the limits, unknown kinds, duplicates and impossible hours are refused.</summary>
    [Fact]
    public void Validator_RefusesInvalidInput()
    {
        var validator = new CalculateTeleworkQueryValidator();
        var day = new DateOnly(2026, 2, 2);
        var bad = new TeleworkInput
        {
            Year = 2023,
            WeeklyHours = 0m,
            Workdays = [8],
            Canton = "XX",
            Days = [new TeleworkDayInput(day, TeleworkDayKinds.None)],
        };
        var twice = new TeleworkInput { Year = 2026, Days = [new TeleworkDayInput(day, TeleworkDayKinds.Home), new TeleworkDayInput(day, TeleworkDayKinds.Off)] };

        var errors = validator.Validate(new CalculateTeleworkQuery(bad)).Errors.Select(e => e.PropertyName).Order();

        Assert.Equal(["canton", "days", "weekly_hours", "workdays", "year"], errors);
        Assert.False(validator.Validate(new CalculateTeleworkQuery(twice)).IsValid);
        Assert.True(validator.Validate(new CalculateTeleworkQuery(new TeleworkInput { Year = 2027 })).IsValid);
    }

    private static TeleworkInput Input(int homeDays, int halfDays, int offDays)
    {
        var free = WorkingDays().ToList();
        List<TeleworkDayInput> days =
        [
            .. free.Take(homeDays).Select(d => new TeleworkDayInput(d, TeleworkDayKinds.Home)),
            .. free.Skip(homeDays).Take(halfDays).Select(d => new TeleworkDayInput(d, TeleworkDayKinds.Half)),
            .. free.Skip(homeDays + halfDays).Take(offDays).Select(d => new TeleworkDayInput(d, TeleworkDayKinds.Off)),
        ];
        return new TeleworkInput { Year = 2026, Canton = "TI", Days = days };
    }

    private static IEnumerable<DateOnly> WorkingDays()
    {
        var holidays = SwissHolidayCalendar.ForCanton("TI", 2026).Select(h => DateOnly.FromDateTime(h.Date)).ToHashSet();
        for (var date = new DateOnly(2026, 1, 1); date.Year == 2026; date = date.AddDays(1))
        {
            if (date.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday && !holidays.Contains(date))
            {
                yield return date;
            }
        }
    }

    private static IEnumerable<DateOnly> Mondays()
    {
        for (var date = new DateOnly(2026, 1, 5); date.Year == 2026; date = date.AddDays(7))
        {
            yield return date;
        }
    }
}
