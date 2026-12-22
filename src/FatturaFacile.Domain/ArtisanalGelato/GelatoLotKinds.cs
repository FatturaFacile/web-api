// <copyright file="GelatoLotKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Kinds of pasteurization and churning lots.
/// </summary>
public static class GelatoLotKinds
{
    /// <summary>A pasteurized base mix lot.</summary>
    public const string Base = "base";

    /// <summary>A churned flavor lot.</summary>
    public const string Flavor = "flavor";

    /// <summary>Gets all valid lot kinds.</summary>
    public static IReadOnlyList<string> All { get; } = [Base, Flavor];

    /// <summary>Determines whether <paramref name="value"/> is a valid lot kind.</summary>
    /// <param name="value">The lot kind value.</param>
    /// <returns><see langword="true"/> if valid; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
