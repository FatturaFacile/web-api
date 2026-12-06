// <copyright file="LetteringCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Letterings;

/// <summary>
/// The sequence of lettering codes (Laravel "JournalLetteringService"): AA, AB, ... AZ, BA, ... ZZ, then AAA and on.
/// </summary>
public static class LetteringCodes
{
    private const int Alphabet = 26;
    private const int FirstLength = 2;
    private const char FirstLetter = 'A';

    /// <summary>
    /// Writes the code of a position of the sequence.
    /// </summary>
    /// <param name="index">The zero-based position: 0 is "AA".</param>
    /// <returns>The code.</returns>
    public static string Encode(long index)
    {
        var length = FirstLength;
        while (index >= Power(length))
        {
            index -= Power(length);
            length++;
        }

        var letters = new char[length];
        for (var position = length - 1; position >= 0; position--)
        {
            letters[position] = (char)(FirstLetter + (int)(index % Alphabet));
            index /= Alphabet;
        }

        return new string(letters);
    }

    /// <summary>
    /// Reads the position of a code in the sequence.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns>The zero-based position: "AA" is 0.</returns>
    public static long Decode(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        var offset = 0L;
        for (var length = FirstLength; length < code.Length; length++)
        {
            offset += Power(length);
        }

        var value = 0L;
        foreach (var letter in code)
        {
            value = (value * Alphabet) + (letter - FirstLetter);
        }

        return offset + value;
    }

    private static long Power(int length)
    {
        var result = 1L;
        for (var step = 0; step < length; step++)
        {
            result *= Alphabet;
        }

        return result;
    }
}
