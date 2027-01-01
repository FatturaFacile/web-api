// <copyright file="PreviewConsumptionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="PreviewConsumptionQuery"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="planner">The planner.</param>
public sealed class PreviewConsumptionQueryHandler(
    IRepository<ConsignmentAgreement> agreements,
    ConsumptionPlanner planner)
    : IRequestHandler<PreviewConsumptionQuery, ConsignmentConsumptionResultDto>
{
    /// <inheritdoc/>
    public Task<ConsignmentConsumptionResultDto> Handle(PreviewConsumptionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsignmentConsumptionResultDto> HandleCoreAsync(PreviewConsumptionQuery request, CancellationToken cancellationToken)
    {
        var declaration = request.Declaration;
        var agreement = await agreements.GetByIdAsync(declaration.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw ConsignmentStockErrors.AgreementNotFound();
        var plan = await planner.PlanAsync(agreement, declaration.Mode!, declaration.Lines, cancellationToken).ConfigureAwait(false);
        var alerts = await planner.AlertsAsync(agreement, plan.Allocations, plan.Lines.Select(l => l.ProductId), cancellationToken).ConfigureAwait(false);
        return new ConsignmentConsumptionResultDto
        {
            DeclarationType = string.Equals(declaration.Mode, ConsignmentVocabulary.ShelfDifferenceMode, StringComparison.Ordinal)
                ? ConsignmentVocabulary.ShelfDifferenceInventory
                : ConsignmentVocabulary.PeriodicDeclaration,
            Lines = plan.Lines,
            TotalNet = plan.Net,
            TotalGross = plan.Gross,
            ReplenishmentAlerts = alerts,
        };
    }
}
