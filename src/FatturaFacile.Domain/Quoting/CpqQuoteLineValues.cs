// <copyright file="CpqQuoteLineValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// The commercial values of a line of an interactive quote, written together by <see cref="CpqQuoteLine.SetValues"/>.
/// </summary>
public sealed record CpqQuoteLineValues
{
    /// <summary>Gets the selection mode (see <see cref="CpqSelectionModes"/>).</summary>
    public string SelectionMode { get; init; } = CpqSelectionModes.Mandatory;

    /// <summary>Gets the alternative group.</summary>
    public string? AlternativeGroup { get; init; }

    /// <summary>Gets a value indicating whether the line is selected by default.</summary>
    public bool IsDefaultSelected { get; init; } = true;

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the SKU.</summary>
    public string? Sku { get; init; }

    /// <summary>Gets the long description.</summary>
    public string? LongDescription { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string? Uom { get; init; }

    /// <summary>Gets the resource role of a time and material service.</summary>
    public string? ResourceRole { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; } = 1m;

    /// <summary>Gets the unit price.</summary>
    public decimal UnitPrice { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public decimal UnitCost { get; init; }

    /// <summary>Gets the discount in percent.</summary>
    public decimal DiscountPercent { get; init; }

    /// <summary>Gets the fixed discount of the line.</summary>
    public decimal DiscountFixed { get; init; }

    /// <summary>Gets the price tiers as a JSON array.</summary>
    public string? TierPrices { get; init; }

    /// <summary>Gets the VAT rate in percent.</summary>
    public decimal TaxRate { get; init; }
}
