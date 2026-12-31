// <copyright file="AdrCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.DangerousGoods;

namespace FatturaFacile.Application.DangerousGoods.Calculation;

/// <summary>Tunnel codes, unique formula identifiers and units of measure.</summary>
public static partial class AdrCodes
{
    [GeneratedRegex(@"[\s-]+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Separators { get; }

    [GeneratedRegex("^[A-Z0-9]{16}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Ufi { get; }

    /// <summary>Normalizes a tunnel restriction code, dropping brackets and blanks.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The code of the hierarchy, or none when unknown.</returns>
    public static string? NormalizeTunnel(string? code)
    {
        var compact = code?.Replace("(", string.Empty, StringComparison.Ordinal).Replace(")", string.Empty, StringComparison.Ordinal).Replace(" ", string.Empty, StringComparison.Ordinal);
        return AdrValues.TunnelHierarchy.FirstOrDefault(c => string.Equals(c, compact, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Takes the most restrictive code of a load.</summary>
    /// <param name="codes">The codes of the lines.</param>
    /// <returns>The code, or none.</returns>
    public static string? MostRestrictiveTunnel(IEnumerable<string?> codes)
    {
        ArgumentNullException.ThrowIfNull(codes);
        var present = codes.Select(NormalizeTunnel).Where(c => c is not null).ToHashSet(StringComparer.Ordinal);
        return AdrValues.TunnelHierarchy.FirstOrDefault(present.Contains);
    }

    /// <summary>Tells whether a load with a code may pass a tunnel category.</summary>
    /// <param name="code">The restriction code of the load.</param>
    /// <param name="tunnelCategory">The tunnel category, A to E.</param>
    /// <returns>Whether it may pass.</returns>
    public static bool MayPass(string? code, string tunnelCategory)
    {
        ArgumentNullException.ThrowIfNull(tunnelCategory);
        var normalized = NormalizeTunnel(code);
        var tunnel = tunnelCategory.ToUpperInvariant();
        return normalized is null
            || string.Equals(normalized, "-", StringComparison.Ordinal)
            || !AdrValues.TunnelCategories.Contains(tunnel, StringComparer.Ordinal)
            || string.CompareOrdinal(tunnel, normalized[^1..]) < 0;
    }

    /// <summary>Normalizes a unique formula identifier to XXXX-XXXX-XXXX-XXXX.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The identifier, or none when it is not 16 alphanumeric characters.</returns>
    public static string? NormalizeUfi(string? value)
    {
        if (value is null)
        {
            return null;
        }

        var compact = Separators.Replace(value, string.Empty).ToUpperInvariant();
        return Ufi.IsMatch(compact) ? string.Join('-', compact.Chunk(4).Select(c => new string(c))) : null;
    }

    /// <summary>Converts a unit of a document line that is itself a mass or a volume.</summary>
    /// <param name="unit">The unit of measure.</param>
    /// <returns>The factor and basis, or none for a count of pieces or packages.</returns>
    public static (decimal Factor, string Basis)? ResolveUnit(string? unit) => unit?.Trim().ToUpperInvariant() switch
    {
        "KG" or "KGM" => (1m, AdrValues.Kilograms),
        "G" or "GR" or "GRM" => (0.001m, AdrValues.Kilograms),
        "T" or "TON" or "TNE" => (1000m, AdrValues.Kilograms),
        "L" or "LT" or "LTR" => (1m, AdrValues.Litres),
        "DL" => (0.1m, AdrValues.Litres),
        "CL" => (0.01m, AdrValues.Litres),
        "ML" or "MLT" => (0.001m, AdrValues.Litres),
        _ => null,
    };
}
