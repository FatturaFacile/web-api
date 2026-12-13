// <copyright file="AicCode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.LoadUnits;

namespace FatturaFacile.Application.Wms.Scanning.Decoding;

/// <summary>
/// The Italian pharmaceutical code (AIC): nine digits, printed in Code 39 with an "A" or inside a "380" GTIN.
/// </summary>
public static class AicCode
{
    /// <summary>The number of digits.</summary>
    public const int Length = 9;

    /// <summary>The GTIN-13 prefix of pharmaceutical products.</summary>
    public const string GtinPrefix = "380";

    /// <summary>Tells whether the check digit of an AIC is right.</summary>
    /// <param name="aic">The code.</param>
    /// <returns><see langword="true"/> for a valid code.</returns>
    public static bool IsValid(string aic)
    {
        ArgumentNullException.ThrowIfNull(aic);
        if (aic.Length != Length || !aic.All(char.IsAsciiDigit))
        {
            return false;
        }

        var sum = 0;
        var weight = 2;
        for (var index = Length - 2; index >= 0; index--)
        {
            var product = (aic[index] - '0') * weight;
            sum += (product / 10) + (product % 10);
            weight = weight == 2 ? 1 : 2;
        }

        return (10 - (sum % 10)) % 10 == aic[Length - 1] - '0';
    }

    /// <summary>Reads the AIC of a pharmaceutical GTIN.</summary>
    /// <param name="gtin">A GTIN-13 or GTIN-14.</param>
    /// <returns>The AIC, or <see langword="null"/>.</returns>
    public static string? FromGtin(string gtin)
    {
        ArgumentNullException.ThrowIfNull(gtin);
        if (gtin.Length is not (13 or 14) || !gtin.All(char.IsAsciiDigit) || LoadUnitIdentifiers.CheckDigit(gtin[..^1]) != gtin[^1] - '0')
        {
            return null;
        }

        var ean = gtin.Length == 14 ? gtin[1..] : gtin;
        if ((gtin.Length == 14 && gtin[0] != '0') || !ean.StartsWith(GtinPrefix, StringComparison.Ordinal))
        {
            return null;
        }

        var aic = ean.Substring(GtinPrefix.Length, Length);
        return IsValid(aic) ? aic : null;
    }

    /// <summary>Writes the AIC as a GTIN-14.</summary>
    /// <param name="aic">The code.</param>
    /// <returns>The GTIN.</returns>
    public static string ToGtin14(string aic) => "0" + ToGtin13(aic);

    /// <summary>Gets every stored form of an AIC.</summary>
    /// <param name="aic">The code.</param>
    /// <returns>The digits, the Code 39 text and the GTINs.</returns>
    public static IReadOnlyList<string> Variants(string aic) => [aic, "A" + aic, ToGtin13(aic), ToGtin14(aic)];

    private static string ToGtin13(string aic)
    {
        var body = GtinPrefix + aic;
        return body + (char)('0' + LoadUnitIdentifiers.CheckDigit(body));
    }
}
