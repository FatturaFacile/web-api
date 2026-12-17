// <copyright file="DeleteInspectionPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Handles <see cref="DeleteInspectionPlanCommand"/>.</summary>
/// <param name="book">The plan book.</param>
/// <param name="plans">The plans.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteInspectionPlanCommandHandler(InspectionPlanBook book, IRepository<QmcInspectionPlan> plans, IRepository<QmcInspection> inspections, IUnitOfWork unitOfWork) : IRequestHandler<DeleteInspectionPlanCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteInspectionPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteInspectionPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (await inspections.AnyAsync(x => x.PlanId == plan.Id, cancellationToken).ConfigureAwait(false))
        {
            throw QmcErrors.PlanHasInspections();
        }

        await book.RemoveItemsAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        plans.Remove(plan);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
