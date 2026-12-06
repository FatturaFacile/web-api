// <copyright file="ResolvedPriceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// The unit price of a product for a quantity on a date ("GET /api/v1/catalog/price-lists/resolve-price").
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="PriceListId">The list the price was resolved from, or <see langword="null"/> when no price applies.</param>
/// <param name="Currency">The currency of the list, or <see langword="null"/> when no price applies.</param>
/// <param name="Quantity">The quantity the price is for.</param>
/// <param name="Date">The date the price is for.</param>
/// <param name="BasePrice">The price of the matching item before discount and adjustments, or <see langword="null"/>.</param>
/// <param name="DiscountCascade">The discount cascade of the matching item.</param>
/// <param name="DiscountMode">The discount mode of the matching item.</param>
/// <param name="Price">The final unit price after discount, parent adjustments and rounding, or <see langword="null"/> when no price applies.</param>
public sealed record ResolvedPriceDto(
    Guid ProductId,
    Guid? PriceListId,
    string? Currency,
    decimal Quantity,
    DateOnly Date,
    decimal? BasePrice,
    string? DiscountCascade,
    string? DiscountMode,
    decimal? Price);
