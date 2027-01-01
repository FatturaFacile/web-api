// <copyright file="Gtin.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Normalisation of GTIN and manufacturer codes.</summary>
public static class Gtin
{
    private static readonly int[] Lengths = [8, 12, 13, 14];

    /// <summary>Runs the normalize operation.</summary>
    /// <param name="raw">The raw.</param>
    /// <returns>The result of the normalize operation.</returns>
    public static string? Normalize(string? raw)
    {
        var digits = new string([.. (raw ?? string.Empty).Where(char.IsAsciiDigit)]);
        return digits.Length is 0 or > 14 || digits.All(c => c == '0')
            ? null
            : digits.PadLeft(Lengths.First(length => digits.Length <= length), '0');
    }

    /// <summary>Runs the variants operation.</summary>
    /// <param name="raw">The raw.</param>
    /// <returns>The result of the variants operation.</returns>
    public static IReadOnlyList<string> Variants(string? raw)
    {
        var normalized = Normalize(raw);
        if (normalized is null)
        {
            return [];
        }

        var core = normalized.TrimStart('0');
        return [.. Lengths.Where(length => core.Length <= length).Select(length => core.PadLeft(length, '0')).Distinct(StringComparer.Ordinal)];
    }

    /// <summary>Runs the manufacturer key operation.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The result of the manufacturer key operation.</returns>
    public static string? ManufacturerKey(string? code)
    {
        var key = new string([.. (code ?? string.Empty).Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant)]);
        return key.Length == 0 ? null : key;
    }
}
