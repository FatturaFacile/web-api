// <copyright file="CpqLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// A line sent with a quote draft ("lines.*").
/// </summary>
public sealed record CpqLineInput
{
    /// <summary>Gets the identifier of the line the row replaces, which keeps its lineage.</summary>
    public Optional<Guid?> Id { get; init; }

    /// <summary>Gets the key of the section the line belongs to.</summary>
    public Optional<string?> SectionKey { get; init; }

    /// <summary>Gets the line type (required).</summary>
    public Optional<string?> LineType { get; init; }

    /// <summary>Gets the selection mode.</summary>
    public Optional<string?> SelectionMode { get; init; }

    /// <summary>Gets the alternative group (required for the alternative group mode).</summary>
    public Optional<string?> AlternativeGroup { get; init; }

    /// <summary>Gets a value indicating whether the line is selected by default.</summary>
    public Optional<bool?> IsDefaultSelected { get; init; }

    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the SKU.</summary>
    public Optional<string?> Sku { get; init; }

    /// <summary>Gets the description (required).</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the long description.</summary>
    public Optional<string?> LongDescription { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public Optional<string?> Uom { get; init; }

    /// <summary>Gets the resource role.</summary>
    public Optional<string?> ResourceRole { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the unit price.</summary>
    public Optional<decimal?> UnitPrice { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public Optional<decimal?> UnitCost { get; init; }

    /// <summary>Gets the discount in percent.</summary>
    public Optional<decimal?> DiscountPercent { get; init; }

    /// <summary>Gets the fixed discount.</summary>
    public Optional<decimal?> DiscountFixed { get; init; }

    /// <summary>Gets the volume prices.</summary>
    public Optional<IReadOnlyList<CpqTierInput>?> TierPrices { get; init; }

    /// <summary>Gets the VAT rate in percent.</summary>
    public Optional<decimal?> TaxRate { get; init; }
}
