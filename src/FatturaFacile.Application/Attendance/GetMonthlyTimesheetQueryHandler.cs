// <copyright file="GetMonthlyTimesheetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Handles <see cref="GetMonthlyTimesheetQuery"/>: a row for every day of the month, with the punches, the computed timesheet when there
/// is one, the pending correction requests and, for a day without a timesheet, the time the employee owes.
/// </summary>
/// <param name="directory">The employees.</param>
/// <param name="profiles">The labour rules.</param>
/// <param name="holidays">The public holidays.</param>
/// <param name="absences">The approved leave.</param>
/// <param name="bank">The time bank.</param>
/// <param name="views">The views.</param>
/// <param name="sheets">The timesheets.</param>
/// <param name="events">The clock events.</param>
/// <param name="details">The attendance details.</param>
/// <param name="corrections">The correction requests.</param>
/// <param name="closures">The monthly closures.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class GetMonthlyTimesheetQueryHandler(
    AttendanceDirectory directory,
    AttendanceProfiles profiles,
    AttendanceHolidays holidays,
    AttendanceAbsences absences,
    AttendanceTimeBank bank,
    AttendanceViews views,
    IRepository<AttTimesheet> sheets,
    IRepository<ClockEvent> events,
    IRepository<AttClockDetail> details,
    IRepository<AttCorrection> corrections,
    IRepository<AttMonthClosure> closures,
    TimeProvider clock) : IRequestHandler<GetMonthlyTimesheetQuery, AttMonthlyDto>
{
    /// <inheritdoc/>
    public Task<AttMonthlyDto> Handle(GetMonthlyTimesheetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static AttMonthTotalsDto Totals(IReadOnlyCollection<AttTimesheet> rows) => new()
    {
        ScheduledMinutes = rows.Sum(s => s.ScheduledMinutes),
        WorkedMinutes = rows.Sum(s => s.ActualWorkedMinutes),
        BreakMinutes = rows.Sum(s => s.BreakMinutes),
        DeltaFlextimeMinutes = rows.Sum(s => s.DeltaFlextimeMinutes),
        UeberstundenMinutes = rows.Sum(s => s.SwissUeberstundenMinutes),
        UeberzeitMinutes = rows.Sum(s => s.SwissUeberzeitMinutes),
        ItalianOvertimeMinutes = rows.Sum(s => s.ItalianOvertimeMinutes),
        NightMinutes = rows.Sum(s => s.NightShiftMinutes),
        SundayHolidayMinutes = rows.Sum(s => s.SundayHolidayMinutes),
        MealVouchers = rows.Count(s => s.MealVoucherEligible),
        AnomalyDays = rows.Count(s => !string.Equals(s.ComplianceStatus, AttComplianceStatuses.Compliant, StringComparison.Ordinal)),
    };

    private async Task<AttMonthlyDto> HandleCoreAsync(GetMonthlyTimesheetQuery request, CancellationToken cancellationToken)
    {
        var userId = await directory.ResolveAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var employee = await directory.SummaryAsync(userId, cancellationToken).ConfigureAwait(false);
        var rules = await profiles.RulesAsync(userId, cancellationToken).ConfigureAwait(false);
        var today = TimeClock.LocalDay(clock.GetUtcNow().UtcDateTime);
        var year = request.Year ?? today.Year;
        var month = request.Month ?? today.Month;
        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var rows = (await sheets.ListAsync(s => s.UserId == userId && s.WorkDate >= from && s.WorkDate <= to, cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.WorkDate);
        var start = TimeClock.StartOfDayUtc(from);
        var end = TimeClock.StartOfDayUtc(to.AddDays(1));
        var punches = await events.ListAsync(e => e.UserId == userId && e.VoidedAt == null && e.OccurredAt >= start && e.OccurredAt < end, cancellationToken).ConfigureAwait(false);
        var ids = punches.Select(e => e.Id).ToList();
        var attached = (ids.Count == 0 ? [] : await details.ListAsync(d => ids.Contains(d.ClockEventId), cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.ClockEventId);
        var pending = await corrections.ListAsync(c => c.UserId == userId && c.WorkDate >= from && c.WorkDate <= to && c.Status == AttCorrectionStatuses.Pending, cancellationToken).ConfigureAwait(false);
        var calendar = await holidays.LoadAsync(rules.Jurisdiction, rules.Canton, [year], cancellationToken).ConfigureAwait(false);
        var away = await absences.AbsentDaysAsync(userId, from, to, cancellationToken).ConfigureAwait(false);
        var ledger = await bank.PeekAsync(userId, cancellationToken).ConfigureAwait(false);
        var closure = (await closures.ListAsync(c => c.UserId == userId && c.Year == year && c.Month == month, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var byDay = punches
            .OrderBy(e => e.OccurredAt).ThenBy(e => e.CreatedAt).ThenBy(e => e.Id)
            .GroupBy(e => attached.TryGetValue(e.Id, out var d) ? d.WorkDate : TimeClock.LocalDay(e.OccurredAt))
            .ToDictionary(g => g.Key, g => (IReadOnlyList<AttClockEventDto>)[.. g.Select(e => AttendanceViews.EventDetail(e, attached.GetValueOrDefault(e.Id)))]);
        var open = pending.GroupBy(c => c.WorkDate).ToDictionary(g => g.Key, g => (IReadOnlyList<AttCorrectionDto>)[.. g.Select(c => views.Correction(c, employee))]);
        var days = new List<AttMonthDayDto>();
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            var holiday = calendar.Contains(day);
            var absent = away.Contains(day);
            var working = day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && !holiday && !absent && !rules.IsWaiver;
            _ = rows.TryGetValue(day, out var sheet);
            days.Add(new AttMonthDayDto
            {
                Date = AttendanceMappingHelpers.Day(day),
                Weekday = day.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)day.DayOfWeek,
                IsHoliday = holiday,
                IsWeekend = day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday,
                IsAbsent = absent,
                ScheduledMinutes = sheet?.ScheduledMinutes ?? (working ? rules.DailyContractualMinutes : 0),
                Timesheet = sheet is null ? null : views.Timesheet(sheet),
                Events = byDay.GetValueOrDefault(day, []),
                PendingCorrections = open.GetValueOrDefault(day, []),
            });
        }

        return new AttMonthlyDto
        {
            Employee = employee,
            Profile = AttendanceViews.Profile(rules),
            Year = year,
            Month = month,
            Days = days,
            Totals = Totals(rows.Values),
            TimeBank = views.Ledger(ledger),
            Closure = closure is null ? null : AttendanceViews.Closure(closure),
        };
    }
}
