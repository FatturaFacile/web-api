// <copyright file="RecordCourseAttendanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="RecordCourseAttendanceCommand"/>.</summary>
/// <param name="courses">The course repository.</param>
/// <param name="recorder">The attendance recorder.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordCourseAttendanceCommandHandler(
    IRepository<AssociationCourse> courses,
    AssociationAttendanceRecorder recorder,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordCourseAttendanceCommand, IReadOnlyList<AttendanceEntryResultDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AttendanceEntryResultDto>> Handle(RecordCourseAttendanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AttendanceEntryResultDto>> HandleCoreAsync(RecordCourseAttendanceCommand request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        var results = await recorder.RecordAsync(course, request.Date!.Value, request.Entries!, recordedByMemberId: null, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return results;
    }
}
