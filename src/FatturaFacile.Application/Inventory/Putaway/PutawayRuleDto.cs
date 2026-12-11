// <copyright file="PutawayRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// A putaway rule (the legacy "PutawayController::rule" array).
/// </summary>
/// <param name="Id">The rule.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="StockItemId">The item the rule is limited to.</param>
/// <param name="CategoryId">The item category the rule is limited to.</param>
/// <param name="TargetZoneId">The zone the stock goes to.</param>
/// <param name="TargetBinId">The bin the stock goes to.</param>
/// <param name="BinType">The bin type the stock goes to.</param>
/// <param name="AbcClass">The ABC class the rule is limited to.</param>
/// <param name="TemperatureControl">The temperature control the rule is limited to.</param>
/// <param name="PackagingUnit">The packaging unit the rule is limited to.</param>
/// <param name="Strategy">The strategy that ranks the candidate bins.</param>
/// <param name="Priority">The priority (lower first).</param>
/// <param name="IsActive">Whether the rule directs putaway.</param>
public sealed record PutawayRuleDto(
    Guid Id,
    Guid WarehouseId,
    Guid? StockItemId,
    Guid? CategoryId,
    Guid? TargetZoneId,
    Guid? TargetBinId,
    string? BinType,
    string? AbcClass,
    string? TemperatureControl,
    string? PackagingUnit,
    string Strategy,
    int Priority,
    bool IsActive)
{
    /// <summary>
    /// Maps a rule.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The DTO.</returns>
    public static PutawayRuleDto From(PutawayRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return new PutawayRuleDto(
            rule.Id,
            rule.WarehouseId,
            rule.StockItemId,
            rule.CategoryId,
            rule.TargetZoneId,
            rule.TargetBinId,
            rule.BinType,
            rule.AbcClass,
            rule.TemperatureControl,
            rule.PackagingUnit,
            rule.Strategy,
            rule.Priority,
            rule.IsActive);
    }
}
