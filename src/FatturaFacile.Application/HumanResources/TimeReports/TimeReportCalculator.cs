// <copyright file="TimeReportCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Payroll.Employees;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>
/// Loads the working time of a user and evaluates it with <see cref="SwissWorkingTimeEngine"/>. The records of the human
/// resources module are turned into the context the engine reads, in the local time of the records.
/// </summary>
/// <param name="profiles">The recording profiles.</param>
/// <param name="employees">The employees.</param>
/// <param name="events">The clock events.</param>
/// <param name="days">The daily records.</param>
/// <param name="absences">The absences and holidays.</param>
/// <param name="names">The names.</param>
/// <param name="clock">The clock.</param>
public sealed class TimeReportCalculator(
    IRepository<TimeProfile> profiles,
    IRepository<HrEmployeeRecord> employees,
    IRepository<ClockEvent> events,
    IRepository<DailyTimeRecord> days,
    TimeAbsences absences,
    TimeNames names,
    TimeProvider clock)
{
    private const decimal DefaultWeeklyHours = 42m;

    private const decimal DefaultLegalMaximum = 45m;

    private const int DefaultWorkDays = 5;

    /// <summary>Evaluates the working time of a user for a period of local days.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public async Task<WorkingTimeReport> EvaluateAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var yearStart = new DateOnly(from.Year, 1, 1);
        var context = await LoadAsync(userId, yearStart, to, cancellationToken).ConfigureAwait(false);
        var before = 0;
        if (from > yearStart)
        {
            context.From = yearStart.ToDateTime(TimeOnly.MinValue);
            context.To = from.AddDays(-1).ToDateTime(TimeOnly.MinValue);
            before = SwissWorkingTimeEngine.Evaluate(context).StatutoryOvertimeMinutes;
        }

        context.From = from.ToDateTime(TimeOnly.MinValue);
        context.To = to.ToDateTime(TimeOnly.MinValue);
        context.StatutoryOvertimeBeforeMinutes = before;
        return SwissWorkingTimeEngine.Evaluate(context);
    }

    private static DateTime Wall(DateTime utc) => TimeClock.ToLocal(utc).DateTime;

    private async Task<WorkingTimeContext> LoadAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var profile = (await profiles.ListAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var hr = await employees.ListAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false);
        var hrEmployee = hr.FirstOrDefault();
        var userNames = await names.ForAsync([userId], cancellationToken).ConfigureAwait(false);
        var hired = profile?.HireDate ?? hrEmployee?.HireDate;
        var ended = profile?.TerminationDate ?? hrEmployee?.TerminationDate;
        var employee = new PayrollEmployee
        {
            Id = userId,
            FirstName = userNames.GetValueOrDefault(userId) ?? hrEmployee?.FullName ?? string.Empty,
            LastName = string.Empty,
            HireDate = hired is { } start ? start.ToDateTime(TimeOnly.MinValue) : DateTime.MinValue,
            TerminationDate = ended?.ToDateTime(TimeOnly.MinValue),
            WeeklyHours = profile?.WeeklyHours ?? DefaultWeeklyHours,
            LegalMaxWeeklyHours = profile?.LegalMaxWeeklyHours ?? DefaultLegalMaximum,
            WorkDaysPerWeek = profile?.WorkDaysPerWeek ?? DefaultWorkDays,
            TimeRecordingMode = profile?.Mode ?? TimeRecordingMode.Detailed,
            TimeRecordingAgreementDate = profile?.AgreementDate?.ToDateTime(TimeOnly.MinValue),
        };

        var firstInstant = TimeClock.StartOfDayUtc(from.AddDays(-1));
        var lastInstant = TimeClock.StartOfDayUtc(to.AddDays(2));
        var clockEvents = await events.ListAsync(x => x.UserId == userId && x.VoidedAt == null && x.OccurredAt >= firstInstant && x.OccurredAt < lastInstant, cancellationToken).ConfigureAwait(false);
        var records = await days.ListAsync(x => x.UserId == userId && x.WorkDate >= from && x.WorkDate <= to, cancellationToken).ConfigureAwait(false);
        return new WorkingTimeContext
        {
            Employee = employee,
            Now = Wall(clock.GetUtcNow().UtcDateTime),
            Events = [.. clockEvents.OrderBy(x => x.OccurredAt).ThenBy(x => x.CreatedAt).ThenBy(x => x.Id).Select(x => new TimeClockEvent { EmployeeId = userId, Timestamp = Wall(x.OccurredAt), EventType = x.EventType })],
            DailyRecords = [.. records.Select(x => new TimeDailyRecord { EmployeeId = userId, Date = x.WorkDate.ToDateTime(TimeOnly.MinValue), WorkedMinutes = x.WorkedMinutes, StartTime = x.StartTime is { } s ? Wall(s) : null, EndTime = x.EndTime is { } e ? Wall(e) : null })],
            Absences = await absences.AbsencesAsync([.. hr.Select(x => x.Id)], from, to, cancellationToken).ConfigureAwait(false),
            Holidays = await absences.HolidaysAsync(profile?.Canton, from, to, cancellationToken).ConfigureAwait(false),
        };
    }
}
