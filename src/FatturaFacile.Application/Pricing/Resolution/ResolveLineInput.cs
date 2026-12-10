// <copyright file="ResolveLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// A line of a price resolution request.
/// </summary>
public sealed record ResolveLineInput
{
    /// <summary>The most lines a request may carry.</summary>
    public const int MaxLines = 200;

    /// <summary>The highest quantity of a line.</summary>
    public const decimal MaxQuantity = 99_999_999m;

    /// <summary>Gets the product (required).</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the quantity (required, greater than zero, at most 99999999).</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the manual discount cascade of the line ("10+5", at most 120 characters).</summary>
    public Optional<string?> ManualDiscountCascade { get; init; }
}
