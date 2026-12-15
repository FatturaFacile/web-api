// <copyright file="NaturalTextComparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Routing;

/// <summary>Compares codes ignoring case and reading runs of digits as numbers, so that "A2" comes before "A10".</summary>
public sealed class NaturalTextComparer : IComparer<string>, System.Collections.IComparer
{
    private NaturalTextComparer()
    {
    }

    /// <summary>Gets the comparer.</summary>
    public static NaturalTextComparer Instance { get; } = new();

    /// <inheritdoc />
    int System.Collections.IComparer.Compare(object? x, object? y) => Compare(x as string, y as string);

    /// <inheritdoc />
    public int Compare(string? x, string? y)
    {
        var left = x ?? string.Empty;
        var right = y ?? string.Empty;
        var i = 0;
        var j = 0;
        while (i < left.Length && j < right.Length)
        {
            var result = char.IsAsciiDigit(left[i]) && char.IsAsciiDigit(right[j])
                ? CompareNumbers(Digits(left, ref i), Digits(right, ref j))
                : char.ToUpperInvariant(left[i++]).CompareTo(char.ToUpperInvariant(right[j++]));
            if (result != 0)
            {
                return result;
            }
        }

        return (left.Length - i).CompareTo(right.Length - j);
    }

    private static string Digits(string text, ref int index)
    {
        var start = index;
        while (index < text.Length && char.IsAsciiDigit(text[index]))
        {
            index++;
        }

        return text[start..index].TrimStart('0');
    }

    private static int CompareNumbers(string left, string right) =>
        left.Length != right.Length ? left.Length.CompareTo(right.Length) : string.CompareOrdinal(left, right);
}
