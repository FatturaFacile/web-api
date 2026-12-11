// <copyright file="ReplenishmentSuggestionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// The replenishment situation of a reorder rule (the legacy "InventoryReplenishmentService::suggestionFor" array).
/// </summary>
/// <param name="RuleId">The rule.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Available">What the warehouse can still give of the item.</param>
/// <param name="MinStockLevel">The minimum stock level.</param>
/// <param name="ReorderPoint">The reorder point.</param>
/// <param name="MaxStockLevel">The maximum stock level.</param>
/// <param name="EconomicOrderQuantity">The economic order quantity.</param>
/// <param name="NeedsReplenishment">Whether the available stock is at or below the reorder point.</param>
/// <param name="SuggestedQuantity">The quantity to order: the economic order quantity, or what brings the stock back up to the maximum.</param>
/// <param name="PreferredSupplierId">The preferred supplier.</param>
/// <param name="LeadTimeDays">The lead time in days.</param>
public sealed record ReplenishmentSuggestionDto(
    Guid RuleId,
    Guid StockItemId,
    string Sku,
    Guid WarehouseId,
    decimal Available,
    decimal MinStockLevel,
    decimal ReorderPoint,
    decimal MaxStockLevel,
    decimal EconomicOrderQuantity,
    bool NeedsReplenishment,
    decimal SuggestedQuantity,
    Guid? PreferredSupplierId,
    int LeadTimeDays);
