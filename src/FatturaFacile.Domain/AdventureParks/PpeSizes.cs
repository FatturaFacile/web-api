// <copyright file="PpeSizes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Sizes of the equipment; <see cref="Universal"/> fits the categories that have no size.
/// </summary>
public static class PpeSizes
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 15;

    /// <summary>The smallest harness.</summary>
    public const string Baby = "BABY";

    /// <summary>A child harness.</summary>
    public const string Junior = "JUNIOR";

    /// <summary>An adult harness.</summary>
    public const string Adult = "ADULT";

    /// <summary>A large harness.</summary>
    public const string Xl = "XL";

    /// <summary>No specific size.</summary>
    public const string Universal = "UNIVERSAL";

    /// <summary>Gets every size.</summary>
    public static IReadOnlyList<string> All { get; } = [Baby, Junior, Adult, Xl, Universal];
}
