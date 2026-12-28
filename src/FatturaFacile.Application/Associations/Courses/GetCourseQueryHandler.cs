// <copyright file="GetCourseQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="GetCourseQuery"/>.</summary>
/// <param name="courses">The course repository.</param>
/// <param name="schedules">The schedule repository.</param>
/// <param name="suspensions">The suspension repository.</param>
/// <param name="instructors">The instructor repository.</param>
/// <param name="ticketTypes">The ticket type repository.</param>
/// <param name="members">The member repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="disciplines">The discipline repository.</param>
/// <param name="departments">The department repository.</param>
/// <param name="resources">The resource repository.</param>
public sealed class GetCourseQueryHandler(
    IRepository<AssociationCourse> courses,
    IRepository<AssociationCourseSchedule> schedules,
    IRepository<AssociationCourseSuspension> suspensions,
    IRepository<AssociationCourseInstructor> instructors,
    IRepository<AssociationTicketType> ticketTypes,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IRepository<AssociationDiscipline> disciplines,
    IRepository<AssociationDepartment> departments,
    IRepository<AssociationResource> resources)
    : IRequestHandler<GetCourseQuery, CourseDetailDto>
{
    /// <inheritdoc/>
    public Task<CourseDetailDto> Handle(GetCourseQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CourseScheduleDto ToSchedule(AssociationCourseSchedule schedule) => new(
        schedule.Id,
        schedule.Pattern,
        schedule.Weekday,
        schedule.OnDate,
        schedule.StartsAt.ToString("HH:mm", CultureInfo.InvariantCulture),
        schedule.EndsAt.ToString("HH:mm", CultureInfo.InvariantCulture),
        schedule.ResourceId);

    private async Task<IReadOnlyList<CourseInstructorDto>> InstructorsAsync(Guid courseId, CancellationToken cancellationToken)
    {
        var rows = await instructors.ListAsync(i => i.CourseId == courseId, cancellationToken).ConfigureAwait(false);
        var memberIds = rows.Select(i => i.MemberId).ToList();
        var people = await members.ListAsync(m => memberIds.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        var contactIds = people.Select(m => m.ContactId).ToList();
        var names = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);
        var byMember = people.ToDictionary(m => m.Id, m => names.GetValueOrDefault(m.ContactId));
        return [.. rows.Select(i => new CourseInstructorDto(i.Id, i.MemberId, byMember.GetValueOrDefault(i.MemberId), i.ValidFrom, i.ValidTo))];
    }

    private async Task<CourseDetailDto> HandleCoreAsync(GetCourseQuery request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        var rules = await schedules.ListAsync(s => s.CourseId == course.Id, cancellationToken).ConfigureAwait(false);
        var pauses = await suspensions.ListAsync(s => s.CourseId == course.Id, cancellationToken).ConfigureAwait(false);
        var tickets = await ticketTypes.ListAsync(t => t.CourseId == course.Id, cancellationToken).ConfigureAwait(false);
        var teaching = await InstructorsAsync(course.Id, cancellationToken).ConfigureAwait(false);
        var discipline = course.DisciplineId is { } disciplineId ? await disciplines.GetByIdAsync(disciplineId, cancellationToken).ConfigureAwait(false) : null;
        var department = course.DepartmentId is { } departmentId ? await departments.GetByIdAsync(departmentId, cancellationToken).ConfigureAwait(false) : null;
        var resource = course.ResourceId is { } resourceId ? await resources.GetByIdAsync(resourceId, cancellationToken).ConfigureAwait(false) : null;

        return new CourseDetailDto(CourseListing.ToDto(course))
        {
            Schedules = [.. rules.OrderBy(s => s.Weekday).ThenBy(s => s.OnDate).ThenBy(s => s.StartsAt).Select(ToSchedule)],
            Suspensions = [.. pauses.OrderBy(s => s.StartsOn).Select(s => new CourseSuspensionDto(s.Id, s.StartsOn, s.EndsOn, s.Reason))],
            Instructors = teaching,
            TicketTypes = [.. tickets.OrderBy(t => t.Name, StringComparer.Ordinal).Select(t => new TicketTypeDto(t.Id, t.Name, t.Price, t.Quantity, t.IsActive))],
            Discipline = discipline is null ? null : new CourseReferenceDto(discipline.Id, discipline.Name),
            Department = department is null ? null : new CourseReferenceDto(department.Id, department.Name),
            Resource = resource is null ? null : new CourseReferenceDto(resource.Id, resource.Name),
        };
    }
}
