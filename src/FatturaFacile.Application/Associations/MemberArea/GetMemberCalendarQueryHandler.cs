// <copyright file="GetMemberCalendarQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="GetMemberCalendarQuery"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="calendar">The course calendar service.</param>
/// <param name="enrolments">The course enrolment repository.</param>
/// <param name="courses">The course repository.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class GetMemberCalendarQueryHandler(
    AssociationAreaTokenService areaTokens,
    AssociationCourseCalendar calendar,
    IRepository<AssociationCourseEnrolment> enrolments,
    IRepository<AssociationCourse> courses,
    TimeProvider timeProvider)
    : IRequestHandler<GetMemberCalendarQuery, IReadOnlyList<CourseOccurrenceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CourseOccurrenceDto>> Handle(GetMemberCalendarQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CourseOccurrenceDto>> HandleCoreAsync(GetMemberCalendarQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        var member = access.Subject(request.MemberId);

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var from = request.From ?? today;
        var maxTo = from.AddMonths(6);
        var requestedTo = request.To ?? from.AddMonths(1);
        var to = requestedTo < maxTo ? requestedTo : maxTo;

        var memberEnrolments = await enrolments.ListAsync(
            e => e.MemberId == member.Id && e.Status == AssociationCourseEnrolment.EnrolledStatus,
            cancellationToken).ConfigureAwait(false);

        var courseIds = memberEnrolments.Select(e => e.CourseId).Distinct().ToHashSet();
        if (courseIds.Count == 0)
        {
            return [];
        }

        var enrolledCourses = await courses.ListAsync(c => courseIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        List<CourseOccurrenceDto> result = [];
        foreach (var course in enrolledCourses)
        {
            var occurrences = await calendar.GetOccurrencesAsync(course, from, to, cancellationToken).ConfigureAwait(false);
            result.AddRange(occurrences);
        }

        return result
            .OrderBy(o => o.Date, StringComparer.Ordinal)
            .ThenBy(o => o.StartsAt, StringComparer.Ordinal)
            .ToList();
    }
}
