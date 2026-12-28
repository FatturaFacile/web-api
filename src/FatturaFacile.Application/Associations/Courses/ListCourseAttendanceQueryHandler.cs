// <copyright file="ListCourseAttendanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="ListCourseAttendanceQuery"/>.</summary>
/// <param name="courses">The course repository.</param>
/// <param name="attendances">The attendance repository.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListCourseAttendanceQueryHandler(
    IRepository<AssociationCourse> courses,
    IRepository<AssociationAttendance> attendances,
    IGridQuery gridQuery)
    : IRequestHandler<ListCourseAttendanceQuery, GridResult<CourseAttendanceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CourseAttendanceDto>> Handle(ListCourseAttendanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CourseAttendanceDto>> HandleCoreAsync(ListCourseAttendanceQuery request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        var source = attendances.Query().Where(a => a.CourseId == course.Id);
        if (request.Date is { } date)
        {
            source = source.Where(a => a.AttendedOn == date);
        }

        return await gridQuery.ExecuteAsync(
            source.OrderByDescending(a => a.AttendedOn).ThenBy(a => a.Id),
            CourseAttendanceListing.Columns,
            request.Grid,
            page => page.Select(a => new CourseAttendanceDto(a.Id, a.CourseId, a.MemberId, a.AttendedOn, a.Status, a.FeeAssignmentId, a.FeeInstalmentId, a.RecordedByMemberId, a.RecordedByUserId)),
            cancellationToken).ConfigureAwait(false);
    }
}
