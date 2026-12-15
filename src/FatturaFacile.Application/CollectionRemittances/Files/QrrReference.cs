// <copyright file="QrrReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>The 27 digit QR reference with its modulo 10 recursive check digit.</summary>
public static class QrrReference
{
    private const int BodyLength = 26;

    private static readonly int[] Table = [0, 9, 4, 6, 8, 2, 7, 1, 3, 5];

    /// <summary>Builds a reference from the digits of a prefix and a serial.</summary>
    /// <param name="prefix">The prefix of the mandate.</param>
    /// <param name="serial">The serial.</param>
    /// <returns>The reference.</returns>
    public static string Build(string prefix, string serial)
    {
        var digits = new string([.. (prefix + serial).Where(char.IsAsciiDigit)]);
        var body = (digits.Length > BodyLength ? digits[^BodyLength..] : digits).PadLeft(BodyLength, '0');
        return body + CheckDigit(body).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Tells whether a reference is well formed.</summary>
    /// <param name="reference">The reference.</param>
    /// <returns>Whether it is valid.</returns>
    public static bool IsValid(string? reference) =>
        reference is { Length: BodyLength + 1 } && reference.All(char.IsAsciiDigit) && CheckDigit(reference[..BodyLength]) == reference[^1] - '0';

    private static int CheckDigit(string digits)
    {
        var carry = 0;
        foreach (var digit in digits)
        {
            carry = Table[(carry + digit - '0') % 10];
        }

        return (10 - carry) % 10;
    }
}
