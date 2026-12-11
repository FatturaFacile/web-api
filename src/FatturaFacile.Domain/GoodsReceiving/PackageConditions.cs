// <copyright file="PackageConditions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// The visible condition of the packages at the dock.
/// </summary>
public static class PackageConditions
{
    /// <summary>The packages are intact.</summary>
    public const string Intact = "intact";

    /// <summary>The packages are damaged.</summary>
    public const string Damaged = "damaged";

    /// <summary>Some packages are damaged.</summary>
    public const string PartiallyDamaged = "partially_damaged";

    /// <summary>The packages are wet.</summary>
    public const string Wet = "wet";

    /// <summary>The packages were tampered with.</summary>
    public const string Tampered = "tampered";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Intact, Damaged, PartiallyDamaged, Wet, Tampered];

    /// <summary>
    /// Determines whether a value is known.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
