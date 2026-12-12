// <copyright file="ItalianBankCoordinates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The BBAN parts of an Italian IBAN and the check of its CIN, which the F24 flow carries on its own.</summary>
public static partial class ItalianBankCoordinates
{
    private static readonly int[] Odd = [1, 0, 5, 7, 9, 13, 15, 17, 19, 21, 2, 4, 18, 20, 11, 3, 6, 8, 12, 14, 16, 10, 22, 25, 24, 23];

    [GeneratedRegex(@"^IT\d{2}(?<cin>[A-Z])(?<bban>\d{10}[A-Z0-9]{12})$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Pattern { get; }

    /// <summary>Tells whether a value is an Italian IBAN.</summary>
    /// <param name="iban">The normalized IBAN.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsItalian(string iban) => Pattern.IsMatch(iban);

    /// <summary>Tells whether the CIN is the one computed from ABI, CAB and account number.</summary>
    /// <param name="iban">The normalized IBAN.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool HasValidCin(string iban)
    {
        var match = Pattern.Match(iban);
        if (!match.Success)
        {
            return false;
        }

        var bban = match.Groups["bban"].Value;
        var sum = 0;
        for (var position = 0; position < bban.Length; position++)
        {
            var character = bban[position];
            var value = char.IsAsciiDigit(character) ? character - '0' : character - 'A';
            sum += position % 2 == 0 ? Odd[value] : value;
        }

        return match.Groups["cin"].Value[0] == (char)('A' + (sum % Odd.Length));
    }
}
