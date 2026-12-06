// <copyright file="GrIrAccountingStandards.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The accounting standards of the GR/IR closing and the standard a country of the company is mapped to (Laravel
/// "config/procurement_grir.php").
/// </summary>
public static class GrIrAccountingStandards
{
    /// <summary>
    /// The Swiss Code of Obligations / Swiss GAAP FER.
    /// </summary>
    public const string SwissOr = "swiss_or";

    /// <summary>
    /// The Italian OIC standards (the fallback).
    /// </summary>
    public const string Oic = "oic";

    /// <summary>
    /// Returns the standard of a country of the company: CH and LI use the Swiss one, any other country the OIC one.
    /// </summary>
    /// <param name="country">The ISO 3166 country code, or <see langword="null"/>.</param>
    /// <returns>The standard code.</returns>
    public static string ForCountry(string? country) =>
        (country ?? string.Empty).Trim().ToUpperInvariant() switch
        {
            "CH" or "LI" => SwissOr,
            _ => Oic,
        };

    /// <summary>
    /// Returns the default accounts of a standard: the clearing account and the accrued liability account.
    /// </summary>
    /// <param name="standard">The standard code.</param>
    /// <returns>The clearing code and name and the accrued code and name.</returns>
    public static (string ClearingCode, string ClearingName, string AccruedCode, string AccruedName) DefaultAccounts(string standard) =>
        string.Equals(standard, SwissOr, StringComparison.Ordinal)
            ? ("2010", "GR/IR Clearing Account", "2300", "Passive Rechnungsabgrenzung (Kreditoren nicht fakturiert, Art. 959a OR)")
            : ("2010", "GR/IR Clearing Account", "2020", "Fatture da ricevere (OIC 19)");
}
