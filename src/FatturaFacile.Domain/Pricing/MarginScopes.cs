// <copyright file="MarginScopes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Pricing;

/// <summary>
/// The scopes a margin policy applies to.
/// </summary>
public static class MarginScopes
{
    /// <summary>The whole company.</summary>
    public const string Global = "GLOBAL";

    /// <summary>A product category.</summary>
    public const string Category = "CATEGORY";

    /// <summary>One product.</summary>
    public const string Product = "PRODUCT";

    /// <summary>One price list.</summary>
    public const string PriceList = "PRICE_LIST";

    /// <summary>Gets every scope.</summary>
    public static IReadOnlyList<string> All { get; } = [Global, Category, Product, PriceList];

    /// <summary>
    /// Determines whether a scope is supported.
    /// </summary>
    /// <param name="scope">The scope.</param>
    /// <returns><see langword="true"/> when supported.</returns>
    public static bool IsValid(string? scope) => scope is not null && All.Contains(scope, StringComparer.Ordinal);
}
