// <copyright file="SubmitWeekCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="SubmitWeekCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="sheets">The sheets.</param>
/// <param name="entries">The entries.</param>
/// <param name="attendance">The attendance.</param>
/// <param name="staff">The staff.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class SubmitWeekCommandHandler(TimesheetAccess access, WeeklyTimesheets sheets, IRepository<PrjTimeEntry> entries, AttendanceReconciliation attendance, TimesheetStaff staff, IMapper mapper, TimeProvider clock)
    : IRequestHandler<SubmitWeekCommand, TimesheetPeriodDto>
{
    /// <inheritdoc/>
    public Task<TimesheetPeriodDto> Handle(SubmitWeekCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimesheetPeriodDto> HandleCoreAsync(SubmitWeekCommand request, CancellationToken cancellationToken)
    {

        var me = access.Me();
        var week = IsoWeek.Parse(request.WeekIso.Value);
        var period = await sheets.OpenAsync(me, week, cancellationToken).ConfigureAwait(false);
        var found = await sheets.EntriesAsync(period.Id, cancellationToken).ConfigureAwait(false);
        var logged = found.Where(e => e.HoursWorked > 0m).ToList();
        if (logged.Count == 0)
        {
            throw TimesheetErrors.NothingToSubmit();
        }

        foreach (var projectId in logged.Select(e => e.ProjectId).Distinct())
        {
            _ = await sheets.ProjectForTimeAsync(projectId, "week_iso", cancellationToken).ConfigureAwait(false);
        }

        var comparison = await attendance.ForWeekAsync(me, week, cancellationToken).ConfigureAwait(false);
        if (comparison.HasDiscrepancy && request.AcknowledgeDiscrepancy.Value != true)
        {
            throw TimesheetErrors.DiscrepancyNotAcknowledged();
        }

        foreach (var empty in found.Where(e => e.HoursWorked <= 0m))
        {
            await sheets.DeleteAsync(empty.Id, cancellationToken).ConfigureAwait(false);
        }

        var now = clock.GetUtcNow().UtcDateTime;
        foreach (var entry in logged)
        {
            entry.Status = PrjTimesheetVocabulary.EntrySubmitted;
            entry.SubmittedAt = now;
            entry.ApprovalStatus = PrjTimesheetVocabulary.Pending;
            entry.RejectionReason = null;
            entry.RejectedBy = null;
            entry.RejectedAt = null;
            entry.PmRejectionReason = null;
            entry.PmApprovedBy = null;
            entry.PmApprovedAt = null;
            entries.Update(entry);
        }

        period.Status = PrjTimesheetVocabulary.Submitted;
        period.SubmittedAt = now;
        period.LineManagerId = await staff.LineManagerAsync(me, cancellationToken).ConfigureAwait(false);
        period.LineManagerApprovedBy = null;
        period.LineManagerApprovedAt = null;
        period.RejectedBy = null;
        period.RejectedAt = null;
        period.RejectionReason = null;
        period.AttendanceHours = comparison.Total.AttendanceHours;
        period.AttendanceDeltaHours = comparison.Total.Delta;
        period.AttendanceStatus = comparison.Total.Status;
        period.DiscrepancyNote = request.DiscrepancyNote.Value;
        await sheets.TotalAsync(period, cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimesheetPeriodDto>(period);
    }
}
