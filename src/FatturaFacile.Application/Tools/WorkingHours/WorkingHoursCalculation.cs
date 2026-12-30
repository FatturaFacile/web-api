// <copyright file="WorkingHoursCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Payroll.Swiss;

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>
/// The arithmetic of a timesheet. Night shifts belong to the day they start; punches are not rounded and daylight saving
/// time is not considered.
/// </summary>
public static class WorkingHoursCalculation
{
    /// <summary>The 13th salary share in percent.</summary>
    public const decimal ThirteenthPercent = 8.33m;

    private const int MinutesPerDay = 1440;
    private const decimal MinutesPerHour = 60m;
    private const int WorkDaysPerWeek = 5;
    private const int DefaultVacationWeeks = 4;

    private static readonly string[] TimeFormats = ["H\\:mm", "HH\\:mm"];

    /// <summary>Reads a time of day, "H:mm" or "HH:mm".</summary>
    /// <param name="text">The text.</param>
    /// <param name="minutes">The minutes after midnight.</param>
    /// <returns><see langword="true"/> for a valid time.</returns>
    public static bool TryReadTime(string? text, out int minutes)
    {
        var read = TimeOnly.TryParseExact(text, TimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var time);
        minutes = read ? (time.Hour * 60) + time.Minute : 0;
        return read;
    }

    /// <summary>Gets the first and last day of a period.</summary>
    /// <param name="period">The period.</param>
    /// <param name="anchor">A day inside it.</param>
    /// <returns>The range.</returns>
    public static (DateOnly From, DateOnly To) Range(string? period, DateOnly anchor)
    {
        if (string.Equals(period, WorkingHoursPeriods.Month, StringComparison.Ordinal))
        {
            var first = new DateOnly(anchor.Year, anchor.Month, 1);
            return (first, first.AddMonths(1).AddDays(-1));
        }

        var monday = anchor.AddDays(-(((int)anchor.DayOfWeek + 6) % 7));
        return (monday, monday.AddDays(string.Equals(period, WorkingHoursPeriods.TwoWeeks, StringComparison.Ordinal) ? 13 : 6));
    }

    /// <summary>Calculates a validated timesheet.</summary>
    /// <param name="input">The timesheet.</param>
    /// <returns>The result.</returns>
    public static WorkingHoursDto Calculate(WorkingHoursInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var (from, to) = Range(input.Period, input.Anchor.GetValueOrDefault());
        var holidays = ToolCalendar.Holidays(input.Canton, from.Year, to.Year);
        var entries = (input.Days ?? []).Where(d => d.Date is not null).ToDictionary(d => d.Date!.Value);

        List<WorkingHoursDayDto> days = [];
        var workingDays = 0;
        var holidayCount = 0;
        for (var date = from; date <= to; date = date.AddDays(1))
        {
            var weekend = date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            var holiday = holidays.Contains(date);
            var (status, minutes) = Day(entries.GetValueOrDefault(date));
            days.Add(new WorkingHoursDayDto(date, weekend, holiday, status, minutes));

            if (!weekend)
            {
                holidayCount += holiday ? 1 : 0;
                workingDays += holiday && input.ExcludeHolidays ? 0 : 1;
            }
        }

        var total = days.Sum(d => d.Minutes ?? 0);
        int? target = input.ContractWeeklyHours is > 0m
            ? (int)Math.Round(workingDays * input.ContractWeeklyHours.Value * MinutesPerHour / WorkDaysPerWeek, MidpointRounding.AwayFromZero)
            : null;

        return new WorkingHoursDto(
            from,
            to,
            days,
            total,
            ToolAmounts.Round(total / MinutesPerHour),
            days.Count(d => d.Minutes is not null),
            holidayCount,
            target,
            total - target,
            input.HourlyRate is > 0m ? Wage(input, total) : null);
    }

    private static (string Status, int? Minutes) Day(WorkingHoursDayInput? entry)
    {
        var hasStart = TryReadTime(entry?.Start, out var start);
        var hasEnd = TryReadTime(entry?.End, out var end);
        if (!hasStart && !hasEnd)
        {
            return (WorkingHoursStatuses.Empty, null);
        }

        if (!hasStart || !hasEnd)
        {
            return (WorkingHoursStatuses.Incomplete, null);
        }

        if (start == end)
        {
            return (WorkingHoursStatuses.SameTime, null);
        }

        var span = end > start ? end - start : end + MinutesPerDay - start;
        var pause = entry!.PauseMinutes.GetValueOrDefault();
        return pause > span ? (WorkingHoursStatuses.PauseExceedsShift, null) : (WorkingHoursStatuses.Ok, span - pause);
    }

    private static WorkingHoursWageDto Wage(WorkingHoursInput input, int totalMinutes)
    {
        var rate = input.HourlyRate.GetValueOrDefault();
        var vacationPercent = SwissPayrollRules.HolidayCompensationPercent(input.VacationWeeks ?? DefaultVacationWeeks);
        var holidayPercent = input.HolidayPercent.GetValueOrDefault();
        var thirteenthPercent = input.Thirteenth ? ThirteenthPercent : 0m;

        var basic = ToolAmounts.Round(totalMinutes * rate / MinutesPerHour);
        var vacation = ToolAmounts.Round(basic * vacationPercent / 100m);
        var holiday = ToolAmounts.Round(basic * holidayPercent / 100m);
        var thirteenth = ToolAmounts.Round((basic + vacation + holiday) * thirteenthPercent / 100m);
        var gross = basic + vacation + holiday + thirteenth;
        var effective = totalMinutes > 0 ? ToolAmounts.Round(gross * MinutesPerHour / totalMinutes) : 0m;

        return new WorkingHoursWageDto(
            rate, vacationPercent, holidayPercent, thirteenthPercent, basic, vacation, holiday, thirteenth, gross, effective);
    }
}
