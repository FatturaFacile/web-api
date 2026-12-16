// <copyright file="WmsShortReasons.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// Why a stop was picked short.
/// </summary>
public static class WmsShortReasons
{
    /// <summary>The goods are not in the bin.</summary>
    public const string OutOfStock = "out_of_stock";

    /// <summary>The goods are damaged.</summary>
    public const string Damaged = "damaged";

    /// <summary>The bin is not where it should be.</summary>
    public const string MissingLocation = "missing_location";

    /// <summary>Any other reason.</summary>
    public const string Other = "other";

    /// <summary>Gets every reason.</summary>
    public static IReadOnlyList<string> All { get; } = [OutOfStock, Damaged, MissingLocation, Other];
}
