// <copyright file="HoldingFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>The filters of the list of positions; like in Laravel an empty one is ignored.</summary>
public sealed record HoldingFilters
{
    /// <summary>Gets the asset class.</summary>
    public string? AssetClass { get; init; }

    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the text to look for in the name and the ISIN.</summary>
    public string? Search { get; init; }
}
