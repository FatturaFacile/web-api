// <copyright file="AssignCourseInstructorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="AssignCourseInstructorCommand"/>.</summary>
/// <param name="courses">The courses.</param>
/// <param name="instructors">The instructors.</param>
/// <param name="members">The members.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignCourseInstructorCommandHandler(
    IRepository<AssociationCourse> courses,
    IRepository<AssociationCourseInstructor> instructors,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignCourseInstructorCommand, CourseInstructorDto>
{
    /// <inheritdoc/>
    public Task<CourseInstructorDto> Handle(AssignCourseInstructorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CourseInstructorDto> HandleCoreAsync(AssignCourseInstructorCommand request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.CourseId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        var member = await members.GetByIdAsync(request.MemberId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField("member_id", "The selected member_id does not exist.");
        if (await instructors.AnyAsync(i => i.CourseId == course.Id && i.MemberId == member.Id, cancellationToken).ConfigureAwait(false))
        {
            throw AssociationErrors.Conflict("associations.instructor_already_assigned", "This person already teaches the course.");
        }

        var row = new AssociationCourseInstructor { CourseId = course.Id, MemberId = member.Id };
        await instructors.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(member.ContactId, cancellationToken).ConfigureAwait(false);
        return new CourseInstructorDto(row.Id, row.MemberId, contact?.DisplayName, row.ValidFrom, row.ValidTo);
    }
}
