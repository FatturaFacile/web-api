// <copyright file="DeleteCostCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Handles <see cref="DeleteCostCenterCommand"/>.</summary>
/// <param name="centers">The cost centers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCostCenterCommandHandler(IRepository<ControllingCostCenter> centers, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCostCenterCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteCostCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteCostCenterCommand request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ControllingErrors.CostCenterNotFound();
        if (await centers.AnyAsync(c => c.ParentId == center.Id, cancellationToken).ConfigureAwait(false))
        {
            throw ControllingErrors.CostCenterHasChildren();
        }

        centers.Remove(center);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
