// <copyright file="GelatoChocolateTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Allowed chocolate types for ganache tempering curves.
/// </summary>
public static class GelatoChocolateTypes
{
    /// <summary>Dark chocolate.</summary>
    public const string Dark = "dark";

    /// <summary>Milk chocolate.</summary>
    public const string Milk = "milk";

    /// <summary>White chocolate.</summary>
    public const string White = "white";

    private static readonly HashSet<string> Allowed = [with(StringComparer.Ordinal), Dark, Milk, White];

    /// <summary>Determines whether the given chocolate type is valid.</summary>
    /// <param name="type">The chocolate type.</param>
    /// <returns><see langword="true"/> if valid; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(string? type) => type is not null && Allowed.Contains(type);
}
