// <copyright file="AssociationCourseCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Expands course schedules and suspensions into concrete lesson occurrences.
/// </summary>
/// <param name="schedules">The course schedule repository.</param>
/// <param name="suspensions">The course suspension repository.</param>
public sealed class AssociationCourseCalendar(
    IRepository<AssociationCourseSchedule> schedules,
    IRepository<AssociationCourseSuspension> suspensions)
{
    /// <summary>
    /// Returns all lesson occurrences for a course within the inclusive date range.
    /// </summary>
    /// <param name="course">The course.</param>
    /// <param name="from">The inclusive start date.</param>
    /// <param name="to">The inclusive end date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ordered list of lesson occurrences.</returns>
    public Task<IReadOnlyList<CourseOccurrenceDto>> GetOccurrencesAsync(
        AssociationCourse course,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(course);
        return GetOccurrencesCoreAsync(course, from, to, cancellationToken);
    }

    /// <summary>
    /// Determines whether a course has an active lesson, a suspended lesson, or no lesson on a day.
    /// </summary>
    /// <param name="course">The course.</param>
    /// <param name="day">The target date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>"lesson", "suspended", or "none".</returns>
    public async Task<string> GetDayStateAsync(
        AssociationCourse course,
        DateOnly day,
        CancellationToken cancellationToken = default)
    {
        var occurrences = await GetOccurrencesAsync(course, day, day, cancellationToken).ConfigureAwait(false);
        if (occurrences.Count == 0)
        {
            return "none";
        }

        var hasLesson = occurrences.Any(o => !o.Suspended);
        return hasLesson ? "lesson" : "suspended";
    }

    private static bool FallsOnDay(AssociationCourseSchedule schedule, DateOnly day) =>
        schedule.Pattern switch
        {
            AssociationCourseSchedule.DailyPattern => true,
            AssociationCourseSchedule.WeekdayPattern => IsoWeekday(day.DayOfWeek) == schedule.Weekday,
            AssociationCourseSchedule.DatePattern => schedule.OnDate == day,
            _ => false,
        };

    private static int IsoWeekday(DayOfWeek dayOfWeek) => dayOfWeek == DayOfWeek.Sunday ? 7 : (int)dayOfWeek;

    private async Task<IReadOnlyList<CourseOccurrenceDto>> GetOccurrencesCoreAsync(
        AssociationCourse course,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken)
    {
        var first = from > course.StartsOn ? from : course.StartsOn;
        var last = course.EndsOn is null || to < course.EndsOn.Value ? to : course.EndsOn.Value;

        if (first > last)
        {
            return [];
        }

        var courseSchedules = await schedules.ListAsync(s => s.CourseId == course.Id, cancellationToken).ConfigureAwait(false);
        var courseSuspensions = await suspensions.ListAsync(s => s.CourseId == course.Id, cancellationToken).ConfigureAwait(false);

        List<CourseOccurrenceDto> occurrences = [];
        for (var day = first; day <= last; day = day.AddDays(1))
        {
            var isSuspended = courseSuspensions.Any(s => day >= s.StartsOn && day <= s.EndsOn);

            foreach (var schedule in courseSchedules)
            {
                if (!FallsOnDay(schedule, day))
                {
                    continue;
                }

                occurrences.Add(new CourseOccurrenceDto(
                    course.Id,
                    course.Title,
                    day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    schedule.StartsAt.ToString("HH:mm", CultureInfo.InvariantCulture),
                    schedule.EndsAt.ToString("HH:mm", CultureInfo.InvariantCulture),
                    schedule.ResourceId ?? course.ResourceId,
                    isSuspended));
            }
        }

        return occurrences
            .OrderBy(o => o.Date, StringComparer.Ordinal)
            .ThenBy(o => o.StartsAt, StringComparer.Ordinal)
            .ToList();
    }
}
