// <copyright file="PriceListItemFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// The fields of a price list item as a request sends them: every field is absent, null or a value, so an update changes only
/// what it names. Shared by the single save and by every row of the bulk save.
/// </summary>
public sealed record PriceListItemFields
{
    /// <summary>Gets the product (required on creation).</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the unit price (required on creation, 0 to 99999999999).</summary>
    public Optional<decimal?> Price { get; init; }

    /// <summary>Gets the minimum quantity (greater than 0; null restores 1).</summary>
    public Optional<decimal?> MinQuantity { get; init; }

    /// <summary>Gets the maximum quantity (greater than 0, not below the minimum).</summary>
    public Optional<decimal?> MaxQuantity { get; init; }

    /// <summary>Gets the discount cascade ("20+5", at most 120 characters).</summary>
    public Optional<string?> DiscountCascade { get; init; }

    /// <summary>Gets the discount mode ("MULTIPLICATIVE" or "ADDITIVE"; null restores the first).</summary>
    public Optional<string?> DiscountMode { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day of validity (not before the first).</summary>
    public Optional<DateOnly?> ValidTo { get; init; }
}
