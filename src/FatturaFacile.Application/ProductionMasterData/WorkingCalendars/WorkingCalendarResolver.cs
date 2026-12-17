// <copyright file="WorkingCalendarResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>
/// What a calendar offers per day: the weekly shifts minus the planned shutdowns and the public holidays. A shift that
/// crosses midnight belongs to the day it starts on.
/// </summary>
/// <param name="calendar">The calendar.</param>
/// <param name="shifts">The weekly shifts.</param>
/// <param name="closures">The planned shutdowns.</param>
public sealed class WorkingCalendarResolver(
    ManufacturingWorkingCalendar calendar,
    IReadOnlyList<ManufacturingCalendarShift> shifts,
    IReadOnlyList<ManufacturingCalendarClosure> closures)
{
    private const int MaxSearchDays = 800;

    private readonly Dictionary<int, IReadOnlyDictionary<DateOnly, string>> _holidays = [];

    private readonly TimeZoneInfo _zone = TimeZoneInfo.FindSystemTimeZoneById(calendar.Timezone);

    /// <summary>Resolves one day.</summary>
    /// <param name="date">The local day.</param>
    /// <returns>The day.</returns>
    public CalendarDayDto Resolve(DateOnly date)
    {
        var closure = closures.FirstOrDefault(c => c.StartsOn <= date && c.EndsOn >= date);
        if (closure is not null)
        {
            return new(date, "planned_shutdown", closure.Reason, 0, []);
        }

        if (Holidays(date.Year).TryGetValue(date, out var holiday))
        {
            return new(date, "holiday", holiday, AvailableMinutes: 0, []);
        }

        var weekday = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
        var day = shifts.Where(s => s.DayOfWeek == weekday).OrderBy(s => s.StartTime)
            .Select(s => new CalendarDayShiftDto(
                s.ShiftCode,
                At(date, s.StartTime),
                At(s.CrossesMidnight ? date.AddDays(1) : date, s.EndTime),
                s.NetAvailableMinutes,
                s.LaborMultiplier))
            .ToList();
        var type = day.Count == 0 && weekday >= 6 ? "non_working_weekend" : "working_shift";
        return new(date, type, Label: null, day.Sum(s => s.NetMinutes), day);
    }

    /// <summary>The instant at which the net working minutes, started no earlier than the given one, are done.</summary>
    /// <param name="from">The start, UTC.</param>
    /// <param name="minutes">The working minutes.</param>
    /// <returns>The instant, UTC.</returns>
    /// <exception cref="FieldRuleViolationException">The calendar has no working time.</exception>
    public DateTime Advance(DateTime from, decimal minutes)
    {
        var cursor = new DateTimeOffset(DateTime.SpecifyKind(from, DateTimeKind.Utc));
        var remaining = Math.Max(0m, minutes);
        var first = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(cursor, _zone).DateTime).AddDays(-1);
        for (var offset = 0; offset < MaxSearchDays; offset++)
        {
            foreach (var shift in Resolve(first.AddDays(offset)).Shifts)
            {
                var wall = (decimal)(shift.EndAt - shift.StartAt).TotalMinutes;
                var start = shift.StartAt > cursor ? shift.StartAt : cursor;
                if (wall <= 0m || shift.NetMinutes <= 0 || start >= shift.EndAt)
                {
                    continue;
                }

                var rate = shift.NetMinutes / wall;
                var net = (decimal)(shift.EndAt - start).TotalMinutes * rate;
                if (remaining <= net + 0.000001m)
                {
                    return start.AddSeconds((double)Math.Round(remaining / rate * 60m, MidpointRounding.AwayFromZero)).UtcDateTime;
                }

                remaining -= net;
                cursor = shift.EndAt;
            }
        }

        throw new FieldRuleViolationException(
            "mfg_calendar_no_working_time",
            "working_calendar_id",
            $"Working calendar {calendar.Code} has no working time to schedule the operations.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = calendar.Code });
    }

    private DateTimeOffset At(DateOnly date, TimeOnly time)
    {
        var local = date.ToDateTime(time, DateTimeKind.Unspecified);

        // A time skipped by the switch to summer time moves one hour forward.
        if (_zone.IsInvalidTime(local))
        {
            local = local.AddHours(1);
        }

        return new DateTimeOffset(local, _zone.GetUtcOffset(local));
    }

    private IReadOnlyDictionary<DateOnly, string> Holidays(int year)
    {
        if (!_holidays.TryGetValue(year, out var days))
        {
            days = string.Equals(calendar.CountryCode, "IT", StringComparison.Ordinal)
                ? ItalianHolidayCalendar.ForProvince(calendar.RegionCode, year)
                : SwissHolidayCalendar.ForCanton(calendar.RegionCode, year).ToDictionary(h => DateOnly.FromDateTime(h.Date), h => h.Name);
            _holidays[year] = days;
        }

        return days;
    }
}
