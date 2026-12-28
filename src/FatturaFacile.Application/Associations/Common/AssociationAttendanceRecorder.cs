// <copyright file="AssociationAttendanceRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Records the attendance of a lesson day. A presence takes a lesson from a package or adds a charge per attendance,
/// and undoing it gives that back. Callers save the unit of work.
/// </summary>
/// <param name="calendar">The course calendar service.</param>
/// <param name="enrolments">The course enrolment repository.</param>
/// <param name="attendances">The attendance repository.</param>
/// <param name="feeAssignments">The fee assignment repository.</param>
/// <param name="feeInstalments">The fee instalment repository.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class AssociationAttendanceRecorder(
    AssociationCourseCalendar calendar,
    IRepository<AssociationCourseEnrolment> enrolments,
    IRepository<AssociationAttendance> attendances,
    IRepository<AssociationFeeAssignment> feeAssignments,
    IRepository<AssociationFeeInstalment> feeInstalments,
    TimeProvider timeProvider)
{
    /// <summary>Records the entries of a day.</summary>
    /// <param name="course">The course.</param>
    /// <param name="day">The lesson day.</param>
    /// <param name="entries">The entries, one per member.</param>
    /// <param name="recordedByMemberId">The instructor recording, if any.</param>
    /// <param name="recordedByUserId">The user recording, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The results.</returns>
    public Task<IReadOnlyList<AttendanceEntryResultDto>> RecordAsync(
        AssociationCourse course,
        DateOnly day,
        IReadOnlyList<AttendanceEntryInput> entries,
        Guid? recordedByMemberId,
        Guid? recordedByUserId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(course);
        ArgumentNullException.ThrowIfNull(entries);
        return RecordCoreAsync(course, day, entries, recordedByMemberId, recordedByUserId, cancellationToken);
    }

    private async Task<IReadOnlyList<AttendanceEntryResultDto>> RecordCoreAsync(
        AssociationCourse course,
        DateOnly day,
        IReadOnlyList<AttendanceEntryInput> entries,
        Guid? recordedByMemberId,
        Guid? recordedByUserId,
        CancellationToken cancellationToken)
    {
        if (day > DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))
        {
            throw AssociationErrors.RuleViolation("associations.attendance_future", "Cannot record attendance for a future date.");
        }

        var dayState = await calendar.GetDayStateAsync(course, day, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(dayState, "lesson", StringComparison.Ordinal))
        {
            var (code, message) = string.Equals(dayState, "suspended", StringComparison.Ordinal)
                ? ("associations.attendance_suspended", "Lessons are suspended on this date.")
                : ("associations.attendance_no_lesson", "No lesson is scheduled on this date.");
            throw AssociationErrors.RuleViolation(code, message);
        }

        var enrolled = await enrolments.ListAsync(
            e => e.CourseId == course.Id && e.Status == AssociationCourseEnrolment.EnrolledStatus,
            cancellationToken).ConfigureAwait(false);
        var enrolledIds = enrolled.Select(e => e.MemberId).ToHashSet();

        List<AttendanceEntryResultDto> results = [];
        foreach (var entry in entries)
        {
            if (!enrolledIds.Contains(entry.MemberId))
            {
                throw AssociationErrors.RuleViolation("associations.attendance_not_enrolled", "The member is not enrolled.");
            }

            var exhausted = await RecordOneAsync(course.Id, day, entry.MemberId, entry.Status, recordedByMemberId, recordedByUserId, cancellationToken).ConfigureAwait(false);
            results.Add(new AttendanceEntryResultDto(entry.MemberId, entry.Status, exhausted));
        }

        return results;
    }

    private async Task<bool> RecordOneAsync(
        Guid courseId,
        DateOnly day,
        Guid memberId,
        string status,
        Guid? recordedByMemberId,
        Guid? recordedByUserId,
        CancellationToken cancellationToken)
    {
        var existing = await attendances.ListAsync(
            a => a.CourseId == courseId && a.MemberId == memberId && a.AttendedOn == day,
            cancellationToken).ConfigureAwait(false);
        var attendance = existing.Count > 0
            ? await attendances.GetByIdAsync(existing[0].Id, cancellationToken).ConfigureAwait(false)
            : null;

        var wasPresent = attendance is not null && string.Equals(attendance.Status, AssociationAttendance.PresentStatus, StringComparison.Ordinal);
        var isPresent = string.Equals(status, AssociationAttendance.PresentStatus, StringComparison.Ordinal);

        if (attendance is null)
        {
            attendance = new AssociationAttendance
            {
                CourseId = courseId,
                MemberId = memberId,
                AttendedOn = day,
                Status = status,
                RecordedByMemberId = recordedByMemberId,
                RecordedByUserId = recordedByUserId,
            };

            var exhaustedOnCreate = isPresent && await ChargeAsync(attendance, courseId, memberId, day, cancellationToken).ConfigureAwait(false);
            await attendances.AddAsync(attendance, cancellationToken).ConfigureAwait(false);
            return exhaustedOnCreate;
        }

        attendance.Status = status;
        attendance.RecordedByMemberId = recordedByMemberId;
        attendance.RecordedByUserId = recordedByUserId;

        if (isPresent && !wasPresent)
        {
            return await ChargeAsync(attendance, courseId, memberId, day, cancellationToken).ConfigureAwait(false);
        }

        if (wasPresent && !isPresent)
        {
            await RefundAsync(attendance, cancellationToken).ConfigureAwait(false);
        }

        return false;
    }

    private async Task<bool> ChargeAsync(
        AssociationAttendance attendance,
        Guid courseId,
        Guid memberId,
        DateOnly day,
        CancellationToken cancellationToken)
    {
        var candidates = await feeAssignments.ListAsync(
            a => a.MemberId == memberId
                && a.CourseId == courseId
                && a.Status == AssociationFeeAssignment.ActiveStatus,
            cancellationToken).ConfigureAwait(false);

        var active = candidates
            .Where(a => a.LessonsRemaining is not null || a.PerAttendanceAmount is not null)
            .ToList();

        if (active.Count == 0)
        {
            return false;
        }

        var tracked = await feeAssignments.GetByIdAsync(active[0].Id, cancellationToken).ConfigureAwait(false);
        if (tracked is null)
        {
            return false;
        }

        attendance.FeeAssignmentId = tracked.Id;

        if (tracked.LessonsRemaining is > 0)
        {
            tracked.LessonsRemaining -= 1;
            return false;
        }

        if (tracked.LessonsRemaining is 0)
        {
            return true;
        }

        if (tracked.LessonsRemaining is null && tracked.PerAttendanceAmount is > 0m)
        {
            var existingInstalments = await feeInstalments.ListAsync(
                i => i.FeeAssignmentId == tracked.Id,
                cancellationToken).ConfigureAwait(false);
            var nextSeq = existingInstalments.Count == 0 ? 1 : existingInstalments.Max(i => i.Sequence) + 1;

            var instalment = new AssociationFeeInstalment
            {
                FeeAssignmentId = tracked.Id,
                Sequence = nextSeq,
                DueOn = day,
                Amount = tracked.PerAttendanceAmount.Value,
                PaidAmount = 0m,
                Status = AssociationFeeInstalment.OpenStatus,
            };
            await feeInstalments.AddAsync(instalment, cancellationToken).ConfigureAwait(false);
            attendance.FeeInstalmentId = instalment.Id;
            tracked.GrossAmount += instalment.Amount;
            tracked.NetAmount += instalment.Amount;
        }

        return false;
    }

    private async Task RefundAsync(AssociationAttendance attendance, CancellationToken cancellationToken)
    {
        if (attendance.FeeAssignmentId is not { } assignmentId)
        {
            return;
        }

        var assignment = await feeAssignments.GetByIdAsync(assignmentId, cancellationToken).ConfigureAwait(false);
        if (assignment is null)
        {
            return;
        }

        if (assignment is { LessonsRemaining: { } remaining, LessonsTotal: { } total } && remaining < total)
        {
            assignment.LessonsRemaining = remaining + 1;
        }

        if (attendance.FeeInstalmentId is { } instalmentId)
        {
            var instalment = await feeInstalments.GetByIdAsync(instalmentId, cancellationToken).ConfigureAwait(false);
            if (instalment is not null && string.Equals(instalment.Status, AssociationFeeInstalment.OpenStatus, StringComparison.Ordinal))
            {
                instalment.Status = AssociationFeeInstalment.CancelledStatus;
                assignment.GrossAmount -= instalment.Amount;
                assignment.NetAmount -= instalment.Amount;
            }

            attendance.FeeInstalmentId = null;
        }
    }
}
