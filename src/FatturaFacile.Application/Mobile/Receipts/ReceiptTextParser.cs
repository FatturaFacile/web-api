// <copyright file="ReceiptTextParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Mobile.Receipts;

/// <summary>
/// Extracts the expense fields from the raw OCR text of an Italian or Swiss receipt (Laravel "ReceiptTextParser"). The app runs the
/// OCR on the device and calls this when it is online.
/// </summary>
public static partial class ReceiptTextParser
{
    private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture;

    private const int MatchTimeoutMilliseconds = 1000;

    private const int VendorLines = 5;

    private const int VendorMaxLength = 120;

    private const string DefaultVatCountry = "IT";

    [GeneratedRegex(@"(totale\s+complessivo|totale\s+euro|importo\s+pagato|totale|total|gesamtbetrag|gesamt|summe|montant|a\s+payer)", Options, MatchTimeoutMilliseconds)]
    private static partial Regex TotalKeywordRegex { get; }

    [GeneratedRegex(@"subtotal|sub-total|imponibile|iva|mwst|tva", Options, MatchTimeoutMilliseconds)]
    private static partial Regex SubtotalRegex { get; }

    [GeneratedRegex(@"(?<![\d.,])(?<amount>\d{1,3}(?:[.']\d{3})*[,.]\d{2}|\d+[,.]\d{2})(?!\d)", Options, MatchTimeoutMilliseconds)]
    private static partial Regex AmountRegex { get; }

    [GeneratedRegex(@"\b(?<day>\d{1,2})[/.\-](?<month>\d{1,2})[/.\-](?<year>\d{2,4})\b", Options, MatchTimeoutMilliseconds)]
    private static partial Regex DayFirstDateRegex { get; }

    [GeneratedRegex(@"\b(?<year>20\d{2})-(?<month>\d{2})-(?<day>\d{2})\b", Options, MatchTimeoutMilliseconds)]
    private static partial Regex IsoDateRegex { get; }

    [GeneratedRegex(@"\b(iva|mwst|tva|vat)\b", Options, MatchTimeoutMilliseconds)]
    private static partial Regex VatLineRegex { get; }

    [GeneratedRegex(@"(?<rate>\d{1,2}(?:[.,]\d{1,2})?)\s?%", Options, MatchTimeoutMilliseconds)]
    private static partial Regex VatRateRegex { get; }

    [GeneratedRegex(@"CHE[-\s]?\d{3}\.?\d{3}\.?\d{3}(?:\s?(?:MWST|TVA|IVA))?", Options, MatchTimeoutMilliseconds)]
    private static partial Regex SwissVatNumberRegex { get; }

    [GeneratedRegex(@"(?:p\.?\s?iva|partita\s+iva|vat)[:\s]*(?<country>[A-Z]{2})?\s?(?<number>\d{11})\b", Options, MatchTimeoutMilliseconds)]
    private static partial Regex ItalianVatNumberRegex { get; }

    [GeneratedRegex(@"\bCHF\b|\bFr\.\s?\d", Options, MatchTimeoutMilliseconds)]
    private static partial Regex CurrencyRegex { get; }

    [GeneratedRegex(@"[A-Za-zÀ-ÿ]{3,}", Options, MatchTimeoutMilliseconds)]
    private static partial Regex LetterWordRegex { get; }

    [GeneratedRegex(@"^(scontrino|ricevuta|receipt|quittung|\d)", Options, MatchTimeoutMilliseconds)]
    private static partial Regex NotAVendorRegex { get; }

