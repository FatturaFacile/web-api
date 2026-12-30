// <copyright file="GetCourseCalendarQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="GetCourseCalendarQuery"/>.</summary>
/// <param name="courses">The course repository.</param>
/// <param name="calendar">The course calendar.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class GetCourseCalendarQueryHandler(
    IRepository<AssociationCourse> courses,
    AssociationCourseCalendar calendar,
    TimeProvider timeProvider)
    : IRequestHandler<GetCourseCalendarQuery, IReadOnlyList<CourseOccurrenceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CourseOccurrenceDto>> Handle(GetCourseCalendarQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CourseOccurrenceDto>> HandleCoreAsync(GetCourseCalendarQuery request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        var from = request.From ?? DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var requested = request.To ?? from.AddMonths(1);
        var limit = from.AddYears(1);
        return await calendar.GetOccurrencesAsync(course, from, requested < limit ? requested : limit, cancellationToken).ConfigureAwait(false);
    }
}
