// <copyright file="CancelLandedCostCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Cancels a draft landed cost (Laravel "LandedCostService::cancel"); the resource of the answer has no allocations, as in
/// Laravel.
/// </summary>
/// <param name="access">The landed cost access.</param>
/// <param name="costs">The landed costs.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelLandedCostCommandHandler(LandedCostAccess access, IRepository<LandedCost> costs, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelLandedCostCommand, LandedCostDto>
{
    /// <inheritdoc/>
    public Task<LandedCostDto> Handle(CancelLandedCostCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LandedCostDto> HandleCoreAsync(CancelLandedCostCommand request, CancellationToken cancellationToken)
    {
        var cost = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(cost.Status, LandedCostStatuses.Draft, StringComparison.Ordinal))
        {
            throw ProcurementErrors.RuleViolation("status", "Only a draft landed cost can be cancelled.");
        }

        cost.Cancel();
        costs.Update(cost);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return LandedCostPresenter.Map(cost, allocations: null);
    }
}
