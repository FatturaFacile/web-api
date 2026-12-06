// <copyright file="PurchaseOrderLineTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The priced terms of a purchase order line: units of measure, discounts, price, tax and the three computed amounts.
/// </summary>
public sealed record PurchaseOrderLineTerms
{
    /// <summary>
    /// Gets the unit of measure the line is ordered in.
    /// </summary>
    public required string Uom { get; init; }

    /// <summary>
    /// Gets the base stock unit the order unit converts to.
    /// </summary>
    public required string BaseUom { get; init; }

    /// <summary>
    /// Gets the factor that turns one order unit into base units.
    /// </summary>
    public required decimal UomConversionFactor { get; init; }

    /// <summary>
    /// Gets the ordered quantity in base units.
    /// </summary>
    public required decimal QuantityBaseOrdered { get; init; }

    /// <summary>
    /// Gets the cascading discounts as a JSON list of percentages, or <see langword="null"/> when there are none.
    /// </summary>
    public string? DiscountCascade { get; init; }

    /// <summary>
    /// Gets the single percentage equal to the discount cascade.
    /// </summary>
    public decimal DiscountPercentEffective { get; init; }

    /// <summary>
    /// Gets the unit price after the discounts.
    /// </summary>
    public required decimal UnitPrice { get; init; }

    /// <summary>
    /// Gets the unit price before the discounts when it is known (a catalogue price or a discounted line).
    /// </summary>
    public decimal? ListUnitPrice { get; init; }

    /// <summary>
    /// Gets the weight of one unit, when known.
    /// </summary>
    public decimal? UnitWeight { get; init; }

    /// <summary>
    /// Gets the tax rate in percent.
    /// </summary>
    public required decimal TaxRate { get; init; }

    /// <summary>
    /// Gets the net amount of the line.
    /// </summary>
    public required decimal LineNetAmount { get; init; }

    /// <summary>
    /// Gets the tax amount of the line.
    /// </summary>
    public required decimal LineTaxAmount { get; init; }

    /// <summary>
    /// Gets the total amount of the line.
    /// </summary>
    public required decimal LineTotalAmount { get; init; }
}
