// <copyright file="ResolvePricingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// Resolves the unit prices, discounts, promotions, rounding, margin and rule trace of a cart in real time
/// ("POST /api/v1/pricing/resolve").
/// </summary>
public sealed record ResolvePricingQuery : IQuery<ResolveResultDto>
{
    /// <summary>Gets the customer, whose special prices and price list apply (optional).</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the ISO currency (required, three characters).</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the sales channel (DEFAULT, B2B, RETAIL or ECOMMERCE; DEFAULT when missing).</summary>
    public Optional<string?> Channel { get; init; }

    /// <summary>Gets the day the prices are valid on (today when missing).</summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>Gets the lines (required, 1 to 200).</summary>
    public Optional<IReadOnlyList<ResolveLineInput>?> Lines { get; init; }
}
