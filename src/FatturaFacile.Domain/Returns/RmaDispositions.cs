// <copyright file="RmaDispositions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// What is done with a received line after its inspection (Laravel "RmaLine::Dispositions").
/// </summary>
public static class RmaDispositions
{
    /// <summary>The goods go back on the shelf.</summary>
    public const string Restock = "restock";

    /// <summary>The goods are scrapped.</summary>
    public const string Scrap = "scrap";

    /// <summary>The goods are refurbished before they are sold again.</summary>
    public const string Refurbish = "refurbish";

    /// <summary>The goods go back to the supplier.</summary>
    public const string ReturnToSupplier = "return_to_supplier";

    /// <summary>Gets every disposition.</summary>
    public static IReadOnlyList<string> All { get; } = [Restock, Scrap, Refurbish, ReturnToSupplier];

    /// <summary>Gets the dispositions that put the goods in a warehouse.</summary>
    public static IReadOnlyList<string> Stocking { get; } = [Restock, ReturnToSupplier];
}
