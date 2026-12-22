// <copyright file="GelatoHaccpPhases.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Thermal phases recorded in HACCP readings.
/// </summary>
public static class GelatoHaccpPhases
{
    /// <summary>Pasteurization heating phase.</summary>
    public const string Heat = "heat";

    /// <summary>Rapid cooling phase.</summary>
    public const string Cool = "cool";

    /// <summary>Maturation / aging phase at +4 °C.</summary>
    public const string Age = "age";

    /// <summary>Blast-freezing / hardening phase at -18 °C or colder.</summary>
    public const string Harden = "harden";

    /// <summary>Gets all valid HACCP phases.</summary>
    public static IReadOnlyList<string> All { get; } = [Heat, Cool, Age, Harden];

    /// <summary>Determines whether <paramref name="value"/> is a valid HACCP phase.</summary>
    /// <param name="value">The HACCP phase value.</param>
    /// <returns><see langword="true"/> if valid; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
