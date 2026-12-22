// <copyright file="GelatoSoluteClasses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Dissolved sugar and polyol classes used in the Norrish water activity equation for ganache.
/// </summary>
public static class GelatoSoluteClasses
{
    /// <summary>No dissolved solute contribution.</summary>
    public const string None = "none";

    /// <summary>Sucrose (molar mass 342.30 g/mol, Norrish K = 6.47).</summary>
    public const string Sucrose = "sucrose";

    /// <summary>Glucose (molar mass 180.16 g/mol, Norrish K = 2.25).</summary>
    public const string Glucose = "glucose";

    /// <summary>Invert sugar (molar mass 180.16 g/mol, Norrish K = 2.20).</summary>
    public const string Invert = "invert";

    /// <summary>Sorbitol (molar mass 182.17 g/mol, Norrish K = 0.45).</summary>
    public const string Sorbitol = "sorbitol";

    /// <summary>Gets all valid solute class codes.</summary>
    public static IReadOnlyList<string> All { get; } = [None, Sucrose, Glucose, Invert, Sorbitol];

    /// <summary>Determines whether <paramref name="value"/> is a valid solute class.</summary>
    /// <param name="value">The solute class value.</param>
    /// <returns><see langword="true"/> if valid; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
