// <copyright file="RemoveCourseInstructorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="RemoveCourseInstructorCommand"/>.</summary>
/// <param name="instructors">The instructor repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveCourseInstructorCommandHandler(
    IRepository<AssociationCourseInstructor> instructors,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveCourseInstructorCommand>
{
    /// <inheritdoc/>
    public Task Handle(RemoveCourseInstructorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(RemoveCourseInstructorCommand request, CancellationToken cancellationToken)
    {
        var row = await instructors.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Instructor not found.");
        instructors.Remove(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
