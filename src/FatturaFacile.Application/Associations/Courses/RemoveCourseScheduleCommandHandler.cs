// <copyright file="RemoveCourseScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="RemoveCourseScheduleCommand"/>.</summary>
/// <param name="schedules">The schedule repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveCourseScheduleCommandHandler(
    IRepository<AssociationCourseSchedule> schedules,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveCourseScheduleCommand>
{
    /// <inheritdoc/>
    public Task Handle(RemoveCourseScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(RemoveCourseScheduleCommand request, CancellationToken cancellationToken)
    {
        var row = await schedules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Schedule not found.");
        schedules.Remove(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