    /// <summary>Parses the text of a receipt.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The fields that were found; the others are <see langword="null"/>.</returns>
    public static ReceiptParseResult Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var lines = text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var total = Total(lines);
        var date = ReadDate(text);
        var (vatAmount, vatRate) = Vat(lines);
        var vatNumber = VatNumber(text);
        var vendor = Vendor(lines);
        var found = new object?[] { total, date, vendor, vatNumber }.Count(value => value is not null);
        return new ReceiptParseResult(
            vendor,
            date,
            total,
            CurrencyRegex.IsMatch(text) ? "CHF" : "EUR",
            vatAmount,
            vatRate,
            vatNumber,
            Math.Round(found / 4m, 2, MidpointRounding.AwayFromZero));
    }

    private static decimal? Total(string[] lines)
    {
        decimal? best = null;
        foreach (var line in lines)
        {
            if (TotalKeywordRegex.IsMatch(line) && !SubtotalRegex.IsMatch(line) && LastAmount(line) is { } amount)
            {
                best = amount;
            }
        }

        if (best is not null)
        {
            return best;
        }

        var amounts = lines.Select(LastAmount).Where(a => a is not null).Select(a => a!.Value).ToList();
        return amounts.Count == 0 ? null : amounts.Max();
    }

    private static decimal? LastAmount(string line)
    {
        var matches = AmountRegex.Matches(line);
        return matches.Count == 0 ? null : ToDecimal(matches[^1].Groups["amount"].Value);
    }

    private static decimal? ToDecimal(string raw)
    {
        var text = raw.Replace("'", string.Empty, StringComparison.Ordinal);
        var decimalPosition = Math.Max(text.LastIndexOf(',', StringComparison.Ordinal), text.LastIndexOf('.', StringComparison.Ordinal));
        var whole = text[..decimalPosition].Replace(".", string.Empty, StringComparison.Ordinal).Replace(",", string.Empty, StringComparison.Ordinal);
        return decimal.TryParse(whole + "." + text[(decimalPosition + 1)..], NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : null;
    }

    private static string? ReadDate(string text)
    {
        var dayFirst = DayFirstDateRegex.Match(text);
        if (dayFirst.Success)
        {
            var year = int.Parse(dayFirst.Groups["year"].Value, CultureInfo.InvariantCulture);
            return Format(year < 100 ? 2000 + year : year, int.Parse(dayFirst.Groups["month"].Value, CultureInfo.InvariantCulture), int.Parse(dayFirst.Groups["day"].Value, CultureInfo.InvariantCulture));
        }

        var iso = IsoDateRegex.Match(text);
        return iso.Success ? iso.Groups["year"].Value + "-" + iso.Groups["month"].Value + "-" + iso.Groups["day"].Value : null;
    }

    private static string? Format(int year, int month, int day)
    {
        var valid = year is >= 1 and <= 9999 && month is >= 1 and <= 12;
        return valid && day >= 1 && day <= DateTime.DaysInMonth(year, month)
            ? new DateOnly(year, month, day).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            : null;
    }

    private static (decimal? Amount, decimal? Rate) Vat(string[] lines)
    {
        foreach (var line in lines.Where(l => VatLineRegex.IsMatch(l)))
        {
            var rate = VatRate(line);
            var amount = LastAmount(line);
            if (amount is not null || rate is not null)
            {
                return (amount, rate);
            }
        }

        return (null, null);
    }

    private static decimal? VatRate(string line)
    {
        var match = VatRateRegex.Match(line);
        return match.Success ? decimal.Parse(match.Groups["rate"].Value.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture) : null;
    }

    private static string? VatNumber(string text)
    {
        var swiss = SwissVatNumberRegex.Match(text);
        if (swiss.Success)
        {
            return swiss.Value.Trim().ToUpperInvariant();
        }

        var italian = ItalianVatNumberRegex.Match(text);
        if (!italian.Success)
        {
            return null;
        }

        var country = italian.Groups["country"].Success ? italian.Groups["country"].Value.ToUpperInvariant() : DefaultVatCountry;
        return country + italian.Groups["number"].Value;
    }

    private static string? Vendor(string[] lines)
    {
        foreach (var line in lines.Take(VendorLines))
        {
            if (LetterWordRegex.IsMatch(line) && !NotAVendorRegex.IsMatch(line))
            {
                return line.Length > VendorMaxLength ? line[..VendorMaxLength] : line;
            }
        }

        return null;
    }
}
