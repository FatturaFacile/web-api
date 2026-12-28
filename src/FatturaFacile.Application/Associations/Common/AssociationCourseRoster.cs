// <copyright file="AssociationCourseRoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Who takes part in a course. Every change of the participants bumps the version of the course, so that of two
/// concurrent requests for the last free place only one is saved. Callers save the unit of work.
/// </summary>
/// <param name="courses">The course repository.</param>
/// <param name="enrolments">The enrolment repository.</param>
/// <param name="members">The member repository.</param>
/// <param name="plans">The fee plan repository.</param>
/// <param name="certificates">The certificate service.</param>
/// <param name="fees">The fee assigner.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class AssociationCourseRoster(
    IRepository<AssociationCourse> courses,
    IRepository<AssociationCourseEnrolment> enrolments,
    IRepository<AssociationMember> members,
    IRepository<AssociationFeePlan> plans,
    AssociationCertificateService certificates,
    AssociationFeeAssigner fees,
    TimeProvider timeProvider)
{
    /// <summary>Adds a person to a course, or to its waiting list.</summary>
    /// <param name="course">The tracked course.</param>
    /// <param name="member">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new enrolment.</returns>
    public Task<AssociationCourseEnrolment> EnrolAsync(AssociationCourse course, AssociationMember member, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(course);
        ArgumentNullException.ThrowIfNull(member);
        return EnrolCoreAsync(course, member, cancellationToken);
    }

    /// <summary>Withdraws a participant and gives a freed place to the first of the waiting list.</summary>
    /// <param name="course">The tracked course.</param>
    /// <param name="enrolment">The tracked enrolment, not yet withdrawn.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task WithdrawAsync(AssociationCourse course, AssociationCourseEnrolment enrolment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(course);
        ArgumentNullException.ThrowIfNull(enrolment);
        return WithdrawCoreAsync(course, enrolment, cancellationToken);
    }

    private DateOnly Today() => DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

    private async Task<AssociationCourseEnrolment> EnrolCoreAsync(AssociationCourse course, AssociationMember member, CancellationToken cancellationToken)
    {
        if (!string.Equals(course.Status, AssociationCourse.ActiveStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("associations.course_not_active", "This activity is not active.");
        }

        var participants = await enrolments.ListAsync(e => e.CourseId == course.Id, cancellationToken).ConfigureAwait(false);
        if (participants.Any(e => e.MemberId == member.Id && !string.Equals(e.Status, AssociationCourseEnrolment.WithdrawnStatus, StringComparison.Ordinal)))
        {
            throw AssociationErrors.Conflict("associations.course_already_enrolled", "The person is already enrolled.");
        }

        if (course.RequiredCertificate is { } required
            && await certificates.GetProblemAsync(member.Id, course.DisciplineId, required, Today(), cancellationToken).ConfigureAwait(false) is not null)
        {
            throw AssociationErrors.RuleViolation("associations.certificate_required", "A valid medical certificate is required.");
        }

        var enrolled = participants.Count(e => string.Equals(e.Status, AssociationCourseEnrolment.EnrolledStatus, StringComparison.Ordinal));
        var isFull = course.Capacity is { } capacity && enrolled >= capacity;
        if (!course.RegistrationsOpen && !isFull)
        {
            throw AssociationErrors.Conflict("associations.course_closed", "Registrations are closed.");
        }

        if (isFull && !course.WaitlistEnabled)
        {
            throw AssociationErrors.Conflict("associations.course_full", "No place is left.");
        }

        var enrolment = new AssociationCourseEnrolment
        {
            CourseId = course.Id,
            MemberId = member.Id,
            Status = isFull ? AssociationCourseEnrolment.WaitlistedStatus : AssociationCourseEnrolment.EnrolledStatus,
            WaitlistPosition = isFull ? (participants.Max(e => e.WaitlistPosition) ?? 0) + 1 : null,
            EnrolledOn = Today(),
        };
        await enrolments.AddAsync(enrolment, cancellationToken).ConfigureAwait(false);

        if (!isFull)
        {
            await AssignFeeAsync(course, member, cancellationToken).ConfigureAwait(false);
            if (course.AutoCloseWhenFull && course.Capacity is { } places && enrolled + 1 >= places)
            {
                course.RegistrationsOpen = false;
            }
        }

        courses.Update(course);
        return enrolment;
    }

    private async Task WithdrawCoreAsync(AssociationCourse course, AssociationCourseEnrolment enrolment, CancellationToken cancellationToken)
    {
        var hadPlace = string.Equals(enrolment.Status, AssociationCourseEnrolment.EnrolledStatus, StringComparison.Ordinal);
        enrolment.Status = AssociationCourseEnrolment.WithdrawnStatus;
        enrolment.WithdrawnOn = Today();
        enrolment.WaitlistPosition = null;
        courses.Update(course);

        if (!hadPlace)
        {
            return;
        }

        var waiting = await enrolments.ListAsync(
            e => e.CourseId == course.Id && e.Id != enrolment.Id && e.Status == AssociationCourseEnrolment.WaitlistedStatus,
            cancellationToken).ConfigureAwait(false);
        var first = waiting.OrderBy(e => e.WaitlistPosition).FirstOrDefault();
        if (first is null)
        {
            if (course.AutoCloseWhenFull)
            {
                course.RegistrationsOpen = true;
            }

            return;
        }

        var next = await enrolments.GetByIdAsync(first.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Enrolment not found.");
        next.Status = AssociationCourseEnrolment.EnrolledStatus;
        next.WaitlistPosition = null;
        var member = await members.GetByIdAsync(next.MemberId, cancellationToken).ConfigureAwait(false);
        if (member is not null)
        {
            await AssignFeeAsync(course, member, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task AssignFeeAsync(AssociationCourse course, AssociationMember member, CancellationToken cancellationToken)
    {
        if (course.FeePlanId is not { } planId || await plans.GetByIdAsync(planId, cancellationToken).ConfigureAwait(false) is not { } plan)
        {
            return;
        }

        var startsOn = Today() > course.StartsOn ? Today() : course.StartsOn;
        var endsOn = course.EndsOn ?? startsOn.AddYears(1).AddDays(-1);
        if (endsOn < startsOn)
        {
            throw AssociationErrors.RuleViolation("associations.fee_period_invalid", "The fee period ends before it starts.");
        }

        var assignment = await fees.AssignAsync(member, plan, membershipId: null, startsOn, endsOn, cancellationToken).ConfigureAwait(false);
        assignment.CourseId = course.Id;
    }
}
