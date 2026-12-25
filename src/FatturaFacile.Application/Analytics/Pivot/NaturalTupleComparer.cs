// <copyright file="NaturalTupleComparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>Orders the tuples of a pivot naturally ("item 2" before "item 10"), ignoring case; empty values last.</summary>
internal sealed class NaturalTupleComparer : IComparer<IReadOnlyList<string?>>
{
    /// <summary>Gets the comparer.</summary>
    public static NaturalTupleComparer Instance { get; } = new();

    /// <inheritdoc/>
    public int Compare(IReadOnlyList<string?>? x, IReadOnlyList<string?>? y)
    {
        for (var index = 0; index < x!.Count; index++)
        {
            var (left, right) = (x[index], y![index]);
            if (string.Equals(left, right, StringComparison.Ordinal))
            {
                continue;
            }

            if (left is null || right is null)
            {
                return left is null ? 1 : -1;
            }

            var result = Natural(left, right);
            return result != 0 ? result : string.CompareOrdinal(left, right);
        }

        return 0;
    }

    private static int Natural(string left, string right)
    {
        var (i, j) = (0, 0);
        while (i < left.Length && j < right.Length)
        {
            int result;
            if (char.IsAsciiDigit(left[i]) && char.IsAsciiDigit(right[j]))
            {
                var a = Digits(left, ref i);
                var b = Digits(right, ref j);
                result = a.Length != b.Length ? a.Length.CompareTo(b.Length) : string.CompareOrdinal(a, b);
            }
            else
            {
                result = char.ToUpperInvariant(left[i++]).CompareTo(char.ToUpperInvariant(right[j++]));
            }

            if (result != 0)
            {
                return result;
            }
        }

        return (left.Length - i).CompareTo(right.Length - j);
    }

    private static string Digits(string text, ref int position)
    {
        var start = position;
        while (position < text.Length && char.IsAsciiDigit(text[position]))
        {
            position++;
        }

        return text[start..position].TrimStart('0');
    }
}
