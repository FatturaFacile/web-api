// <copyright file="BookCourseLessonsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="BookCourseLessonsCommand"/>.</summary>
/// <param name="courses">The course repository.</param>
/// <param name="calendar">The course calendar.</param>
/// <param name="resources">The resource repository.</param>
/// <param name="bookings">The booking repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BookCourseLessonsCommandHandler(
    IRepository<AssociationCourse> courses,
    AssociationCourseCalendar calendar,
    IRepository<AssociationResource> resources,
    IRepository<AssociationResourceBooking> bookings,
    IUnitOfWork unitOfWork)
    : IRequestHandler<BookCourseLessonsCommand, BookLessonsResultDto>
{
    /// <inheritdoc/>
    public Task<BookLessonsResultDto> Handle(BookCourseLessonsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateTime Instant(string date, string time) => DateTime.SpecifyKind(
        DateOnly.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture)
            .ToDateTime(TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture)),
        DateTimeKind.Utc);

    private async Task<BookLessonsResultDto> HandleCoreAsync(BookCourseLessonsCommand request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        var lessons = await calendar.GetOccurrencesAsync(course, request.From!.Value, request.To!.Value, cancellationToken).ConfigureAwait(false);
        Dictionary<Guid, AssociationResource> booked = [];
        List<AssociationResourceBooking> added = [];
        foreach (var lesson in lessons)
        {
            if (lesson.Suspended || lesson.ResourceId is not { } resourceId)
            {
                continue;
            }

            if (!booked.TryGetValue(resourceId, out var resource))
            {
                resource = await resources.GetByIdAsync(resourceId, cancellationToken).ConfigureAwait(false)
                    ?? throw AssociationErrors.NotFound();
                booked.Add(resourceId, resource);
            }

            if (!resource.IsActive)
            {
                throw AssociationErrors.Conflict("associations.resource_inactive", "This resource cannot be booked.");
            }

            var startsAt = Instant(lesson.Date, lesson.StartsAt);
            var endsAt = Instant(lesson.Date, lesson.EndsAt);
            if (added.Exists(b => b.ResourceId == resourceId && b.StartsAt < endsAt && b.EndsAt > startsAt)
                || await bookings.AnyAsync(
                    b => b.ResourceId == resourceId && b.Status == AssociationResourceBooking.ConfirmedStatus && b.StartsAt < endsAt && b.EndsAt > startsAt,
                    cancellationToken).ConfigureAwait(false))
            {
                throw AssociationErrors.Conflict("associations.resource_already_booked", "The resource is already booked in this period.");
            }

            var booking = new AssociationResourceBooking { ResourceId = resourceId, CourseId = course.Id, Title = course.Title, StartsAt = startsAt, EndsAt = endsAt };
            added.Add(booking);
            await bookings.AddAsync(booking, cancellationToken).ConfigureAwait(false);
        }

        // Bumps the version of the resources, so that of two concurrent bookings only one is saved.
        foreach (var resource in booked.Values)
        {
            resources.Update(resource);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new BookLessonsResultDto(added.Count);
    }
}
