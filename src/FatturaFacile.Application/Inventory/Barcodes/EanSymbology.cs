// <copyright file="EanSymbology.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// EAN-13 and EAN-8: guard patterns around digits drawn with the L, G and R code sets.
/// </summary>
internal static class EanSymbology
{
    /// <summary>
    /// The number of digits before the check digit of an EAN-13.
    /// </summary>
    public const int Ean13Payload = 12;

    /// <summary>
    /// The number of digits before the check digit of an EAN-8.
    /// </summary>
    public const int Ean8Payload = 7;

    private const string StartGuard = "101";
    private const string CenterGuard = "01010";
    private const string EndGuard = "101";

    private static readonly string[] LeftOdd = ["0001101", "0011001", "0010011", "0111101", "0100011", "0110001", "0101111", "0111011", "0110111", "0001011"];
    private static readonly string[] LeftEven = ["0100111", "0110011", "0011011", "0100001", "0011101", "0111001", "0000101", "0010001", "0001001", "0010111"];
    private static readonly string[] Right = ["1110010", "1100110", "1101100", "1000010", "1011100", "1001110", "1010000", "1000100", "1001000", "1110100"];
    private static readonly string[] Parity = ["LLLLLL", "LLGLGG", "LLGGLG", "LLGGGL", "LGLLGG", "LGGLLG", "LGGGLL", "LGLGLG", "LGLGGL", "LGGLGL"];

    /// <summary>
    /// Computes the check digit of a payload (the rightmost payload digit has weight 3, then 1, 3, 1, ...).
    /// </summary>
    /// <param name="payload">The digits before the check digit.</param>
    /// <returns>The check digit.</returns>
    public static int CheckDigit(string payload)
    {
        var sum = 0;
        for (var position = 0; position < payload.Length; position++)
        {
            var digit = payload[payload.Length - 1 - position] - '0';
            sum += digit * (position % 2 == 0 ? 3 : 1);
        }

        return (10 - (sum % 10)) % 10;
    }

    /// <summary>
    /// Encodes a complete EAN-13 (thirteen digits).
    /// </summary>
    /// <param name="digits">The digits, with a correct check digit.</param>
    /// <returns>The modules, true for a bar.</returns>
    public static IReadOnlyList<bool> EncodeEan13(string digits)
    {
        var parity = Parity[digits[0] - '0'];
        var pattern = new System.Text.StringBuilder(StartGuard);
        for (var index = 1; index <= 6; index++)
        {
            var set = parity[index - 1] == 'L' ? LeftOdd : LeftEven;
            _ = pattern.Append(set[digits[index] - '0']);
        }

        _ = pattern.Append(CenterGuard);
        for (var index = 7; index <= 12; index++)
        {
            _ = pattern.Append(Right[digits[index] - '0']);
        }

        return [.. pattern.Append(EndGuard).ToString().Select(c => c == '1')];
    }

    /// <summary>
    /// Encodes a complete EAN-8 (eight digits).
    /// </summary>
    /// <param name="digits">The digits, with a correct check digit.</param>
    /// <returns>The modules, true for a bar.</returns>
    public static IReadOnlyList<bool> EncodeEan8(string digits)
    {
        var pattern = new System.Text.StringBuilder(StartGuard);
        for (var index = 0; index < 4; index++)
        {
            _ = pattern.Append(LeftOdd[digits[index] - '0']);
        }

        _ = pattern.Append(CenterGuard);
        for (var index = 4; index < 8; index++)
        {
            _ = pattern.Append(Right[digits[index] - '0']);
        }

        return [.. pattern.Append(EndGuard).ToString().Select(c => c == '1')];
    }
}
