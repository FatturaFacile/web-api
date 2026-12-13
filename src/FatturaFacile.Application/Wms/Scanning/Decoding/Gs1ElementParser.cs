// <copyright file="Gs1ElementParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Wms.LoadUnits;

namespace FatturaFacile.Application.Wms.Scanning.Decoding;

/// <summary>
/// Splits a GS1 element string, bracketed or raw, into its elements.
/// </summary>
public static partial class Gs1ElementParser
{
    [GeneratedRegex(@"\((?<ai>\d{2,4})\)(?<value>[^(]*)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 500)]
    private static partial Regex Bracketed { get; }

    [GeneratedRegex(@"^[\x21\x22\x25-\x3F\x41-\x5A\x5F\x61-\x7A]+$", RegexOptions.None, matchTimeoutMilliseconds: 500)]
    private static partial Regex Alphanumeric { get; }

    /// <summary>Parses an element string.</summary>
    /// <param name="text">The text.</param>
    /// <param name="today">The day that places two-digit years in their century.</param>
    /// <returns>The elements and the errors.</returns>
    public static (IReadOnlyList<Gs1Element> Elements, IReadOnlyList<string> Errors) Parse(string text, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(text);
        var rest = text.TrimStart(Gs1Catalog.GroupSeparator);
        var elements = new List<Gs1Element>();
        var errors = new List<string>();
        if (rest.Contains('(', StringComparison.Ordinal))
        {
            var matches = Bracketed.Matches(rest);
            if (matches.Count == 0)
            {
                return ([], ["malformed"]);
            }

            foreach (Match match in matches)
            {
                var ai = match.Groups["ai"].Value;
                if (Gs1Catalog.All.TryGetValue(ai, out var definition))
                {
                    elements.Add(Element(ai, definition, match.Groups["value"].Value.TrimEnd(Gs1Catalog.GroupSeparator), today));
                }
                else
                {
                    errors.Add("unknown_ai:" + ai);
                }
            }
        }
        else
        {
            while (rest.Length > 0)
            {
                var ai = Gs1Catalog.MatchPrefix(rest);
                if (ai is null)
                {
                    errors.Add("unknown_ai:" + rest[..Math.Min(2, rest.Length)]);
                    break;
                }

                var definition = Gs1Catalog.All[ai];
                rest = rest[ai.Length..];
                string raw;
                if (definition.Length is { } length)
                {
                    raw = rest[..Math.Min(length, rest.Length)];
                    rest = rest[raw.Length..];
                }
                else
                {
                    var end = rest.IndexOf(Gs1Catalog.GroupSeparator, StringComparison.Ordinal);
                    raw = end < 0 ? rest : rest[..end];
                    rest = end < 0 ? string.Empty : rest[(end + 1)..];
                }

                elements.Add(Element(ai, definition, raw, today));
                rest = rest.TrimStart(Gs1Catalog.GroupSeparator);
            }
        }

        errors.AddRange(elements.Where(e => !e.Valid).Select(e => e.Error + ":" + e.Ai));
        return (elements, errors);
    }

    private static Gs1Element Element(string ai, Gs1Definition definition, string raw, DateOnly today)
    {
        var error = Validate(ai, definition, raw, today);
        var value = raw;
        if (error is null)
        {
            value = definition.Kind switch
            {
                "date" => IsoDate(raw, today) ?? raw,
                "measure" => Measure(ai, raw),
                _ => raw,
            };
        }

        return new Gs1Element(ai, definition.Key, definition.Kind, raw, value, definition.Unit, error is null, error);
    }

    private static string? Validate(string ai, Gs1Definition definition, string raw, DateOnly today)
    {
        if (raw.Length == 0)
        {
            return "empty";
        }

        if ((definition.Length is { } length && raw.Length != length) || raw.Length > definition.Max)
        {
            return "length";
        }

        if (string.Equals(definition.Kind, "alnum", StringComparison.Ordinal))
        {
            return Alphanumeric.IsMatch(raw) ? null : "format";
        }

        if (!raw.All(char.IsAsciiDigit))
        {
            return "format";
        }

        if (string.Equals(definition.Kind, "date", StringComparison.Ordinal) && IsoDate(raw, today) is null)
        {
            return "date";
        }

        var checksDigit = string.Equals(ai, "00", StringComparison.Ordinal) || string.Equals(ai, "01", StringComparison.Ordinal) || string.Equals(ai, "02", StringComparison.Ordinal);
        return checksDigit && LoadUnitIdentifiers.CheckDigit(raw[..^1]) != raw[^1] - '0' ? "check_digit" : null;
    }

    private static string? IsoDate(string raw, DateOnly today)
    {
        var year = (today.Year / 100 * 100) + int.Parse(raw.AsSpan(0, 2), CultureInfo.InvariantCulture);
        if (year - today.Year > 50)
        {
            year -= 100;
        }
        else if (today.Year - year >= 50)
        {
            year += 100;
        }

        var month = int.Parse(raw.AsSpan(2, 2), CultureInfo.InvariantCulture);
        var day = int.Parse(raw.AsSpan(4, 2), CultureInfo.InvariantCulture);
        if (month is < 1 or > 12)
        {
            return null;
        }

        var last = DateTime.DaysInMonth(year, month);

        // Day zero means the last day of the month.
        if (day == 0)
        {
            day = last;
        }

        return day > last ? null : new DateOnly(year, month, day).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private static string Measure(string ai, string raw)
    {
        var decimals = ai[^1] - '0';
        var value = decimal.Parse(raw, CultureInfo.InvariantCulture) / (decimal)Math.Pow(10, decimals);
        return value.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
    }
}
