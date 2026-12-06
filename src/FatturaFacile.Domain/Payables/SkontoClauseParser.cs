// <copyright file="SkontoClauseParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// Reads the cash-discount terms out of the payment clause of a supplier contract or invoice, in Italian, German, French or
/// English (Laravel "SkontoClauseParser"): "30 gg data fattura, 2% skonto entro 10 gg", "2% Skonto innerhalb 10 Tagen, netto 30
/// Tage", "2/10 net 30". The smaller number of days is the discount deadline, the larger one the net term.
/// </summary>
public static partial class SkontoClauseParser
{
    [GeneratedRegex(@"(?<pct>[0-9]+(?:[.,][0-9]+)?)\s*/\s*(?<discount>[0-9]+)\s*[,;]?\s*(?:net|n|netto|netto\s*a)\s*/?\s*(?<net>[0-9]+)", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Shorthand { get; }

    [GeneratedRegex(@"(?<pct>[0-9]+(?:[.,][0-9]+)?)\s*%", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Percent { get; }

    [GeneratedRegex(@"(?<![0-9.,])(?<days>[0-9]{1,3})\s*(?:gg|giorni|giorno|days?|tage[n]?|tg|jours?|jrs?|g|d|j)(?![a-z])", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DayCounts { get; }

    /// <summary>
    /// Reads a payment clause.
    /// </summary>
    /// <param name="clause">The text of the clause.</param>
    /// <returns>The terms; <see langword="null"/> when the clause carries no discount.</returns>
    public static SkontoTerms? Parse(string? clause)
    {
        var text = clause?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(text))
        {
            return null;
        }

        var shorthand = Shorthand.Match(text);
        if (shorthand.Success)
        {
            return Build(shorthand.Groups["pct"].Value, ParseDays(shorthand.Groups["discount"].Value), ParseDays(shorthand.Groups["net"].Value));
        }

        var percent = Percent.Match(text);
        if (!percent.Success)
        {
            return null;
        }

        var days = DayCounts.Matches(text).Select(m => ParseDays(m.Groups["days"].Value)).OfType<int>().ToList();
        if (days.Count == 0)
        {
            return null;
        }

        int? netDays = days.Count > 1 ? days.Max() : null;
        return Build(percent.Groups["pct"].Value, days.Min(), netDays);
    }

    private static int? ParseDays(string text) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var days) ? days : null;

    private static SkontoTerms? Build(string percentage, int? discountDays, int? netDays)
    {
        if (discountDays is not { } days
            || !decimal.TryParse(percentage.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value))
        {
            return null;
        }

        var terms = new SkontoTerms(
            Math.Round(value, 2, MidpointRounding.ToZero),
            days,
            netDays is { } net && net > days ? net : null,
            SkontoSources.SupplierAgreement);
        return terms.IsUsable ? terms : null;
    }
}
