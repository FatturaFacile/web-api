// <copyright file="CpqSelectionModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// How the customer can choose a line of an interactive quote (Laravel "LineSelectionMode").
/// </summary>
public static class CpqSelectionModes
{
    /// <summary>The line is always in the offer.</summary>
    public const string Mandatory = "mandatory";

    /// <summary>The customer can add or drop the line.</summary>
    public const string Optional = "optional";

    /// <summary>The customer picks one line of the group.</summary>
    public const string AlternativeGroup = "alternative_group";

    /// <summary>Gets every selection mode.</summary>
    public static IReadOnlyList<string> All { get; } = [Mandatory, Optional, AlternativeGroup];

    /// <summary>
    /// Determines whether a selection mode is known.
    /// </summary>
    /// <param name="mode">The mode.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? mode) => mode is not null && All.Contains(mode, StringComparer.Ordinal);
}
