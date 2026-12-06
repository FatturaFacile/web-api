// <copyright file="CpqQuoteLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Quotes;

/// <summary>
/// A line of a CPQ quote as the client sent it ("lines.*" of the Laravel "StoreCpqQuoteRequest").
/// </summary>
public sealed record CpqQuoteLineInput
{
    /// <summary>
    /// Gets the description (required, at most 200 characters).
    /// </summary>
    public Optional<string?> Description { get; init; }

    /// <summary>
    /// Gets the quantity (required, at least 0.001).
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the unit price (required, not negative).
    /// </summary>
    public Optional<decimal?> UnitPrice { get; init; }

    /// <summary>
    /// Gets the discount in percent (0 to 100).
    /// </summary>
    public Optional<decimal?> DiscountPct { get; init; }

    /// <summary>
    /// Gets the tax rate in percent (0 to 100).
    /// </summary>
    public Optional<decimal?> TaxRate { get; init; }

    /// <summary>
    /// Gets a value indicating whether the line is an optional one.
    /// </summary>
    public Optional<bool?> IsOptional { get; init; }

    /// <summary>
    /// Gets a value indicating whether the client selected the optional line.
    /// </summary>
    public Optional<bool?> IsSelected { get; init; }

    /// <summary>
    /// Gets a value indicating whether the line is a bundle.
    /// </summary>
    public Optional<bool?> IsBundle { get; init; }
}
