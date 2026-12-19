// <copyright file="LmRequestRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.LeaveManagement;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The rules that turn the dates and parts of a day of a request into days and hours.</summary>
public static class LmRequestRules
{
    /// <summary>The hours of a working day when no policy says otherwise.</summary>
    public const decimal DefaultHoursPerDay = 8m;

    private const string HourlyPrefix = "hourly:";

    private const decimal MinimumHourly = 0.25m;

    private const decimal Half = 0.5m;

    private const int LastWorkingWeekday = 5;

    private static readonly string[] PartsOfDay = ["morning", "afternoon", "half_day"];

    /// <summary>Resolves the days and hours of a request.</summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <param name="hoursPerDay">The hours of a working day.</param>
    /// <param name="halfDayOrHourly">The part of a day: morning, afternoon, half_day or hourly:N, or null.</param>
    /// <param name="explicitDays">The days the caller asked for, or null.</param>
    /// <param name="explicitHours">The hours the caller asked for, or null.</param>
    /// <returns>The days and the hours.</returns>
    public static (decimal Days, decimal Hours) Resolve(DateOnly start, DateOnly end, decimal hoursPerDay, string? halfDayOrHourly, decimal? explicitDays, decimal? explicitHours)
    {
        if (halfDayOrHourly?.StartsWith(HourlyPrefix, StringComparison.Ordinal) == true)
        {
            var parsed = decimal.TryParse(halfDayOrHourly[HourlyPrefix.Length..], NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : 0m;
            var hours = Math.Max(MinimumHourly, parsed);
            return (LmDecimal.Round2(hours / Math.Max(1m, hoursPerDay)), LmDecimal.Round2(hours));
        }

        if (halfDayOrHourly is not null && PartsOfDay.Contains(halfDayOrHourly, StringComparer.Ordinal))
        {
            return (Half, LmDecimal.Round2(hoursPerDay / 2m));
        }

        if (explicitHours is > 0m)
        {
            return (explicitDays is { } days ? LmDecimal.Round2(days) : LmDecimal.Round2(explicitHours.Value / Math.Max(1m, hoursPerDay)), LmDecimal.Round2(explicitHours.Value));
        }

        if (explicitDays is > 0m)
        {
            return (LmDecimal.Round2(explicitDays.Value), LmDecimal.Round2(explicitDays.Value * hoursPerDay));
        }

        var working = WorkingDays(start, end);
        var counted = working > 0 ? working : Math.Max(1, end.DayNumber - start.DayNumber + 1);
        return (LmDecimal.Round2(counted), LmDecimal.Round2(counted * hoursPerDay));
    }

    /// <summary>Counts the days from Monday to Friday between two days, both included.</summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <returns>The number of weekdays.</returns>
    public static int WorkingDays(DateOnly start, DateOnly end)
    {
        var count = 0;
        for (var day = start; day <= end; day = day.AddDays(1))
        {
            if (IsWeekday(day))
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Tells whether a day is from Monday to Friday.</summary>
    /// <param name="day">The day.</param>
    /// <returns>True for a weekday.</returns>
    public static bool IsWeekday(DateOnly day)
    {
        var iso = day.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)day.DayOfWeek;
        return iso <= LastWorkingWeekday;
    }

    /// <summary>Gets the amount a request moves in a ledger: its hours for a ledger in hours, its days otherwise.</summary>
    /// <param name="request">The request.</param>
    /// <returns>The amount.</returns>
    public static decimal LedgerAmount(LmLeaveRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return string.Equals(request.DurationUnit, LmUnitModes.Hours, StringComparison.Ordinal) ? request.RequestedHours : request.RequestedDays;
    }
}
