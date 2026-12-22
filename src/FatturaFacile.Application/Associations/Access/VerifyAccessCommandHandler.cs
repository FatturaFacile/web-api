// <copyright file="VerifyAccessCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Access;

/// <summary>
/// Handles <see cref="VerifyAccessCommand"/>: evaluates credential, membership, fees, course schedule, medical
/// certificate, and area capacity, updates presence, and writes an immutable access log entry.
/// </summary>
/// <param name="deviceAuth">The access device authenticator.</param>
/// <param name="credentialService">The credential service.</param>
/// <param name="feeStandingService">The fee standing service.</param>
/// <param name="certificateService">The certificate service.</param>
/// <param name="courseCalendar">The course calendar.</param>
/// <param name="areas">The access area repository.</param>
/// <param name="presences">The area presence repository.</param>
/// <param name="settings">The association setting repository.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="enrolments">The course enrolment repository.</param>
/// <param name="instructors">The course instructor repository.</param>
/// <param name="courses">The course repository.</param>
/// <param name="accessLogs">The access log repository.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyAccessCommandHandler(
    AssociationAccessDeviceAuthenticator deviceAuth,
    AssociationCredentialService credentialService,
    AssociationFeeStandingService feeStandingService,
    AssociationCertificateService certificateService,
    AssociationCourseCalendar courseCalendar,
    IRepository<AssociationAccessArea> areas,
    IRepository<AssociationAreaPresence> presences,
    IRepository<AssociationSetting> settings,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationCourseEnrolment> enrolments,
    IRepository<AssociationCourseInstructor> instructors,
    IRepository<AssociationCourse> courses,
    IRepository<AssociationAccessLog> accessLogs,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyAccessCommand, VerifyAccessResultDto>
{
    private const int DefaultPresenceMaxHours = 12;

    /// <inheritdoc/>
    public Task<VerifyAccessResultDto> Handle(VerifyAccessCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsAllowedReason(string reason) =>
        string.Equals(reason, "granted", StringComparison.Ordinal)
        || string.Equals(reason, "exit_recorded", StringComparison.Ordinal);

    private async Task<VerifyAccessResultDto> HandleCoreAsync(VerifyAccessCommand request, CancellationToken cancellationToken)
    {
        var device = await deviceAuth.AuthenticateAsync(
            request.DeviceKey,
            request.DeviceSecret,
            isUnsafeMethod: true,
            cancellationToken).ConfigureAwait(false);

        var tenantId = device.TenantId ?? throw AssociationErrors.DeviceUnauthorized();
        var area = await areas.GetByIdAsync(device.AreaId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Access area not found.");

        var defaultDirection = string.Equals(device.Direction, "out", StringComparison.Ordinal) ? "out" : "in";
        var hasOverride = string.Equals(request.Direction, "in", StringComparison.Ordinal)
            || string.Equals(request.Direction, "out", StringComparison.Ordinal);
        var direction = hasOverride ? request.Direction! : defaultDirection;

        var now = timeProvider.GetUtcNow().UtcDateTime;
        await CloseStalePresencesAsync(area.Id, now, cancellationToken).ConfigureAwait(false);

        var (credential, reason) = await credentialService.ResolveAsync(request.Credential, tenantId, cancellationToken).ConfigureAwait(false);
        var memberId = credential?.MemberId;

        if (reason is null && memberId is { } resolvedMemberId)
        {
            reason = string.Equals(direction, "out", StringComparison.Ordinal)
                ? await LeaveAsync(area.Id, resolvedMemberId, now, cancellationToken).ConfigureAwait(false)
                : await EnterAsync(area, resolvedMemberId, now, cancellationToken).ConfigureAwait(false);
        }

        reason ??= "unknown_credential";
        var allowed = IsAllowedReason(reason);
        var decision = allowed ? "allow" : "deny";

        var log = new AssociationAccessLog
        {
            DeviceId = device.Id,
            AreaId = area.Id,
            MemberId = memberId,
            CredentialId = credential?.Id,
            Direction = direction,
            Decision = decision,
            ReasonCode = reason,
            OccurredAt = now,
        };
        await accessLogs.AddAsync(log, cancellationToken).ConfigureAwait(false);

        device.LastSeenAt = now;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var occupancy = await presences.CountAsync(p => p.AreaId == area.Id && p.LeftAt == null, cancellationToken).ConfigureAwait(false);
        return new VerifyAccessResultDto(decision, reason, area.Code, occupancy, area.Capacity);
    }

    private async Task CloseStalePresencesAsync(Guid areaId, DateTime now, CancellationToken cancellationToken)
    {
        var settingList = await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var maxHours = settingList.Count > 0 ? settingList[0].PresenceMaxHours : DefaultPresenceMaxHours;
        var cutoff = now.AddHours(-maxHours);

        var stale = await presences.ListAsync(
            p => p.AreaId == areaId && p.LeftAt == null && p.EnteredAt < cutoff,
            cancellationToken).ConfigureAwait(false);

        foreach (var tracked in stale.Select(p => presences.GetByIdAsync(p.Id, cancellationToken)))
        {
            var entity = await tracked.ConfigureAwait(false);
            entity?.LeftAt = now;
        }
    }

    private async Task<string> LeaveAsync(Guid areaId, Guid memberId, DateTime now, CancellationToken cancellationToken)
    {
        var open = await presences.ListAsync(
            p => p.AreaId == areaId && p.MemberId == memberId && p.LeftAt == null,
            cancellationToken).ConfigureAwait(false);

        foreach (var presence in open)
        {
            var tracked = await presences.GetByIdAsync(presence.Id, cancellationToken).ConfigureAwait(false);
            tracked?.LeftAt = now;
        }

        return "exit_recorded";
    }

    private async Task<string> EnterAsync(AssociationAccessArea area, Guid memberId, DateTime now, CancellationToken cancellationToken)
    {
        var problem = await GetEntryProblemAsync(area, memberId, now, cancellationToken).ConfigureAwait(false);
        if (problem is not null)
        {
            return problem;
        }

        var isInside = await presences.AnyAsync(
            p => p.AreaId == area.Id && p.MemberId == memberId && p.LeftAt == null,
            cancellationToken).ConfigureAwait(false);

        if (isInside)
        {
            return "granted";
        }

        if (area.Capacity is not null)
        {
            var occupancy = await presences.CountAsync(p => p.AreaId == area.Id && p.LeftAt == null, cancellationToken).ConfigureAwait(false);
            if (occupancy >= area.Capacity.Value)
            {
                return "area_full";
            }
        }

        await presences.AddAsync(
            new AssociationAreaPresence
            {
                AreaId = area.Id,
                MemberId = memberId,
                EnteredAt = now,
            },
            cancellationToken).ConfigureAwait(false);

        return "granted";
    }

    private async Task<string?> GetEntryProblemAsync(AssociationAccessArea area, Guid memberId, DateTime now, CancellationToken cancellationToken)
    {
        if (!area.IsActive)
        {
            return "area_disabled";
        }

        var today = DateOnly.FromDateTime(now);
        var memberMemberships = await memberships.ListAsync(m => m.MemberId == memberId, cancellationToken).ConfigureAwait(false);
        var hasCurrent = memberMemberships.Any(m => m.IsCurrentOn(today));
        if (!hasCurrent)
        {
            return memberMemberships.Count > 0 ? "membership_inactive" : "membership_missing";
        }

        if (area.CheckFee)
        {
            var standing = await feeStandingService.GetStandingAsync(memberId, cancellationToken: cancellationToken).ConfigureAwait(false);
            if (string.Equals(standing, AssociationFeeStandingService.Overdue, StringComparison.Ordinal))
            {
                return "fee_overdue";
            }
        }

        AssociationCourse? activeCourse = null;
        if (area.CheckCourse)
        {
            var (course, courseReason) = await ResolveCourseNowAsync(area, memberId, now, cancellationToken).ConfigureAwait(false);
            if (courseReason is not null)
            {
                return courseReason;
            }

            activeCourse = course;
        }

        if (area.CheckCertificate)
        {
            var required = activeCourse?.RequiredCertificate
                ?? area.RequiredCertificate
                ?? AssociationMedicalCertificate.NonCompetitiveKind;

            return await certificateService.GetProblemAsync(
                memberId,
                activeCourse?.DisciplineId,
                required,
                today,
                cancellationToken).ConfigureAwait(false);
        }

        return null;
    }

    private async Task<(AssociationCourse? Course, string? Reason)> ResolveCourseNowAsync(
        AssociationAccessArea area,
        Guid memberId,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var memberEnrolments = await enrolments.ListAsync(
            e => e.MemberId == memberId && e.Status == AssociationCourseEnrolment.EnrolledStatus,
            cancellationToken).ConfigureAwait(false);
        var memberInstructors = await instructors.ListAsync(i => i.MemberId == memberId, cancellationToken).ConfigureAwait(false);

        var courseIds = memberEnrolments.Select(e => e.CourseId)
            .Concat(memberInstructors.Select(i => i.CourseId))
            .Distinct()
            .ToHashSet();

        if (courseIds.Count == 0)
        {
            return (null, "no_course_now");
        }

        var areaCourses = await courses.ListAsync(
            c => courseIds.Contains(c.Id) && c.AccessAreaId == area.Id && c.Status == AssociationCourse.ActiveStatus,
            cancellationToken).ConfigureAwait(false);

        var today = DateOnly.FromDateTime(now);
        var margin = TimeSpan.FromMinutes(area.CourseMarginMinutes);
        var wasSuspended = false;

        foreach (var course in areaCourses)
        {
            var occurrences = await courseCalendar.GetOccurrencesAsync(course, today, today, cancellationToken).ConfigureAwait(false);
            foreach (var lesson in occurrences)
            {
                var startTime = TimeOnly.ParseExact(lesson.StartsAt, "HH:mm", CultureInfo.InvariantCulture);
                var endTime = TimeOnly.ParseExact(lesson.EndsAt, "HH:mm", CultureInfo.InvariantCulture);
                var opens = today.ToDateTime(startTime, DateTimeKind.Utc).Subtract(margin);
                var closes = today.ToDateTime(endTime, DateTimeKind.Utc).Add(margin);

                if (now >= opens && now <= closes)
                {
                    if (!lesson.Suspended)
                    {
                        return (course, null);
                    }

                    wasSuspended = true;
                }
            }
        }

        return (null, wasSuspended ? "course_suspended" : "no_course_now");
    }
}
