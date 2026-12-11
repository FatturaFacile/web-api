// <copyright file="ListReplenishmentSuggestionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Lists what the reorder rules suggest now (the legacy "ReplenishmentController::suggestions").
/// </summary>
/// <param name="WarehouseId">The warehouse to keep.</param>
/// <param name="WarehouseFilterRequested">Whether a warehouse filter was sent.</param>
/// <param name="OnlyNeeded">Whether to keep only the rules that need replenishment.</param>
public sealed record ListReplenishmentSuggestionsQuery(Guid? WarehouseId, bool WarehouseFilterRequested, bool OnlyNeeded)
    : IQuery<IReadOnlyList<ReplenishmentSuggestionDto>>;
