// <copyright file="FiscalPreviewItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// One line of the preview request.
/// </summary>
public sealed record FiscalPreviewItem
{
    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the unit price.</summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal? TaxRate { get; init; }

    /// <summary>Gets the discount percentage.</summary>
    public decimal? DiscountPercentage { get; init; }

    /// <summary>Gets the natura.</summary>
    public string? Nature { get; init; }

    /// <summary>Gets whether the line is subject to withholding.</summary>
    public bool? WithholdingApplies { get; init; }

    /// <summary>Gets whether the line is subject to the fund.</summary>
    public bool? FundApplies { get; init; }
}
