// <copyright file="CustomerShelfLifeRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// A shelf-life rule with the names of its customer, item and item category (the legacy "CustomerShelfLifeRuleResource").
/// </summary>
/// <param name="Id">The rule.</param>
/// <param name="CustomerId">The customer the rule applies to.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="SalesChannel">The sales channel the rule applies to.</param>
/// <param name="StockItemId">The item the rule is narrowed to.</param>
/// <param name="StockItemName">The name of the item.</param>
/// <param name="StockItemCategoryId">The item category the rule is narrowed to.</param>
/// <param name="StockItemCategoryName">The name of the item category.</param>
/// <param name="MinResidualDays">The minimum residual days.</param>
/// <param name="MinResidualPercent">The minimum residual percent.</param>
/// <param name="EnforcementMode">The enforcement mode.</param>
/// <param name="ReferenceDateType">The reference date.</param>
/// <param name="Priority">The priority.</param>
/// <param name="IsActive">Whether the rule is active.</param>
/// <param name="Notes">The notes.</param>
/// <param name="SpecificityTier">The specificity tier (1 is the most specific).</param>
/// <param name="CreatedAt">When the rule was created.</param>
/// <param name="UpdatedAt">When the rule was last changed.</param>
public sealed record CustomerShelfLifeRuleDto(
    Guid Id,
    Guid? CustomerId,
    string? CustomerName,
    string? SalesChannel,
    Guid? StockItemId,
    string? StockItemName,
    Guid? StockItemCategoryId,
    string? StockItemCategoryName,
    int? MinResidualDays,
    decimal? MinResidualPercent,
    string EnforcementMode,
    string ReferenceDateType,
    int Priority,
    bool IsActive,
    string? Notes,
    int SpecificityTier,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Maps a rule.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <param name="customerName">The name of the customer.</param>
    /// <param name="itemName">The name of the item.</param>
    /// <param name="categoryName">The name of the item category.</param>
    /// <returns>The DTO.</returns>
    public static CustomerShelfLifeRuleDto From(CustomerShelfLifeRule rule, string? customerName, string? itemName, string? categoryName)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return new CustomerShelfLifeRuleDto(
            rule.Id,
            rule.CustomerId,
            customerName,
            rule.SalesChannel,
            rule.StockItemId,
            itemName,
            rule.StockItemCategoryId,
            categoryName,
            rule.MinResidualDays,
            rule.MinResidualPercent,
            rule.EnforcementMode,
            rule.ReferenceDateType,
            rule.Priority,
            rule.IsActive,
            rule.Notes,
            rule.SpecificityTier,
            rule.CreatedAt,
            rule.UpdatedAt);
    }
}
