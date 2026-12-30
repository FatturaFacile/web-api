// <copyright file="DeleteResponsibilityCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResponsibilityCenters;
using MediatR;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Handles <see cref="DeleteResponsibilityCenterCommand"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="transfers">The transfers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteResponsibilityCenterCommandHandler(
    IRepository<ResponsibilityCenter> centers,
    IRepository<InternalTransfer> transfers,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteResponsibilityCenterCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteResponsibilityCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ResponsibilityCenterErrors.CenterNotFound();
        if (await centers.AnyAsync(c => c.ParentId == id, cancellationToken).ConfigureAwait(false))
        {
            throw ResponsibilityCenterErrors.HasChildren();
        }

        if (await transfers.AnyAsync(t => t.FromCenterId == id || t.ToCenterId == id, cancellationToken).ConfigureAwait(false))
        {
            throw ResponsibilityCenterErrors.HasTransfers();
        }

        centers.Remove(center);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
