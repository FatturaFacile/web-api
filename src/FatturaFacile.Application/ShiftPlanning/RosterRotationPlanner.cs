// <copyright file="RosterRotationPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>
/// Lays a rotation pattern over a period. It is pure: it says who works which template on which day and knows nothing about
/// contracts or labour law (the shifts are checked when they are stored).
/// </summary>
public static class RosterRotationPlanner
{
    /// <summary>Plans a rotation.</summary>
    /// <param name="pattern">The pattern (see <see cref="RosterRotationPatterns"/>).</param>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <param name="employeeCount">The size of the team.</param>
    /// <param name="templateCount">The number of templates the pattern rotates through.</param>
    /// <returns>The working days of every employee.</returns>
    public static IReadOnlyList<RosterRotationSlot> Plan(string pattern, DateOnly start, DateOnly end, int employeeCount, int templateCount)
    {
        if (employeeCount < 1 || templateCount < 1)
        {
            return [];
        }

        var fiveByTwo = string.Equals(pattern, RosterRotationPatterns.FiveByTwo, StringComparison.Ordinal);
        var cycle = RosterRotationPatterns.CycleDays(pattern);
        var workDays = RosterRotationPatterns.WorkDays(pattern);
        var firstMonday = Monday(start);
        var plan = new List<RosterRotationSlot>();
        for (var employee = 0; employee < employeeCount; employee++)
        {
            for (var day = start; day <= end; day = day.AddDays(1))
            {
                var dayIndex = day.DayNumber - start.DayNumber;
                bool works;
                int block;
                if (fiveByTwo)
                {
                    works = IsoWeekday(day) <= 5;
                    block = (Monday(day).DayNumber - firstMonday.DayNumber) / 7;
                }
                else
                {
                    var position = dayIndex + (employee % 2 != 0 ? cycle / 2 : 0);
                    works = position % cycle < workDays;
                    block = position / cycle;
                }

                if (works)
                {
                    plan.Add(new RosterRotationSlot(employee, day, (block + employee) % templateCount));
                }
            }
        }

        return plan;
    }

    private static int IsoWeekday(DateOnly day) => (((int)day.DayOfWeek + 6) % 7) + 1;

    private static DateOnly Monday(DateOnly day) => day.AddDays(1 - IsoWeekday(day));
}
