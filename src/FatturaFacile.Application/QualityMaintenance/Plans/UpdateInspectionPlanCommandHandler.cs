// <copyright file="UpdateInspectionPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Handles <see cref="UpdateInspectionPlanCommand"/>.</summary>
/// <param name="book">The plan book.</param>
/// <param name="plans">The plans.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateInspectionPlanCommandHandler(InspectionPlanBook book, IRepository<QmcInspectionPlan> plans, IRepository<QmcInspection> inspections, IUnitOfWork unitOfWork) : IRequestHandler<UpdateInspectionPlanCommand, InspectionPlanDto>
{
    /// <inheritdoc/>
    public Task<InspectionPlanDto> Handle(UpdateInspectionPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InspectionPlanDto> HandleCoreAsync(UpdateInspectionPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var used = !string.Equals(plan.Status, QmcVocabulary.Draft, StringComparison.Ordinal)
            && (string.Equals(plan.Status, QmcVocabulary.Obsolete, StringComparison.Ordinal)
                || await inspections.AnyAsync(x => x.PlanId == plan.Id, cancellationToken).ConfigureAwait(false));
        if (used)
        {
            throw QmcErrors.PlanLocked(plan.Status);
        }

        InspectionPlanBook.Apply(plan, request);
        plans.Update(plan);
        if (request.Items.Value is { } items)
        {
            // Saved before the new rows, so that the unique characteristic codes are free again.
            await book.RemoveItemsAsync(plan.Id, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await book.AddItemsAsync(plan.Id, items, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
