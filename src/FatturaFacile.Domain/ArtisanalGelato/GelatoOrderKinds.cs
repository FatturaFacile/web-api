// <copyright file="GelatoOrderKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Kinds of artisanal gelato and chocolaterie pre-orders.
/// </summary>
public static class GelatoOrderKinds
{
    /// <summary>Assorted praline box.</summary>
    public const string PralineBox = "praline_box";

    /// <summary>Custom gelato cake.</summary>
    public const string GelatoCake = "gelato_cake";

    /// <summary>Take-away gelato tub.</summary>
    public const string TakeawayTub = "takeaway_tub";

    /// <summary>Gets all valid order kinds.</summary>
    public static IReadOnlyList<string> All { get; } = [PralineBox, GelatoCake, TakeawayTub];

    /// <summary>Determines whether <paramref name="value"/> is a valid order kind.</summary>
    /// <param name="value">The order kind value.</param>
    /// <returns><see langword="true"/> if valid; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
