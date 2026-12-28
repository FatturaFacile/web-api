// <copyright file="RemoveCourseSuspensionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="RemoveCourseSuspensionCommand"/>.</summary>
/// <param name="suspensions">The suspension repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveCourseSuspensionCommandHandler(
    IRepository<AssociationCourseSuspension> suspensions,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveCourseSuspensionCommand>
{
    /// <inheritdoc/>
    public Task Handle(RemoveCourseSuspensionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(RemoveCourseSuspensionCommand request, CancellationToken cancellationToken)
    {
        var row = await suspensions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Suspension not found.");
        suspensions.Remove(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
