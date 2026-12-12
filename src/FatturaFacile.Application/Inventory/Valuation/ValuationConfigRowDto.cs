// <copyright file="ValuationConfigRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The valuation method of one item and where it comes from (a row of the legacy "GET valuation/config").
/// </summary>
/// <param name="ItemId">The item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="CategoryId">The category of the item.</param>
/// <param name="CategoryMethod">The method of the category, or <see langword="null"/> when it is unknown.</param>
/// <param name="ItemMethod">The method of the item itself, or <see langword="null"/> when it follows the category.</param>
/// <param name="EffectiveMethod">The method that applies.</param>
/// <param name="Source">Where the effective method comes from: "item", "category" or "default".</param>
public sealed record ValuationConfigRowDto(Guid ItemId, string Sku, Guid CategoryId, string? CategoryMethod, string? ItemMethod, string EffectiveMethod, string Source);
