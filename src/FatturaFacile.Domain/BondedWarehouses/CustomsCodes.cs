// <copyright file="CustomsCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// Format rules of the customs identifiers.
/// </summary>
public static partial class CustomsCodes
{
    [GeneratedRegex(@"\s+")]
    private static partial Regex Blanks { get; }

    [GeneratedRegex(@"\A[0-9]{2}[A-Z]{2}[A-Z0-9]{14}\z")]
    private static partial Regex Mrn { get; }

    [GeneratedRegex(@"\A[0-9]{8}([0-9]{2})?\z")]
    private static partial Regex Taric { get; }

    /// <summary>Removes the blanks of an MRN and upper-cases it.</summary>
    /// <param name="mrn">The MRN as typed.</param>
    /// <returns>The normalized MRN.</returns>
    public static string NormalizeMrn(string mrn)
    {
        ArgumentNullException.ThrowIfNull(mrn);
        return Blanks.Replace(mrn, string.Empty).ToUpperInvariant();
    }

    /// <summary>An MRN has 18 characters: year, country and 14 alphanumerics.</summary>
    /// <param name="mrn">The MRN.</param>
    /// <returns>Whether the normalized MRN is well formed.</returns>
    public static bool IsValidMrn(string mrn) => Mrn.IsMatch(NormalizeMrn(mrn));

    /// <summary>A TARIC code has 8 or 10 digits.</summary>
    /// <param name="code">The code.</param>
    /// <returns>Whether the code is well formed.</returns>
    public static bool IsValidTaric(string code) => Taric.IsMatch(code);
}
