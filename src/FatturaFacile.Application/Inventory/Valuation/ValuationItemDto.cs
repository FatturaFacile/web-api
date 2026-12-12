// <copyright file="ValuationItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The valuation settings of an item.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="Name">The name of the item.</param>
/// <param name="CategoryId">The category of the item.</param>
/// <param name="ValuationMethod">The method of the item itself, or <see langword="null"/> when it follows the category.</param>
/// <param name="CategoryMethod">The method of the category.</param>
/// <param name="EffectiveMethod">The method that applies.</param>
/// <param name="Source">Where the effective method comes from: "item", "category" or "default".</param>
/// <param name="StandardCost">The standard cost.</param>
/// <param name="MovingAverageCost">The current moving average cost.</param>
/// <param name="WeightKg">The gross weight of a unit in kilograms.</param>
/// <param name="VolumeM3">The volume of a unit in cubic metres.</param>
/// <param name="UpdatedAt">When the item was last changed.</param>
/// <param name="Revaluation">The revaluation of the stock on hand the change caused, if any.</param>
public sealed record ValuationItemDto(
    Guid Id,
    string Sku,
    string Name,
    Guid CategoryId,
    string? ValuationMethod,
    string? CategoryMethod,
    string EffectiveMethod,
    string Source,
    decimal StandardCost,
    decimal MovingAverageCost,
    decimal? WeightKg,
    decimal? VolumeM3,
    DateTime? UpdatedAt,
    ValuationRevaluationDto? Revaluation = null);
