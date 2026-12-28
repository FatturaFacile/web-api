// <copyright file="EnrolCourseParticipantCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Common.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="EnrolCourseParticipantCommand"/>.</summary>
/// <param name="courses">The course repository.</param>
/// <param name="members">The member repository.</param>
/// <param name="roster">The course roster.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EnrolCourseParticipantCommandHandler(
    IRepository<AssociationCourse> courses,
    IRepository<AssociationMember> members,
    AssociationCourseRoster roster,
    IUnitOfWork unitOfWork)
    : IRequestHandler<EnrolCourseParticipantCommand, CourseEnrolmentDto>
{
    /// <inheritdoc/>
    public Task<CourseEnrolmentDto> Handle(EnrolCourseParticipantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CourseEnrolmentDto> HandleCoreAsync(EnrolCourseParticipantCommand request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.CourseId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        var member = await members.GetByIdAsync(request.MemberId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw new ValidationException([new ValidationFailure("member_id", "The selected value does not exist.")]);
        var enrolment = await roster.EnrolAsync(course, member, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CourseListing.ToDto(enrolment);
    }
}
