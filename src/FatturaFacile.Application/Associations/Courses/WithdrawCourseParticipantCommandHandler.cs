// <copyright file="WithdrawCourseParticipantCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="WithdrawCourseParticipantCommand"/>.</summary>
/// <param name="enrolments">The enrolment repository.</param>
/// <param name="courses">The course repository.</param>
/// <param name="roster">The course roster.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class WithdrawCourseParticipantCommandHandler(
    IRepository<AssociationCourseEnrolment> enrolments,
    IRepository<AssociationCourse> courses,
    AssociationCourseRoster roster,
    IUnitOfWork unitOfWork)
    : IRequestHandler<WithdrawCourseParticipantCommand, CourseEnrolmentDto>
{
    /// <inheritdoc/>
    public Task<CourseEnrolmentDto> Handle(WithdrawCourseParticipantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CourseEnrolmentDto> HandleCoreAsync(WithdrawCourseParticipantCommand request, CancellationToken cancellationToken)
    {
        var enrolment = await enrolments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Enrolment not found.");
        if (!string.Equals(enrolment.Status, AssociationCourseEnrolment.WithdrawnStatus, StringComparison.Ordinal))
        {
            var course = await courses.GetByIdAsync(enrolment.CourseId, cancellationToken).ConfigureAwait(false)
                ?? throw AssociationErrors.NotFound("Course not found.");
            await roster.WithdrawAsync(course, enrolment, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return CourseListing.ToDto(enrolment);
    }
}
