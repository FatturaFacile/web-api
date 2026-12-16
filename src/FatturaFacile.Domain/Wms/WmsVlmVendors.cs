// <copyright file="WmsVlmVendors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The makers of vertical lift modules the WMS has a gateway for (Laravel "VlmVendor").
/// </summary>
public static class WmsVlmVendors
{
    /// <summary>Modula.</summary>
    public const string Modula = "modula";

    /// <summary>Kardex.</summary>
    public const string Kardex = "kardex";

    /// <summary>Haenel.</summary>
    public const string Haenel = "haenel";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Modula, Kardex, Haenel];
}
