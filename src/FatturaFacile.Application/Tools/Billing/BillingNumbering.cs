// <copyright file="BillingNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>
/// Suggests the next number of a user's documents from the numbers already used: a number with a year starts again at 1
/// in a new year, any other number is counted up, and a number in use is never suggested.
/// </summary>
public static partial class BillingNumbering
{
    private const int SequenceWidth = 3;

    [GeneratedRegex(@"^(?<head>.*?)(?<!\d)20\d{2}(?<separator>[-/.])(?<sequence>\d{1,9})(?<tail>\D*)\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Yearly { get; }

    [GeneratedRegex(@"^(?<head>.*?)(?<sequence>\d{1,9})(?<tail>\D*)\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Counted { get; }

    /// <summary>Suggests a number.</summary>
    /// <param name="used">The numbers in use, the newest document first.</param>
    /// <param name="year">The current year.</param>
    /// <returns>The number.</returns>
    public static string Next(IReadOnlyList<string> used, int year)
    {
        ArgumentNullException.ThrowIfNull(used);
        var latest = used.FirstOrDefault(number => number.Any(char.IsAsciiDigit));
        var yearly = latest is null ? null : Yearly.Match(latest);
        if (latest is not null && yearly is { Success: false })
        {
            var counted = Counted.Match(latest);
            if (counted.Success)
            {
                var sequence = counted.Groups["sequence"].Value;
                return Free(used, counted.Groups["head"].Value, Parse(sequence) + 1, sequence.Length, counted.Groups["tail"].Value);
            }
        }

        var head = yearly is { Success: true } ? yearly.Groups["head"].Value : string.Empty;
        var separator = yearly is { Success: true } ? yearly.Groups["separator"].Value : "-";
        var tail = yearly is { Success: true } ? yearly.Groups["tail"].Value : string.Empty;
        var width = yearly is { Success: true } ? yearly.Groups["sequence"].Length : SequenceWidth;
        var prefix = string.Create(CultureInfo.InvariantCulture, $"{head}{year}{separator}");
        var highest = used
            .Where(number => number.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && number.EndsWith(tail, StringComparison.OrdinalIgnoreCase) && number.Length > prefix.Length + tail.Length)
            .Select(number => number[prefix.Length..^tail.Length])
            .Where(sequence => sequence.Length <= 9 && sequence.All(char.IsAsciiDigit))
            .Select(Parse)
            .DefaultIfEmpty(0)
            .Max();
        return Free(used, prefix, highest + 1, width, tail);
    }

    private static int Parse(string digits) => int.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);

    private static string Free(IReadOnlyList<string> used, string head, int sequence, int width, string tail)
    {
        var taken = used.ToHashSet(StringComparer.OrdinalIgnoreCase);
        string number;
        do
        {
            number = head + sequence.ToString(CultureInfo.InvariantCulture).PadLeft(width, '0') + tail;
            sequence++;
        }
        while (taken.Contains(number));

        return number;
    }
}
