// <copyright file="GelatoCodeGenerator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;

namespace FatturaFacile.Application.ArtisanalGelato;

/// <summary>
/// Generates deterministic-format lot and order codes (e.g. "BASE-261220-A1B2", "GO-261220-A1B2").
/// </summary>
public static class GelatoCodeGenerator
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>Generates a prefixed code with the current UTC date and 4 random alphanumeric characters.</summary>
    /// <param name="prefix">The code prefix (e.g. "BASE", "FLV", "GO").</param>
    /// <param name="utcNow">The current UTC timestamp.</param>
    /// <returns>The generated code.</returns>
    public static string Generate(string prefix, DateTime utcNow)
    {
        Span<char> suffix = stackalloc char[4];
        for (var i = 0; i < suffix.Length; i++)
        {
            suffix[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        }

        var date = utcNow.ToString("yyMMdd", CultureInfo.InvariantCulture);
        return $"{prefix}-{date}-{new string(suffix)}";
    }
}
