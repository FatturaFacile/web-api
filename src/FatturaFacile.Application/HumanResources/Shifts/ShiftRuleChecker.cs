// <copyright file="ShiftRuleChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Payroll.Employees;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>
/// Checks a plan against the Swiss rest and maximum-hours rules by feeding the planned shifts to the same engine that evaluates
/// the clock events (<see cref="SwissWorkingTimeEngine"/>): there is a single implementation of the rules. Planned shifts are
/// always checked as detailed recording, whatever the profile of the employee, because a plan has start and end times. The break
/// of a shift is placed in its middle: the engine needs a position, the law only a duration.
/// </summary>
/// <param name="shifts">The shifts.</param>
/// <param name="types">The shift types.</param>
/// <param name="employees">The personnel records.</param>
/// <param name="profiles">The recording profiles.</param>
public sealed class ShiftRuleChecker(IRepository<Shift> shifts, IRepository<ShiftType> types, IRepository<HrEmployeeRecord> employees, IRepository<TimeProfile> profiles)
{
    private const decimal DefaultWeeklyHours = 42m;

    private const int DefaultLegalMaximum = 45;

    private const int DefaultWorkDays = 5;

    /// <summary>Checks the plan of a period.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="departmentId">The department the check is limited to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The findings.</returns>
    public async Task<IReadOnlyList<ShiftViolationDto>> CheckAsync(DateOnly from, DateOnly to, Guid? departmentId, CancellationToken cancellationToken)
    {
        var windowStart = from.AddDays(-Weekday(from));
        var windowEnd = to.AddDays(6 - Weekday(to));
        var first = windowStart.AddDays(-1);
        var kinds = (await types.ListAsync(x => x.Category == ShiftCategories.Working, cancellationToken).ConfigureAwait(false)).Select(x => x.Id).ToHashSet();
        var around = await shifts.ListAsync(x => x.WorkDate >= first && x.WorkDate <= windowEnd && x.StartsAt != null && x.EndsAt != null, cancellationToken).ConfigureAwait(false);
        var working = around.Where(x => kinds.Contains(x.ShiftTypeId)).ToLookup(x => x.EmployeeId);
        var planned = (await shifts.ListAsync(x => x.WorkDate >= from && x.WorkDate <= to && (departmentId == null || x.DepartmentId == departmentId), cancellationToken).ConfigureAwait(false))
            .Select(x => x.EmployeeId).Distinct().ToList();
        if (planned.Count == 0)
        {
            return [];
        }

        var people = await employees.ListAsync(x => planned.Contains(x.Id), cancellationToken).ConfigureAwait(false);
        var userIds = people.Where(x => x.UserId is not null).Select(x => x.UserId!.Value).ToList();
        var recording = (await profiles.ListAsync(x => userIds.Contains(x.UserId), cancellationToken).ConfigureAwait(false)).GroupBy(x => x.UserId).ToDictionary(x => x.Key, x => x.First());
        var violations = new List<ShiftViolationDto>();
        foreach (var person in people.OrderBy(x => x.FullName, StringComparer.Ordinal).ThenBy(x => x.Id))
        {
            var profile = person.UserId is { } user ? recording.GetValueOrDefault(user) : null;
            violations.AddRange(CheckEmployee(person, profile, working[person.Id], (from, to, windowStart, windowEnd)));
        }

        return violations;
    }

    private static int Weekday(DateOnly day) => ((int)day.DayOfWeek + 6) % 7;

    private static DateTime Wall(DateTime utc) => TimeClock.ToLocal(utc).DateTime;

    /// <summary>
    /// Rest below the reduced minimum, breaks and the daily span are outside the law; a rest between 8 and 11 hours and the notes
    /// on night and Sunday work depend on facts the plan does not hold (the week, the permit).
    /// </summary>
    /// <param name="day">The evaluated day.</param>
    /// <param name="issue">The finding of the day.</param>
    /// <returns>Whether the finding breaks the law.</returns>
    private static bool IsBlocking(WorkingDayResult day, string issue)
    {
        var restTooShort = day.RestBeforeMinutes is { } rest && rest < SwissWorkingTimeRules.ReducedDailyRestMinutes;
        var breakTooShort = day.BreakMinutes < SwissWorkingTimeRules.RequiredBreakMinutes(day.WorkedMinutes);
        var spanTooLong = day.FirstIn is { } start && day.LastOut is { } end && (end - start).TotalMinutes > SwissWorkingTimeRules.MaximumDailySpanMinutes;
        return issue switch
        {
            _ when issue.Contains("art. 15a", StringComparison.Ordinal) => restTooShort,
            _ when issue.Contains("art. 15 ", StringComparison.Ordinal) => breakTooShort,
            _ when issue.Contains("art. 10", StringComparison.Ordinal) => spanTooLong,
            _ => issue.Contains("art. 12", StringComparison.Ordinal),
        };
    }

