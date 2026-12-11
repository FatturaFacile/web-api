// <copyright file="ReorderRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// A reorder rule (the legacy "ReplenishmentController::rule" array).
/// </summary>
/// <param name="Id">The rule.</param>
/// <param name="WarehouseId">The warehouse the rule watches.</param>
/// <param name="StockItemId">The item the rule watches.</param>
/// <param name="MinStockLevel">The minimum stock level.</param>
/// <param name="ReorderPoint">The reorder point.</param>
/// <param name="MaxStockLevel">The maximum stock level.</param>
/// <param name="EconomicOrderQuantity">The economic order quantity.</param>
/// <param name="LeadTimeDays">The lead time in days.</param>
/// <param name="PreferredSupplierId">The preferred supplier.</param>
/// <param name="AutoTriggerRequisition">Whether a requisition is triggered automatically.</param>
public sealed record ReorderRuleDto(
    Guid Id,
    Guid WarehouseId,
    Guid StockItemId,
    decimal MinStockLevel,
    decimal ReorderPoint,
    decimal MaxStockLevel,
    decimal EconomicOrderQuantity,
    int LeadTimeDays,
    Guid? PreferredSupplierId,
    bool AutoTriggerRequisition)
{
    /// <summary>
    /// Maps a rule.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The DTO.</returns>
    public static ReorderRuleDto From(StockReorderRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return new ReorderRuleDto(
            rule.Id,
            rule.WarehouseId,
            rule.StockItemId,
            rule.MinStockLevel,
            rule.ReorderPoint,
            rule.MaxStockLevel,
            rule.EconomicOrderQuantity,
            rule.LeadTimeDays,
            rule.PreferredSupplierId,
            rule.AutoTriggerRequisition);
    }
}
