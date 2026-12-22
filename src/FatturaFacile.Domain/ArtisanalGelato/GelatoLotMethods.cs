// <copyright file="GelatoLotMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Production methods for pasteurization and churning lots.
/// </summary>
public static class GelatoLotMethods
{
    /// <summary>Direct single-stage pasteurization and churning.</summary>
    public const string Direct = "direct";

    /// <summary>Two-stage method drawing from a completed pasteurized base lot.</summary>
    public const string TwoStage = "two_stage";

    /// <summary>Gets all valid lot methods.</summary>
    public static IReadOnlyList<string> All { get; } = [Direct, TwoStage];

    /// <summary>Determines whether <paramref name="value"/> is a valid lot method.</summary>
    /// <param name="value">The lot method value.</param>
    /// <returns><see langword="true"/> if valid; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
