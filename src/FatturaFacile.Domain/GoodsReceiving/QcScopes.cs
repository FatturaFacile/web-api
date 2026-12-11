// <copyright file="QcScopes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// The level an incoming quality-control protocol applies to.
/// </summary>
public static class QcScopes
{
    /// <summary>One stock item.</summary>
    public const string Item = "item";

    /// <summary>One stock item category.</summary>
    public const string ItemCategory = "item_category";

    /// <summary>One supplier.</summary>
    public const string Supplier = "supplier";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Item, ItemCategory, Supplier];

    /// <summary>
    /// Determines whether a value is known.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
