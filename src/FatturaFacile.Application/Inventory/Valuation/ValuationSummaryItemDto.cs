// <copyright file="ValuationSummaryItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The value of one item in the valuation summary.
/// </summary>
/// <param name="ItemId">The item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="Method">The canonical method the item was valued with.</param>
/// <param name="Valuation">The value of the stock on hand of the item.</param>
public sealed record ValuationSummaryItemDto(Guid ItemId, string Sku, string Name, string Method, decimal Valuation);
