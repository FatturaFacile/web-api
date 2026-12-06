// <copyright file="PriceCheckLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.PriceChecks;

/// <summary>
/// A line to check against an order: sent by the caller, or read from the XML of a supplier invoice.
/// </summary>
public sealed record PriceCheckLineInput
{
    /// <summary>
    /// Gets the article code (supplier part number or internal SKU).
    /// </summary>
    public string? Code { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the quantity.
    /// </summary>
    public decimal? Quantity { get; init; }

    /// <summary>
    /// Gets the invoiced unit price.
    /// </summary>
    public decimal? UnitPrice { get; init; }
}
