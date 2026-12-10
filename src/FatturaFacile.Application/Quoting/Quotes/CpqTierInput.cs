// <copyright file="CpqTierInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// A volume price sent with a quote line ("lines.*.tier_prices.*").
/// </summary>
public sealed record CpqTierInput
{
    /// <summary>Gets the minimum quantity (required).</summary>
    public Optional<decimal?> MinQty { get; init; }

    /// <summary>Gets the unit price (required).</summary>
    public Optional<decimal?> UnitPrice { get; init; }
}
