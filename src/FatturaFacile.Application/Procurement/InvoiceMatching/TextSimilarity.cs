// <copyright file="TextSimilarity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The "similar_text" of PHP: the percentage two texts share, found by repeatedly taking the longest common substring.
/// </summary>
public static class TextSimilarity
{
    /// <summary>
    /// Computes the similarity of two texts.
    /// </summary>
    /// <param name="first">The first text.</param>
    /// <param name="second">The second text.</param>
    /// <returns>The percentage, 0 to 100 (0 when both texts are empty).</returns>
    public static double Percent(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var total = first.Length + second.Length;
        return total == 0 ? 0d : Common(first, second) * 2d * 100d / total;
    }

    private static int Common(string first, string second)
    {
        if (first.Length == 0 || second.Length == 0)
        {
            return 0;
        }

        var (position1, position2, length) = LongestCommon(first, second);
        return length == 0
            ? 0
            : length + Common(first[..position1], second[..position2]) + Common(first[(position1 + length)..], second[(position2 + length)..]);
    }

    private static (int Position1, int Position2, int Length) LongestCommon(string first, string second)
    {
        var best = (Position1: 0, Position2: 0, Length: 0);
        for (var i = 0; i < first.Length; i++)
        {
            for (var j = 0; j < second.Length; j++)
            {
                var length = 0;
                while (i + length < first.Length && j + length < second.Length && first[i + length] == second[j + length])
                {
                    length++;
                }

                if (length > best.Length)
                {
                    best = (i, j, length);
                }
            }
        }

        return best;
    }
}
