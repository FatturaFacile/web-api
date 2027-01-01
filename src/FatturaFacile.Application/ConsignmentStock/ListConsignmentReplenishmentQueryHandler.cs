// <copyright file="ListConsignmentReplenishmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="ListConsignmentReplenishmentQuery"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="lots">The lots.</param>
/// <param name="planner">The planner.</param>
public sealed class ListConsignmentReplenishmentQueryHandler(
    IRepository<ConsignmentAgreement> agreements,
    IRepository<ConsignmentLotPosition> lots,
    ConsumptionPlanner planner)
    : IRequestHandler<ListConsignmentReplenishmentQuery, IReadOnlyList<ConsignmentReplenishmentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ConsignmentReplenishmentDto>> Handle(ListConsignmentReplenishmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ConsignmentReplenishmentDto>> HandleCoreAsync(ListConsignmentReplenishmentQuery request, CancellationToken cancellationToken)
    {
        var wanted = request.AgreementId;
        var active = (await agreements.ListAsync(
                a => a.Status == ConsignmentVocabulary.Active && (wanted == null || a.Id == wanted),
                cancellationToken).ConfigureAwait(false))
            .Where(a => a.MinStockThreshold is not null)
            .OrderBy(a => a.AgreementNumber, StringComparer.Ordinal)
            .ToList();
        var suggestions = new List<ConsignmentReplenishmentDto>();
        foreach (var agreement in active)
        {
            var id = agreement.Id;
            var held = await lots.ListAsync(l => l.AgreementId == id, cancellationToken).ConfigureAwait(false);
            var alerts = await planner.AlertsAsync(agreement, [], held.Select(l => l.ProductId).Distinct(), cancellationToken).ConfigureAwait(false);
            suggestions.AddRange(alerts.Where(a => a.SuggestedQty > 0m));
        }

        return suggestions;
    }
}
