// <copyright file="AttJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>The labour regimes: Switzerland (ArG, OLL 1) and Italy (D.Lgs. 66/2003).</summary>
public static class AttJurisdictions
{
    /// <summary>Switzerland.</summary>
    public const string Switzerland = "CH";

    /// <summary>Italy.</summary>
    public const string Italy = "IT";

    /// <summary>Gets the regimes.</summary>
    public static IReadOnlyList<string> All { get; } = [Switzerland, Italy];

    /// <summary>Reads the regime of a country code.</summary>
    /// <param name="country">The country.</param>
    /// <returns>The regime, Italy unless the country is Switzerland.</returns>
    public static string FromCountry(string? country) =>
        string.Equals(country, Switzerland, StringComparison.OrdinalIgnoreCase) ? Switzerland : Italy;
}
