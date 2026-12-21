// <copyright file="GelatoRecipeKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Allowed balanced recipe kinds.
/// </summary>
public static class GelatoRecipeKinds
{
    private static readonly HashSet<string> Allowed =
    [
        with(StringComparer.Ordinal),
        "base_mix",
        "flavor",
        "sorbet",
        "semifreddo",
        "ganache",
        "paste",
        "variegato",
    ];

    /// <summary>Determines whether the given recipe kind is valid.</summary>
    /// <param name="kind">The recipe kind.</param>
    /// <returns><see langword="true"/> if valid; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(string? kind) => kind is not null && Allowed.Contains(kind);
}
