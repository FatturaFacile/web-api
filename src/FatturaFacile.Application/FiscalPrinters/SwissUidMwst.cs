// <copyright file="SwissUidMwst.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The Swiss UID with its check digit.</summary>
public static partial class SwissUidMwst
{
    private static readonly int[] Weights = [5, 4, 3, 2, 7, 6, 5, 4];

    [GeneratedRegex(@"^CHE-(?<a>\d{3})\.(?<b>\d{3})\.(?<c>\d{3})( (?<suffix>MWST|TVA|IVA))?$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Pattern { get; }

    /// <summary>Puts a UID in the canonical "CHE-123.456.789 MWST" form.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The canonical form, or null when not valid.</returns>
    public static string? Normalize(string? value)
    {
        var match = Pattern.Match(value?.Trim().ToUpperInvariant() ?? string.Empty);
        if (!match.Success)
        {
            return null;
        }

        var digits = match.Groups["a"].Value + match.Groups["b"].Value + match.Groups["c"].Value;
        var check = 11 - (Weights.Select((weight, i) => (digits[i] - '0') * weight).Sum() % 11);
        check = check == 11 ? 0 : check;
        if (check == 10 || check != digits[8] - '0')
        {
            return null;
        }

        var suffix = match.Groups["suffix"].Success ? match.Groups["suffix"].Value : "MWST";
        return $"CHE-{match.Groups["a"].Value}.{match.Groups["b"].Value}.{match.Groups["c"].Value} {suffix}";
    }
}
