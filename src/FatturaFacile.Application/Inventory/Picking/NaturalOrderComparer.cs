// <copyright file="NaturalOrderComparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Compares texts in natural order ("B2" before "B10"), the way PHP "strnatcmp" does: runs of digits compare as numbers, the rest
/// ordinally.
/// </summary>
public sealed class NaturalOrderComparer : IComparer<string>, System.Collections.IComparer
{
    /// <summary>
    /// Gets the shared instance.
    /// </summary>
    public static NaturalOrderComparer Instance { get; } = new();

    /// <inheritdoc/>
    int System.Collections.IComparer.Compare(object? x, object? y) => Compare(x as string, y as string);

    /// <inheritdoc/>
    public int Compare(string? x, string? y)
    {
        var left = x ?? string.Empty;
        var right = y ?? string.Empty;
        var i = 0;
        var j = 0;
        while (i < left.Length && j < right.Length)
        {
            if (char.IsAsciiDigit(left[i]) && char.IsAsciiDigit(right[j]))
            {
                var startLeft = i;
                var startRight = j;
                while (i < left.Length && char.IsAsciiDigit(left[i]))
                {
                    i++;
                }

                while (j < right.Length && char.IsAsciiDigit(right[j]))
                {
                    j++;
                }

                var numberLeft = left.AsSpan(startLeft, i - startLeft).TrimStart('0');
                var numberRight = right.AsSpan(startRight, j - startRight).TrimStart('0');
                var byLength = numberLeft.Length.CompareTo(numberRight.Length);
                var byValue = byLength != 0 ? byLength : numberLeft.CompareTo(numberRight, StringComparison.Ordinal);
                if (byValue != 0)
                {
                    return byValue;
                }
            }
            else
            {
                if (left[i] != right[j])
                {
                    return left[i].CompareTo(right[j]);
                }

                i++;
                j++;
            }
        }

        return (left.Length - i).CompareTo(right.Length - j);
    }
}
