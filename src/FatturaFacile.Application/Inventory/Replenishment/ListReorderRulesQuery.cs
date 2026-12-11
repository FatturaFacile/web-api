// <copyright file="ListReorderRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Lists the reorder rules, oldest first (the legacy "ReplenishmentController::index").
/// </summary>
/// <param name="WarehouseId">The warehouse to keep.</param>
/// <param name="WarehouseFilterRequested">Whether a warehouse filter was sent.</param>
/// <param name="StockItemId">The item to keep.</param>
/// <param name="ItemFilterRequested">Whether an item filter was sent.</param>
public sealed record ListReorderRulesQuery(Guid? WarehouseId, bool WarehouseFilterRequested, Guid? StockItemId, bool ItemFilterRequested)
    : IQuery<IReadOnlyList<ReorderRuleDto>>;
