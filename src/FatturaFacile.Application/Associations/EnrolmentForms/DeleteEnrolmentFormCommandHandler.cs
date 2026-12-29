// <copyright file="DeleteEnrolmentFormCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Handles <see cref="DeleteEnrolmentFormCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="forms">The forms.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteEnrolmentFormCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationEnrolmentForm> forms,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteEnrolmentFormCommand>
{
    /// <inheritdoc/>
    public Task Handle(DeleteEnrolmentFormCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteEnrolmentFormCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var form = await forms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Enrolment form not found.");
        forms.Remove(form);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
