// <copyright file="WorkingDays.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>
/// Working-day arithmetic of a project: a Monday-to-Sunday mask ("1111100" = Monday to Friday) plus holidays. A mask without
/// any working day falls back to Monday to Friday.
/// </summary>
public sealed class WorkingDays
{
    private const string Weekdays = "1111100";
    private const int Guard = 36_600;

    private readonly string _mask;
    private readonly HashSet<DateOnly> _holidays;

    /// <summary>Initializes a new instance of the <see cref="WorkingDays"/> class.</summary>
    /// <param name="mask">The working days from Monday to Sunday.</param>
    /// <param name="holidays">The non-working dates.</param>
    public WorkingDays(string mask, IEnumerable<DateOnly> holidays)
    {
        ArgumentNullException.ThrowIfNull(mask);
        ArgumentNullException.ThrowIfNull(holidays);
        _mask = mask.Length == 7 && mask.Contains('1', StringComparison.Ordinal) ? mask : Weekdays;
        _holidays = [.. holidays];
    }

    /// <summary>Builds the calendar of a project.</summary>
    /// <param name="project">The project.</param>
    /// <returns>The calendar.</returns>
    public static WorkingDays For(PrjProject project)
    {
        ArgumentNullException.ThrowIfNull(project);
        var holidays = project.NonWorkingDates is null ? [] : JsonSerializer.Deserialize<string[]>(project.NonWorkingDates) ?? [];
        return new WorkingDays(project.WorkingDaysMask, holidays.Select(d => DateOnly.TryParse(d, CultureInfo.InvariantCulture, out var date) ? date : default));
    }

    /// <summary>Tells whether a date is a working day.</summary>
    /// <param name="date">The date.</param>
    /// <returns>Whether work is done.</returns>
    public bool IsWorking(DateOnly date) => _mask[((int)date.DayOfWeek + 6) % 7] == '1' && !_holidays.Contains(date);

    /// <summary>Gets the date itself when it is a working day, otherwise the next one.</summary>
    /// <param name="date">The date.</param>
    /// <returns>The working day.</returns>
    public DateOnly SnapForward(DateOnly date)
    {
        for (var guard = 0; guard < Guard && !IsWorking(date); guard++)
        {
            date = date.AddDays(1);
        }

        return date;
    }

    /// <summary>Counts the working days in [from, to), negative when the end precedes the start.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The day after the last one.</param>
    /// <returns>The number of working days.</returns>
    public int Offset(DateOnly from, DateOnly to)
    {
        var (first, last, sign) = to < from ? (to, from, -1) : (from, to, 1);
        return sign * Count(first, last);
    }

    /// <summary>Gets the working day a number of working days after the first working day on or after a base.</summary>
    /// <param name="start">The base.</param>
    /// <param name="days">The working days to move, negative to go back.</param>
    /// <returns>The working day.</returns>
    public DateOnly AddDays(DateOnly start, int days)
    {
        var day = SnapForward(start);
        var step = days >= 0 ? 1 : -1;
        var remaining = Math.Abs(days);
        for (var guard = 0; remaining > 0 && guard < Guard; guard++)
        {
            day = day.AddDays(step);
            if (IsWorking(day))
            {
                remaining--;
            }
        }

        return day;
    }

    private int Count(DateOnly from, DateOnly to)
    {
        var count = 0;
        for (var day = from; day < to; day = day.AddDays(1))
        {
            if (IsWorking(day))
            {
                count++;
            }
        }

        return count;
    }
}
