// <copyright file="Gs1Parser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Inventory.Scanning;

/// <summary>
/// Decodes GS1-128 strings: application identifiers 01 (GTIN), 10 (lot), 17 (expiry) and 21 (serial number), written with
/// parentheses or with FNC1 (group separator) separators and an optional "]C1" prefix.
/// </summary>
public static partial class Gs1Parser
{
    /// <summary>
    /// The group separator (FNC1) that ends a variable-length element.
    /// </summary>
    public const char GroupSeparator = '\u001D';

    private const string Prefix = "]C1";

    private static readonly (string Ai, string Key)[] ParenthesisIdentifiers = [("01", "gtin"), ("10", "lot"), ("17", "expiry"), ("21", "serial")];

    private static readonly Dictionary<string, (string Key, int Length)> FixedLengths = new(StringComparer.Ordinal)
    {
        ["01"] = ("gtin", 14),
        ["17"] = ("expiry", 6),
    };

    private static readonly Dictionary<string, string> VariableKeys = new(StringComparer.Ordinal)
    {
        ["10"] = "lot",
        ["21"] = "serial",
    };

    [GeneratedRegex(@"^(?<year>\d{2})(?<month>\d{2})(?<day>\d{2})$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ExpiryPattern { get; }

    /// <summary>
    /// Decodes a scanned string.
    /// </summary>
    /// <param name="raw">The raw scan.</param>
    /// <returns>The elements ("gtin", "lot", "expiry", "serial" and the derived "expiry_date"); empty when the string is not GS1.</returns>
    public static IReadOnlyDictionary<string, string> Parse(string raw)
    {
        ArgumentNullException.ThrowIfNull(raw);
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        if (raw.Contains('(', StringComparison.Ordinal))
        {
            foreach (var (ai, key) in ParenthesisIdentifiers)
            {
                var match = Regex.Match(raw, @"\(" + ai + @"\)(?<value>[^()]+)", RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(1));
                if (match.Success)
                {
                    result[key] = match.Groups["value"].Value.Trim();
                }
            }

            return WithExpiryDate(result);
        }

        var rest = (raw.StartsWith(Prefix, StringComparison.Ordinal) ? raw[Prefix.Length..] : raw).TrimStart(GroupSeparator);
        if (!IsGs1Start(rest))
        {
            return result;
        }

        while (rest.Length > 0)
        {
            var ai = rest[..Math.Min(2, rest.Length)];
            rest = rest[ai.Length..];
            if (FixedLengths.TryGetValue(ai, out var fixedElement))
            {
                var taken = rest[..Math.Min(fixedElement.Length, rest.Length)];
                result[fixedElement.Key] = taken;
                rest = rest[taken.Length..];
            }
            else if (VariableKeys.TryGetValue(ai, out var variableKey))
            {
                var end = rest.IndexOf(GroupSeparator, StringComparison.Ordinal);
                result[variableKey] = end < 0 ? rest : rest[..end];
                rest = end < 0 ? string.Empty : rest[(end + 1)..];
            }
            else
            {
                break;
            }

            rest = rest.TrimStart(GroupSeparator);
        }

        return WithExpiryDate(result);
    }

    /// <summary>
    /// Lists the spellings of a GTIN that a stock item or a product may carry its barcode in: the GTIN as given, without the
    /// indicator digit of a GTIN-14, and padded to 13, 12 and 8 digits.
    /// </summary>
    /// <param name="gtin">The GTIN.</param>
    /// <returns>The distinct spellings.</returns>
    public static IReadOnlyList<string> GtinVariants(string gtin)
    {
        ArgumentNullException.ThrowIfNull(gtin);
        var trimmed = gtin.TrimStart('0');
        var variants = new List<string> { gtin };
        if (gtin.Length == 14)
        {
            variants.Add(gtin[1..]);
        }

        variants.Add(trimmed.PadLeft(13, '0'));
        variants.Add(trimmed.PadLeft(12, '0'));
        variants.Add(trimmed.PadLeft(8, '0'));
        return [.. variants.Where(v => v.Length > 0).Distinct(StringComparer.Ordinal)];
    }

    private static bool IsGs1Start(string rest) =>
        rest.StartsWith("01", StringComparison.Ordinal) && rest.Length >= 16 && rest[2..16].All(char.IsAsciiDigit);

    private static Dictionary<string, string> WithExpiryDate(Dictionary<string, string> result)
    {
        if (!result.TryGetValue("expiry", out var expiry))
        {
            return result;
        }

        var match = ExpiryPattern.Match(expiry);
        if (!match.Success)
        {
            return result;
        }

        var year = 2000 + int.Parse(match.Groups["year"].Value, CultureInfo.InvariantCulture);
        var month = int.Parse(match.Groups["month"].Value, CultureInfo.InvariantCulture);
        var day = int.Parse(match.Groups["day"].Value, CultureInfo.InvariantCulture);
        if (month is >= 1 and <= 12)
        {
            var effectiveDay = day == 0 ? DateTime.DaysInMonth(year, month) : day;
            if (effectiveDay <= DateTime.DaysInMonth(year, month))
            {
                result["expiry_date"] = new DateOnly(year, month, effectiveDay).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
        }

        return result;
    }
}
