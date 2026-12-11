// <copyright file="ListReplenishmentSuggestionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Handles <see cref="ListReplenishmentSuggestionsQuery"/> (the legacy "ReplenishmentController::suggestions").
/// </summary>
/// <param name="rules">The reorder rules.</param>
/// <param name="calculator">The replenishment calculator.</param>
public sealed class ListReplenishmentSuggestionsQueryHandler(IRepository<StockReorderRule> rules, ReplenishmentCalculator calculator)
    : IRequestHandler<ListReplenishmentSuggestionsQuery, IReadOnlyList<ReplenishmentSuggestionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ReplenishmentSuggestionDto>> Handle(ListReplenishmentSuggestionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ReplenishmentSuggestionDto>> HandleCoreAsync(ListReplenishmentSuggestionsQuery request, CancellationToken cancellationToken)
    {
        var warehouseId = request.WarehouseId ?? Guid.Empty;
        var found = await rules
            .ListAsync(r => !request.WarehouseFilterRequested || r.WarehouseId == warehouseId, cancellationToken)
            .ConfigureAwait(false);
        var suggestions = new List<ReplenishmentSuggestionDto>();
        foreach (var rule in found.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id))
        {
            var suggestion = await calculator.SuggestionForAsync(rule, cancellationToken).ConfigureAwait(false);
            if (suggestion is not null && (!request.OnlyNeeded || suggestion.NeedsReplenishment))
            {
                suggestions.Add(suggestion);
            }
        }

        return suggestions;
    }
}