    private static List<TimeClockEvent> PlannedEvents(Guid employeeId, IEnumerable<Shift> planned)
    {
        var events = new List<TimeClockEvent>();
        foreach (var shift in planned.OrderBy(x => x.StartsAt).ThenBy(x => x.Id))
        {
            var start = shift.StartsAt!.Value;
            var end = shift.EndsAt!.Value;
            events.Add(new TimeClockEvent { EmployeeId = employeeId, Timestamp = Wall(start), EventType = TimeEventType.In });
            if (shift.BreakMinutes > 0)
            {
                var middle = start.AddSeconds(Math.Floor(((end - start).TotalSeconds - (shift.BreakMinutes * 60d)) / 2d));
                events.Add(new TimeClockEvent { EmployeeId = employeeId, Timestamp = Wall(middle), EventType = TimeEventType.BreakStart });
                events.Add(new TimeClockEvent { EmployeeId = employeeId, Timestamp = Wall(middle.AddMinutes(shift.BreakMinutes)), EventType = TimeEventType.BreakEnd });
            }

            events.Add(new TimeClockEvent { EmployeeId = employeeId, Timestamp = Wall(end), EventType = TimeEventType.Out });
        }

        return events;
    }

    private static List<ShiftViolationDto> CheckEmployee(HrEmployeeRecord person, TimeProfile? profile, IEnumerable<Shift> planned, (DateOnly From, DateOnly To, DateOnly WindowStart, DateOnly WindowEnd) span)
    {
        var context = new WorkingTimeContext
        {
            Employee = new PayrollEmployee
            {
                Id = person.Id,
                FirstName = person.FullName,
                LastName = string.Empty,
                HireDate = DateTime.MinValue,
                WeeklyHours = profile?.WeeklyHours ?? DefaultWeeklyHours,
                LegalMaxWeeklyHours = profile?.LegalMaxWeeklyHours ?? DefaultLegalMaximum,
                WorkDaysPerWeek = profile?.WorkDaysPerWeek ?? DefaultWorkDays,
                TimeRecordingMode = TimeRecordingMode.Detailed,
            },
            From = span.WindowStart.ToDateTime(TimeOnly.MinValue),
            To = span.WindowEnd.ToDateTime(TimeOnly.MinValue),
            Now = span.WindowEnd.AddDays(2).ToDateTime(TimeOnly.MinValue),
            Events = PlannedEvents(person.Id, planned),
        };
        var report = SwissWorkingTimeEngine.Evaluate(context);
        var violations = new List<ShiftViolationDto>();
        foreach (var day in report.Days)
        {
            var date = DateOnly.FromDateTime(day.Date);
            if (date < span.From || date > span.To)
            {
                continue;
            }

            violations.AddRange(day.Issues.Select(issue => Violation(person, date, issue, IsBlocking(day, issue))));
        }

        foreach (var week in report.Weeks.Where(x => x.StatutoryOvertimeMinutes > 0))
        {
            var monday = DateOnly.FromDateTime(week.WeekStart);
            if (monday.AddDays(6) >= span.From && monday <= span.To)
            {
                var message = string.Create(
                    CultureInfo.InvariantCulture,
                    $"Settimana oltre il massimo legale di {week.LegalMaximumMinutes / 60} ore (art. 9 LL): {week.StatutoryOvertimeMinutes} minuti di lavoro straordinario pianificati");
                violations.Add(Violation(person, monday, message, blocking: true));
            }
        }

        return violations;
    }

    private static ShiftViolationDto Violation(HrEmployeeRecord person, DateOnly date, string message, bool blocking) => new()
    {
        EmployeeId = person.Id,
        EmployeeName = person.FullName,
        Date = date,
        Message = message,
        IsBlocking = blocking,
    };
}
