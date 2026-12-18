// <copyright file="GetDailyTimesheetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="GetDailyTimesheetQuery"/>: the summary of the day, its punches, its correction requests and its history.</summary>
/// <param name="directory">The employees.</param>
/// <param name="profiles">The labour rules.</param>
/// <param name="views">The views.</param>
/// <param name="sheets">The timesheets.</param>
/// <param name="events">The clock events.</param>
/// <param name="details">The attendance details.</param>
/// <param name="corrections">The correction requests.</param>
/// <param name="history">The history of the working time.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class GetDailyTimesheetQueryHandler(
    AttendanceDirectory directory,
    AttendanceProfiles profiles,
    AttendanceViews views,
    IRepository<AttTimesheet> sheets,
    IRepository<ClockEvent> events,
    IRepository<AttClockDetail> details,
    IRepository<AttCorrection> corrections,
    IRepository<TimeAuditRecord> history) : IRequestHandler<GetDailyTimesheetQuery, AttDailyDto>
{
    /// <inheritdoc/>
    public Task<AttDailyDto> Handle(GetDailyTimesheetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttDailyDto> HandleCoreAsync(GetDailyTimesheetQuery request, CancellationToken cancellationToken)
    {
        var userId = await directory.ResolveAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var employee = await directory.SummaryAsync(userId, cancellationToken).ConfigureAwait(false);
        var rules = await profiles.RulesAsync(userId, cancellationToken).ConfigureAwait(false);
        var day = request.WorkDate;
        var sheet = (await sheets.ListAsync(s => s.UserId == userId && s.WorkDate == day, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var start = TimeClock.StartOfDayUtc(day.AddDays(-1));
        var end = TimeClock.StartOfDayUtc(day.AddDays(2));
        var nearby = await events.ListAsync(e => e.UserId == userId && e.VoidedAt == null && e.OccurredAt >= start && e.OccurredAt < end, cancellationToken).ConfigureAwait(false);
        var ids = nearby.Select(e => e.Id).ToList();
        var attached = (ids.Count == 0 ? [] : await details.ListAsync(d => ids.Contains(d.ClockEventId), cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.ClockEventId);
        var punches = nearby
            .Where(e => (attached.TryGetValue(e.Id, out var d) ? d.WorkDate : TimeClock.LocalDay(e.OccurredAt)) == day)
            .OrderBy(e => e.OccurredAt).ThenBy(e => e.CreatedAt).ThenBy(e => e.Id)
            .ToList();
        var requests = (await corrections.ListAsync(c => c.UserId == userId && c.WorkDate == day, cancellationToken).ConfigureAwait(false)).OrderByDescending(c => c.CreatedAt).ToList();
        var related = punches.Select(e => e.Id).Concat(requests.Select(c => c.Id)).ToList();
        var trail = related.Count == 0
            ? []
            : (await history.ListAsync(h => h.UserId == userId && h.EntityId != null && related.Contains(h.EntityId.Value), cancellationToken).ConfigureAwait(false)).OrderByDescending(h => h.OccurredAt).ToList();
        return new AttDailyDto
        {
            WorkDate = AttendanceMappingHelpers.Day(day),
            Employee = employee,
            Profile = AttendanceViews.Profile(rules),
            Timesheet = sheet is null ? null : views.Timesheet(sheet),
            Events = [.. punches.Select(e => AttendanceViews.EventDetail(e, attached.GetValueOrDefault(e.Id)))],
            Corrections = [.. requests.Select(c => views.Correction(c, employee))],
            AuditLogs = [.. trail.Select(AttendanceViews.Audit)],
        };
    }
}
