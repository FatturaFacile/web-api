// <copyright file="DeleteCourseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="DeleteCourseCommand"/>.</summary>
/// <param name="courses">The course repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCourseCommandHandler(
    IRepository<AssociationCourse> courses,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCourseCommand>
{
    /// <inheritdoc/>
    public Task Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var row = await courses.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        courses.Remove(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
