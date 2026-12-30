// <copyright file="AddCourseSuspensionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="AddCourseSuspensionCommand"/>.</summary>
/// <param name="courses">The courses.</param>
/// <param name="suspensions">The suspensions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddCourseSuspensionCommandHandler(
    IRepository<AssociationCourse> courses,
    IRepository<AssociationCourseSuspension> suspensions,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddCourseSuspensionCommand, CourseSuspensionDto>
{
    /// <inheritdoc/>
    public Task<CourseSuspensionDto> Handle(AddCourseSuspensionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CourseSuspensionDto> HandleCoreAsync(AddCourseSuspensionCommand request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.CourseId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        var row = new AssociationCourseSuspension { CourseId = course.Id, StartsOn = request.StartsOn!.Value, EndsOn = request.EndsOn!.Value, Reason = request.Reason };
        await suspensions.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CourseSuspensionDto(row.Id, row.StartsOn, row.EndsOn, row.Reason);
    }
}
