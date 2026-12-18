// <copyright file="GetAttendanceStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="GetAttendanceStatusQuery"/>.</summary>
/// <param name="own">The employee of the caller.</param>
/// <param name="actors">The caller.</param>
/// <param name="employees">The employees.</param>
/// <param name="events">The clock events.</param>
/// <param name="details">The attendance details.</param>
/// <param name="sites">The geofence sites.</param>
/// <param name="profiles">The regime of the employees.</param>
/// <param name="settings">The company configuration.</param>
/// <param name="views">The views.</param>
/// <param name="summary">The meal vouchers and the telework quota.</param>
/// <param name="bank">The time bank.</param>
/// <param name="sheets">The timesheets.</param>
/// <param name="clock">The clock.</param>
public sealed class GetAttendanceStatusQueryHandler(
    OwnEmployee own,
    TimeActors actors,
    IRepository<Employee> employees,
    IRepository<ClockEvent> events,
    IRepository<AttClockDetail> details,
    IRepository<AttGeofenceSite> sites,
    AttendanceProfiles profiles,
    AttendanceSettings settings,
    AttendanceViews views,
    AttendanceSummary summary,
    AttendanceTimeBank bank,
    IRepository<AttTimesheet> sheets,
    TimeProvider clock) : IRequestHandler<GetAttendanceStatusQuery, AttStatusDto>
{
    /// <inheritdoc/>
    public Task<AttStatusDto> Handle(GetAttendanceStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<string> Actions(string state, bool punches) => !punches
        ? [AttendanceStatusActions.SimplifiedDailyEntry]
        : state switch
        {
            AttendanceDays.Working => [AttPunchKinds.BreakStart, AttPunchKinds.ClockOut],
            AttendanceDays.OnBreak => [AttPunchKinds.BreakEnd, AttPunchKinds.ClockOut],
            _ => [AttPunchKinds.ClockIn],
        };

    private static string Day(DateOnly value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<AttStatusDto> HandleCoreAsync(GetAttendanceStatusQuery request, CancellationToken cancellationToken)
    {
        var me = actors.RequireUserId();
        var userId = request.EmployeeId ?? me;
        await actors.EnsureCanReachAsync(userId, cancellationToken).ConfigureAwait(false);
        var employee = userId == me
            ? await own.GetAsync(cancellationToken).ConfigureAwait(false)
            : (await employees.ListAsync(e => e.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? throw HrErrors.EmployeeNotFound();
        var now = clock.GetUtcNow().UtcDateTime;
        var today = TimeClock.LocalDay(now);
        var from = TimeClock.StartOfDayUtc(today.AddDays(-2));
        var rows = await events.ListAsync(e => e.UserId == userId && e.VoidedAt == null && e.OccurredAt >= from, cancellationToken).ConfigureAwait(false);
        var figures = AttendanceDays.Walk(rows);
        var open = figures.LastOrDefault(f => f.IsOpen);
        var day = open?.Day ?? today;
        var current = open ?? figures.FirstOrDefault(f => f.Day == day);
        var state = open?.State ?? AttendanceDays.ClockedOut;
        var rules = await profiles.RulesAsync(userId, cancellationToken).ConfigureAwait(false);
        var regime = new AttRegime(rules.Jurisdiction, rules.RecordingMode, rules.GeolocationEnabled, rules.PrivacyNoticeAcknowledgedAt);
        var punches = string.Equals(regime.RecordingMode, TimeRecordingMode.Detailed, StringComparison.Ordinal);
        var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var stored = await settings.ExistsAsync(setting, cancellationToken).ConfigureAwait(false);
        var ids = current?.EventIds ?? [];
        var dayEvents = rows.Where(e => ids.Contains(e.Id)).OrderBy(e => e.OccurredAt).ThenBy(e => e.CreatedAt).ToList();
        var mode = ids.Count > 0
            ? (await details.ListAsync(d => d.ClockEventId == ids[0], cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.WorkMode
            : null;
        var active = await sites.ListAsync(s => s.IsActive, cancellationToken).ConfigureAwait(false);
        var closedWorked = current?.WorkedMinutes ?? 0;
        var live = closedWorked + (open is { IsWorking: true, IntervalStartedAt: { } since } ? AttendanceDays.Minutes(since, now) : 0);
        var required = AttendanceDays.RequiredBreakMinutes(regime.Jurisdiction, live);
        var breaks = current?.BreakMinutes ?? 0;
        var ledger = await bank.PeekAsync(userId, cancellationToken).ConfigureAwait(false);
        var sheet = (await sheets.ListAsync(s => s.UserId == userId && s.WorkDate == day, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return new AttStatusDto
        {
            Employee = new AttEmployeeDto { Id = employee.Id, EmployeeNumber = employee.EmployeeNumber, FullName = employee.FullName, DepartmentId = employee.DepartmentId },
            Profile = AttendanceViews.Profile(rules),
            Settings = views.Setting(setting, !stored),
            State = state,
            WorkMode = open is null ? null : mode,
            WorkDate = Day(day),
            ShiftStartedAt = open is null || current?.FirstInAt is not { } first ? null : TimeClock.FormatUtc(first),
            CurrentIntervalStartedAt = open?.IntervalStartedAt is { } started ? TimeClock.FormatUtc(started) : null,
            ClosedWorkedMinutes = closedWorked,
            LiveWorkedMinutes = live,
            BreakMinutes = breaks,
            RequiredBreakMinutes = required,
            RemainingBreakMinutes = Math.Max(0, required - breaks),
            AllowedActions = Actions(state, punches),
            SimplifiedEntry = !punches,
            Events = [.. dayEvents.Select(views.Event)],
            Sites = [.. active.OrderBy(s => s.Name, StringComparer.Ordinal).Select(views.Site)],
            Timesheet = sheet is null ? null : views.Timesheet(sheet),
            TimeBank = views.Ledger(ledger),
            MealVouchersMonth = await summary.MealVouchersThisMonthAsync(userId, cancellationToken).ConfigureAwait(false),
            Telework = summary.Telework(rules, ledger),
            ServerTime = TimeClock.FormatUtc(now),
            Timezone = TimeClock.ZoneId,
        };
    }
}
