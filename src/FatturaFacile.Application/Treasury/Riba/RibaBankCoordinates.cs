// <copyright file="RibaBankCoordinates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// The ABI, CAB and account number of an Italian IBAN (Laravel "RibaService::bankCoordinates").
/// </summary>
/// <param name="Abi">The ABI of the bank (five digits).</param>
/// <param name="Cab">The CAB of the branch (five digits).</param>
/// <param name="Account">The account number (twelve characters).</param>
public sealed partial record RibaBankCoordinates(string Abi, string Cab, string Account)
{
    [GeneratedRegex(@"^IT\d{2}[A-Z](?<abi>\d{5})(?<cab>\d{5})(?<account>[0-9A-Z]{12})$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ItalianIban { get; }

    /// <summary>
    /// Reads the coordinates of an IBAN.
    /// </summary>
    /// <param name="iban">The IBAN, with or without spaces.</param>
    /// <returns>The coordinates, or <see langword="null"/> when the IBAN is not Italian.</returns>
    public static RibaBankCoordinates? From(string? iban)
    {
        var compact = (iban ?? string.Empty).Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        var match = ItalianIban.Match(compact);
        return match.Success
            ? new RibaBankCoordinates(match.Groups["abi"].Value, match.Groups["cab"].Value, match.Groups["account"].Value)
            : null;
    }
}
