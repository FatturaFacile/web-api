// <copyright file="AddCourseScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="AddCourseScheduleCommand"/>.</summary>
/// <param name="courses">The courses.</param>
/// <param name="schedules">The schedules.</param>
/// <param name="resources">The resources.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddCourseScheduleCommandHandler(
    IRepository<AssociationCourse> courses,
    IRepository<AssociationCourseSchedule> schedules,
    IRepository<AssociationResource> resources,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddCourseScheduleCommand, CourseScheduleDto>
{
    /// <inheritdoc/>
    public Task<CourseScheduleDto> Handle(AddCourseScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CourseScheduleDto> HandleCoreAsync(AddCourseScheduleCommand request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.CourseId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        if (request.ResourceId is { } resourceId && !await resources.AnyAsync(r => r.Id == resourceId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("resource_id", "The selected resource_id does not exist.");
        }

        var row = new AssociationCourseSchedule
        {
            CourseId = course.Id,
            Pattern = request.Pattern!,
            Weekday = request.Weekday,
            OnDate = request.OnDate,
            StartsAt = AddCourseScheduleCommandValidator.Parse(request.StartsAt)!.Value,
            EndsAt = AddCourseScheduleCommandValidator.Parse(request.EndsAt)!.Value,
            ResourceId = request.ResourceId,
        };
        await schedules.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CourseScheduleDto(
            row.Id,
            row.Pattern,
            row.Weekday,
            row.OnDate,
            row.StartsAt.ToString("HH:mm", CultureInfo.InvariantCulture),
            row.EndsAt.ToString("HH:mm", CultureInfo.InvariantCulture),
            row.ResourceId);
    }
}
