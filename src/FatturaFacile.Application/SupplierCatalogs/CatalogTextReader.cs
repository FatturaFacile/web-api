// <copyright file="CatalogTextReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Low level reading of delimited and fixed width price lists.</summary>
public static class CatalogTextReader
{
    private static readonly char[] Delimiters = [';', '\t', '|', ','];

    /// <summary>Runs the decode operation.</summary>
    /// <param name="content">The content.</param>
    /// <param name="charset">The charset.</param>
    /// <param name="bytecontent">The bytecontent.</param>
    /// <returns>The result of the decode operation.</returns>
    public static string Decode(byte[] content, string? charset)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (string.Equals(charset, "utf-8", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(charset))
        {
            try
            {
                return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(content).TrimStart('\uFEFF');
            }
            catch (DecoderFallbackException)
            {
                return Encoding.Latin1.GetString(content);
            }
        }

        return Encoding.Latin1.GetString(content);
    }

    /// <summary>Runs the lines operation.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The result of the lines operation.</returns>
    public static IReadOnlyList<string> Lines(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return [.. text.Split('\n').Select(line => line.TrimEnd('\r')).Where(line => line.Trim().Length > 0)];
    }

    /// <summary>Runs the delimiter operation.</summary>
    /// <param name="line">The line.</param>
    /// <param name="minimum">The minimum.</param>
    /// <returns>The result of the delimiter operation.</returns>
    public static char? Delimiter(string line, int minimum)
    {
        ArgumentNullException.ThrowIfNull(line);
        foreach (var candidate in Delimiters)
        {
            if (line.Where(c => c == candidate).Take(minimum).Count() >= minimum)
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>Runs the split operation.</summary>
    /// <param name="line">The line.</param>
    /// <param name="delimiter">The delimiter.</param>
    /// <returns>The result of the split operation.</returns>
    public static IReadOnlyList<string> Split(string line, char delimiter)
    {
        ArgumentNullException.ThrowIfNull(line);
        var cells = new List<string>();
        var cell = new StringBuilder();
        var quoted = false;
        var i = -1;
        while (++i < line.Length)
        {
            var c = line[i];
            if (c == '"' && quoted && i + 1 < line.Length && line[i + 1] == '"')
            {
                _ = cell.Append('"');
                i++;
            }
            else if (c == '"' && (quoted || cell.Length == 0))
            {
                quoted = !quoted;
            }
            else if (c == delimiter && !quoted)
            {
                cells.Add(cell.ToString().Trim());
                _ = cell.Clear();
            }
            else
            {
                _ = cell.Append(c);
            }
        }

        cells.Add(cell.ToString().Trim());
        return cells;
    }

    /// <summary>Runs the text operation.</summary>
    /// <param name="value">The value.</param>
    /// <param name="maxLength">The max length.</param>
    /// <returns>The result of the text operation.</returns>
    public static string? Text(string? value, int maxLength)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed[..Math.Min(trimmed.Length, maxLength)];
    }

    /// <summary>Runs the number operation.</summary>
    /// <param name="value">The value.</param>
    /// <param name="impliedDecimals">The implied decimals.</param>
    /// <returns>The result of the number operation.</returns>
    public static decimal? Number(string? value, int impliedDecimals)
    {
        var text = value?.Trim().Replace(" ", string.Empty, StringComparison.Ordinal).Replace("'", string.Empty, StringComparison.Ordinal);
        if (string.IsNullOrEmpty(text))
        {
            return null;
        }

        var comma = text.AsSpan().LastIndexOf(',');
        var dot = text.AsSpan().LastIndexOf('.');
        if (comma > dot)
        {
            text = text.Replace(".", string.Empty, StringComparison.Ordinal).Replace(',', '.');
        }
        else if (comma >= 0)
        {
            text = text.Replace(",", string.Empty, StringComparison.Ordinal);
        }

        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) || Math.Abs(number) > 1_000_000_000m)
        {
            return null;
        }

        if (comma < 0 && dot < 0)
        {
            for (var i = 0; i < Math.Clamp(impliedDecimals, 0, 6); i++)
            {
                number /= 10m;
            }
        }

        return number;
    }

    /// <summary>Runs the date operation.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The result of the date operation.</returns>
    public static DateOnly? Date(string? value) =>
        DateOnly.TryParseExact(value?.Trim(), ["yyyyMMdd", "yyyy-MM-dd", "dd.MM.yyyy", "dd/MM/yyyy"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

    /// <summary>Runs the price unit operation.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The result of the price unit operation.</returns>
    public static int PriceUnit(string? value)
    {
        var number = (int)(Number(value, 0) ?? 1m);
        return number is 10 or 100 or 1000 ? number : 1;
    }
}
