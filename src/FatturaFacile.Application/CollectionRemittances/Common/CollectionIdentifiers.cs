// <copyright file="CollectionIdentifiers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Common.Validation;

namespace FatturaFacile.Application.CollectionRemittances.Common;

/// <summary>The banking identifiers of the collections that <see cref="IbanValidator"/> does not check.</summary>
public static partial class CollectionIdentifiers
{
    [GeneratedRegex("^[A-Z]{6}[A-Z0-9]{2}([A-Z0-9]{3})?$", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex BicPattern { get; }

    [GeneratedRegex("^[A-Z]{2}[0-9]{2}[A-Z0-9]{4,31}$", RegexOptions.None, 1000)]
    private static partial Regex SepaCreditorPattern { get; }

    [GeneratedRegex("^[A-Z0-9]{3,10}$", RegexOptions.None, 1000)]
    private static partial Regex SwissCreditorPattern { get; }

    /// <summary>Tells whether a BIC is well formed.</summary>
    /// <param name="bic">The BIC, upper case.</param>
    /// <returns>Whether it is well formed.</returns>
    public static bool IsValidBic(string bic) => BicPattern.IsMatch(bic);

    /// <summary>Tells whether a SEPA creditor identifier has the right shape and check digits.</summary>
    /// <param name="identifier">The identifier, upper case without spaces.</param>
    /// <returns>Whether it is valid.</returns>
    public static bool IsValidSepaCreditorId(string identifier)
    {
        ArgumentNullException.ThrowIfNull(identifier);
        if (!SepaCreditorPattern.IsMatch(identifier))
        {
            return false;
        }

        // The business code (positions 5-7) does not take part in the check digits.
        var check = 98 - IbanValidator.ComputeMod97($"{identifier.AsSpan(7)}{identifier.AsSpan(0, 2)}00");
        return check == int.Parse(identifier.AsSpan(2, 2), System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Tells whether a Swiss creditor (LSV / BDD participant) identifier is well formed.</summary>
    /// <param name="identifier">The identifier, upper case without spaces.</param>
    /// <returns>Whether it is valid.</returns>
    public static bool IsValidSwissCreditorId(string identifier) => SwissCreditorPattern.IsMatch(identifier);

    /// <summary>Tells whether an IBAN carries a Swiss or Liechtenstein clearing number.</summary>
    /// <param name="iban">The normalized IBAN.</param>
    /// <returns>Whether it does.</returns>
    public static bool HasSwissClearing(string iban)
    {
        ArgumentNullException.ThrowIfNull(iban);
        return iban.Length == 21 && (iban.StartsWith("CH", StringComparison.Ordinal) || iban.StartsWith("LI", StringComparison.Ordinal));
    }

    /// <summary>Gets the ABI and CAB of an Italian IBAN.</summary>
    /// <param name="iban">The normalized IBAN.</param>
    /// <returns>The codes, or <see langword="null"/> for another account.</returns>
    public static (string Abi, string Cab)? AbiCab(string iban)
    {
        ArgumentNullException.ThrowIfNull(iban);
        return iban.Length == 27 && iban.StartsWith("IT", StringComparison.Ordinal) ? (iban.Substring(5, 5), iban.Substring(10, 5)) : null;
    }
}
