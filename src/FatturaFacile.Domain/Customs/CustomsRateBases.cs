// <copyright file="CustomsRateBases.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>What the rate of a tariff grid is multiplied by.</summary>
public static class CustomsRateBases
{
    /// <summary>The rate is the price.</summary>
    public const string Flat = "flat";

    /// <summary>Per kilogram of gross weight.</summary>
    public const string PerKg = "per_kg";

    /// <summary>Per cubic metre.</summary>
    public const string PerM3 = "per_m3";

    /// <summary>Gets every basis.</summary>
    public static IReadOnlyList<string> All { get; } = [Flat, PerKg, PerM3];
}
