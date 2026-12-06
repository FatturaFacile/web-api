// <copyright file="PriceListItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// An item of a save request ("items.*").
/// </summary>
/// <param name="ProductId">The product (required).</param>
/// <param name="Price">The unit price (required, not negative).</param>
/// <param name="MinQuantity">The minimum quantity (greater than 0), or <see langword="null"/> for 1.</param>
/// <param name="MaxQuantity">The maximum quantity (greater than 0), or <see langword="null"/>.</param>
/// <param name="DiscountCascade">The discount cascade ("10+5", at most 120 characters), or <see langword="null"/>.</param>
/// <param name="DiscountMode">"MULTIPLICATIVE" or "ADDITIVE", or <see langword="null"/> for the first.</param>
/// <param name="ValidFrom">The first day of validity, or <see langword="null"/>.</param>
/// <param name="ValidTo">The last day of validity (not before the first), or <see langword="null"/>.</param>
public sealed record PriceListItemInput(
    Guid? ProductId,
    decimal? Price,
    decimal? MinQuantity,
    decimal? MaxQuantity,
    string? DiscountCascade,
    string? DiscountMode,
    DateTime? ValidFrom,
    DateTime? ValidTo);
