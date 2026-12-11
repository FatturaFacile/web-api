// <copyright file="ContractTextDiff.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// Line based difference of two texts (longest common subsequence) used to show the redlines between document versions
/// (Laravel "TextDiff").
/// </summary>
public static partial class ContractTextDiff
{
    /// <summary>The type of a line both texts have.</summary>
    public const string Equal = "equal";

    /// <summary>The type of a line only the newer text has.</summary>
    public const string Added = "added";

    /// <summary>The type of a line only the older text has.</summary>
    public const string Removed = "removed";

    [GeneratedRegex(@"\r\n|[\n\u000B\f\r\u0085  ]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LineBreak { get; }

    /// <summary>Compares two texts line by line.</summary>
    /// <param name="before">The older text.</param>
    /// <param name="after">The newer text.</param>
    /// <returns>The lines in reading order.</returns>
    public static IReadOnlyList<ContractDiffLineDto> Lines(string before, string after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        var a = Split(before);
        var b = Split(after);
        var n = a.Length;
        var m = b.Length;
        var table = new int[n + 1][];
        for (var row = 0; row <= n; row++)
        {
            table[row] = new int[m + 1];
        }

        for (var i = n - 1; i >= 0; i--)
        {
            for (var j = m - 1; j >= 0; j--)
            {
                table[i][j] = string.Equals(a[i], b[j], StringComparison.Ordinal) ? table[i + 1][j + 1] + 1 : Math.Max(table[i + 1][j], table[i][j + 1]);
            }
        }

        var lines = new List<ContractDiffLineDto>();
        var x = 0;
        var y = 0;
        while (x < n && y < m)
        {
            if (string.Equals(a[x], b[y], StringComparison.Ordinal))
            {
                lines.Add(new ContractDiffLineDto(Equal, a[x]));
                x++;
                y++;
            }
            else if (table[x + 1][y] >= table[x][y + 1])
            {
                lines.Add(new ContractDiffLineDto(Removed, a[x++]));
            }
            else
            {
                lines.Add(new ContractDiffLineDto(Added, b[y++]));
            }
        }

        for (; x < n; x++)
        {
            lines.Add(new ContractDiffLineDto(Removed, a[x]));
        }

        for (; y < m; y++)
        {
            lines.Add(new ContractDiffLineDto(Added, b[y]));
        }

        return lines;
    }

    private static string[] Split(string text) => text.Length == 0 ? [] : LineBreak.Split(text);
}
