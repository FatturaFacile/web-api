// <copyright file="RecordInstructorAttendanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="RecordInstructorAttendanceCommand"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="calendar">The course calendar service.</param>
/// <param name="enrolments">The course enrolment repository.</param>
/// <param name="attendances">The attendance repository.</param>
/// <param name="feeAssignments">The fee assignment repository.</param>
/// <param name="feeInstalments">The fee instalment repository.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordInstructorAttendanceCommandHandler(
    AssociationAreaTokenService areaTokens,
    AssociationCourseCalendar calendar,
    IRepository<AssociationCourseEnrolment> enrolments,
    IRepository<AssociationAttendance> attendances,
    IRepository<AssociationFeeAssignment> feeAssignments,
    IRepository<AssociationFeeInstalment> feeInstalments,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordInstructorAttendanceCommand, IReadOnlyList<AttendanceEntryResultDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AttendanceEntryResultDto>> Handle(RecordInstructorAttendanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AttendanceEntryResultDto>> HandleCoreAsync(
        RecordInstructorAttendanceCommand request,
        CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: true, cancellationToken).ConfigureAwait(false);
        var course = access.Course(request.CourseId);

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        if (request.Date > today)
        {
            throw AssociationErrors.RuleViolation("associations.attendance_future", "Cannot record attendance for a future date.");
        }

        var dayState = await calendar.GetDayStateAsync(course, request.Date, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(dayState, "lesson", StringComparison.Ordinal))
        {
            var (code, message) = string.Equals(dayState, "suspended", StringComparison.Ordinal)
                ? ("associations.attendance_suspended", "The course is suspended on this date.")
                : ("associations.attendance_no_lesson", "No lesson is scheduled on this date.");
            throw AssociationErrors.RuleViolation(code, message);
        }

        var enrolled = await enrolments.ListAsync(
            e => e.CourseId == course.Id && e.Status == AssociationCourseEnrolment.EnrolledStatus,
            cancellationToken).ConfigureAwait(false);
        var enrolledIds = enrolled.Select(e => e.MemberId).ToHashSet();

        List<AttendanceEntryResultDto> results = [];
        foreach (var entry in request.Entries)
        {
            if (!enrolledIds.Contains(entry.MemberId))
            {
                throw AssociationErrors.RuleViolation("associations.attendance_not_enrolled", "Member is not enrolled in this course.");
            }

            await RecordOneAsync(course.Id, request.Date, entry.MemberId, entry.Status, access.Self?.Id, cancellationToken).ConfigureAwait(false);
            results.Add(new AttendanceEntryResultDto(entry.MemberId, entry.Status));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return results;
    }

    private async Task RecordOneAsync(
        Guid courseId,
        DateOnly day,
        Guid memberId,
        string status,
        Guid? recordedByMemberId,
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
            };

            if (isPresent)
            {
                await ChargeAsync(attendance, courseId, memberId, day, cancellationToken).ConfigureAwait(false);
            }

            await attendances.AddAsync(attendance, cancellationToken).ConfigureAwait(false);
            return;
        }

        attendance.Status = status;
        attendance.RecordedByMemberId = recordedByMemberId;

        if (isPresent && !wasPresent)
        {
            await ChargeAsync(attendance, courseId, memberId, day, cancellationToken).ConfigureAwait(false);
        }
        else if (wasPresent && !isPresent)
        {
            await RefundAsync(attendance, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task ChargeAsync(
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
            return;
        }

        var tracked = await feeAssignments.GetByIdAsync(active[0].Id, cancellationToken).ConfigureAwait(false);
        if (tracked is null)
        {
            return;
        }

        attendance.FeeAssignmentId = tracked.Id;

        if (tracked.LessonsRemaining is > 0)
        {
            tracked.LessonsRemaining -= 1;
            return;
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
        }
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
            }
        }
    }
}
