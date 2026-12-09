// <copyright file="SimilarText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// The "similar_text" measure of PHP, which the name similarity of the reconciliation is defined by: the length of the longest common
/// substring plus, recursively, that of the parts left and right of it.
/// </summary>
public static class SimilarText
{
    /// <summary>Gets the number of matching characters of two texts.</summary>
    /// <param name="first">The first text.</param>
    /// <param name="second">The second text.</param>
    /// <returns>The number of matching characters.</returns>
    public static int Common(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return Common(first.AsSpan(), second.AsSpan());
    }

    /// <summary>Gets the similarity of two texts as a percentage.</summary>
    /// <param name="first">The first text.</param>
    /// <param name="second">The second text.</param>
    /// <returns>A value from 0 to 100; zero when both texts are empty.</returns>
    public static double Percent(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var total = first.Length + second.Length;
        return total == 0 ? 0.0 : Common(first, second) * 2.0 * 100.0 / total;
    }

    private static int Common(ReadOnlySpan<char> first, ReadOnlySpan<char> second)
    {
        if (first.IsEmpty || second.IsEmpty)
        {
            return 0;
        }

        var best = 0;
        var firstAt = 0;
        var secondAt = 0;
        for (var i = 0; i < first.Length; i++)
        {
            for (var j = 0; j < second.Length; j++)
            {
                var length = 0;
                while (i + length < first.Length && j + length < second.Length && first[i + length] == second[j + length])
                {
                    length++;
                }

                if (length > best)
                {
                    best = length;
                    firstAt = i;
                    secondAt = j;
                }
            }
        }

        return best == 0
            ? 0
            : best + Common(first[..firstAt], second[..secondAt]) + Common(first[(firstAt + best)..], second[(secondAt + best)..]);
    }
}
