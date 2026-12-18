// <copyright file="GetApprovalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Handles <see cref="GetApprovalsQuery"/>: the pending corrections come with the original punches of their day, the anomalies are the days that
/// wait for a decision or carry a finding, and the overtime queue totals the month of every employee and says whether it can be closed.
/// </summary>
/// <param name="corrections">The correction requests.</param>
/// <param name="sheets">The timesheets.</param>
/// <param name="closures">The monthly closures.</param>
/// <param name="events">The clock events.</param>
/// <param name="details">The attendance details.</param>
/// <param name="directory">The employees.</param>
/// <param name="views">The views.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class GetApprovalsQueryHandler(
    IRepository<AttCorrection> corrections,
    IRepository<AttTimesheet> sheets,
    IRepository<AttMonthClosure> closures,
    IRepository<ClockEvent> events,
    IRepository<AttClockDetail> details,
    AttendanceDirectory directory,
    AttendanceViews views,
    IQueryExecutor executor,
    TimeProvider clock)
    : IRequestHandler<GetApprovalsQuery, AttApprovalsDto>
{
    /// <inheritdoc/>
    public Task<AttApprovalsDto> Handle(GetApprovalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool NeedsAttention(AttTimesheet sheet) =>
        string.Equals(sheet.Status, AttTimesheetStatuses.AnomalyPending, StringComparison.Ordinal)
        || (!string.Equals(sheet.ComplianceStatus, AttComplianceStatuses.Compliant, StringComparison.Ordinal) && !sheet.IsClosed);

    private static AttApprovalOvertimeDto Overtime(IGrouping<Guid, AttTimesheet> days, int pending, AttMonthClosure? closure, AttEmployeeDto? employee)
    {
        var awaiting = days.Count(d => string.Equals(d.Status, AttTimesheetStatuses.AnomalyPending, StringComparison.Ordinal));
        return new AttApprovalOvertimeDto
        {
            EmployeeId = days.Key,
            Employee = employee,
            Jurisdiction = days.First().Jurisdiction,
            WorkedMinutes = days.Sum(d => d.ActualWorkedMinutes),
            ScheduledMinutes = days.Sum(d => d.ScheduledMinutes),
            DeltaFlextimeMinutes = days.Sum(d => d.DeltaFlextimeMinutes),
            UeberstundenMinutes = days.Sum(d => d.SwissUeberstundenMinutes),
            UeberzeitMinutes = days.Sum(d => d.SwissUeberzeitMinutes),
            ItalianOvertimeMinutes = days.Sum(d => d.ItalianOvertimeMinutes),
            OvertimeMinutes = days.Sum(d => d.OvertimeMinutes),
            ApprovedOvertimeMinutes = days.Sum(d => d.ApprovedOvertimeMinutes),
            AnomalyDays = awaiting,
            PendingCorrections = pending,
            Closed = closure is not null,
            ClosureId = closure?.Id,
            CanClose = closure is null && awaiting == 0 && pending == 0,
        };
    }

    private async Task<AttApprovalsDto> HandleCoreAsync(GetApprovalsQuery request, CancellationToken cancellationToken)
    {
        var today = TimeClock.LocalDay(clock.GetUtcNow().UtcDateTime);
        var year = request.Year ?? today.Year;
        var month = request.Month ?? today.Month;
        var first = new DateOnly(year, month, 1);
        var last = first.AddMonths(1).AddDays(-1);
        var person = request.EmployeeId;
        var law = request.Jurisdiction;

        var waiting = corrections.Query().Where(c => c.Status == AttCorrectionStatuses.Pending && c.WorkDate >= first && c.WorkDate <= last);
        var monthDays = sheets.Query().Where(s => s.WorkDate >= first && s.WorkDate <= last);
        if (person is { } one)
        {
            waiting = waiting.Where(c => c.UserId == one);
            monthDays = monthDays.Where(s => s.UserId == one);
        }

        if (law is not null)
        {
            monthDays = monthDays.Where(s => s.Jurisdiction == law);
        }

        var pending = await executor.ToListAsync(waiting.OrderBy(c => c.WorkDate).ThenBy(c => c.CreatedAt), cancellationToken).ConfigureAwait(false);
        var days = await executor.ToListAsync(monthDays.OrderBy(s => s.WorkDate).ThenBy(s => s.Id), cancellationToken).ConfigureAwait(false);
        var closed = (await closures.ListAsync(c => c.Year == year && c.Month == month, cancellationToken).ConfigureAwait(false)).GroupBy(c => c.UserId).ToDictionary(g => g.Key, g => g.First());

        var originals = await OriginalsAsync(pending, first, last, cancellationToken).ConfigureAwait(false);
        List<Guid> people = [.. pending.Select(c => c.UserId).Concat(days.Select(d => d.UserId)).Distinct()];
        var summaries = await directory.SummariesAsync(people, cancellationToken).ConfigureAwait(false);
        var pendingByPerson = pending.GroupBy(c => c.UserId).ToDictionary(g => g.Key, g => g.Count());

        return new AttApprovalsDto
        {
            Year = year,
            Month = month,
            Corrections =
            [
                .. pending.Select(c => new AttApprovalCorrectionDto
                {
                    Request = views.Correction(c, summaries.GetValueOrDefault(c.UserId)),
                    OriginalEvents = originals.GetValueOrDefault((c.UserId, c.WorkDate)) ?? [],
                }),
            ],
            Anomalies = [.. days.Where(NeedsAttention).Select(s => views.Timesheet(s) with { Employee = summaries.GetValueOrDefault(s.UserId) })],
            Overtime =
            [
                .. days.GroupBy(d => d.UserId).Select(g => Overtime(g, pendingByPerson.GetValueOrDefault(g.Key), closed.GetValueOrDefault(g.Key), summaries.GetValueOrDefault(g.Key))),
            ],
        };
    }

    private async Task<Dictionary<(Guid UserId, DateOnly Day), IReadOnlyList<AttClockEventDto>>> OriginalsAsync(IReadOnlyList<AttCorrection> pending, DateOnly first, DateOnly last, CancellationToken cancellationToken)
    {
        var result = new Dictionary<(Guid, DateOnly), IReadOnlyList<AttClockEventDto>>();
        if (pending.Count == 0)
        {
            return result;
        }

        var users = pending.Select(c => c.UserId).Distinct().ToList();
        var from = TimeClock.StartOfDayUtc(first.AddDays(-1));
        var to = TimeClock.StartOfDayUtc(last.AddDays(2));
        var rows = await events.ListAsync(e => users.Contains(e.UserId) && e.VoidedAt == null && e.OccurredAt >= from && e.OccurredAt < to, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(e => e.Id).ToList();
        var detailed = (await details.ListAsync(d => ids.Contains(d.ClockEventId), cancellationToken).ConfigureAwait(false)).GroupBy(d => d.ClockEventId).ToDictionary(g => g.Key, g => g.First());
        foreach (var group in rows
            .Select(e => (Event: e, Detail: detailed.GetValueOrDefault(e.Id)))
            .GroupBy(x => (x.Event.UserId, Day: x.Detail?.WorkDate ?? TimeClock.LocalDay(x.Event.OccurredAt))))
        {
            result[group.Key] = [.. group.OrderBy(x => x.Event.OccurredAt).ThenBy(x => x.Event.Id).Select(x => AttendanceViews.EventDetail(x.Event, x.Detail))];
        }

        return result;
    }
}
