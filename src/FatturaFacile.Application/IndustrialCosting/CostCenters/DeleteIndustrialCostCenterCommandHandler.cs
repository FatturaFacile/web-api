// <copyright file="DeleteIndustrialCostCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>Handles <see cref="DeleteIndustrialCostCenterCommand"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="results">The run results.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteIndustrialCostCenterCommandHandler(
    IRepository<IndustrialCostCenter> centers, IRepository<CostCenterPeriodResult> results, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteIndustrialCostCenterCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteIndustrialCostCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteIndustrialCostCenterCommand request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw IndustrialCostingErrors.CenterNotFound();
        var id = center.Id;
        if (await centers.AnyAsync(c => c.ParentId == id, cancellationToken).ConfigureAwait(false))
        {
            throw IndustrialCostingErrors.HasChildren();
        }

        if (await results.AnyAsync(r => r.CostCenterId == id, cancellationToken).ConfigureAwait(false))
        {
            throw IndustrialCostingErrors.InUse();
        }

        centers.Remove(center);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
