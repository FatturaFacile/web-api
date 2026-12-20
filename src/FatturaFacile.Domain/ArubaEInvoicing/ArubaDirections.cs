// <copyright file="ArubaDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The directions of an Aruba e-invoice transmission.</summary>
public static class ArubaDirections
{
    /// <summary>An invoice the company issued (the route segment "out").</summary>
    public const string Out = "out";

    /// <summary>An invoice the company received (the route segment "in").</summary>
    public const string In = "in";

    /// <summary>Gets every direction.</summary>
    public static IReadOnlyList<string> All { get; } = [Out, In];
}
