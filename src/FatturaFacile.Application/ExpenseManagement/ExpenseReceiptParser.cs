// <copyright file="ExpenseReceiptParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Reads the merchant, the day, the total and the VAT from the text of a receipt.</summary>
public static partial class ExpenseReceiptParser
{
    private const int TimeoutMilliseconds = 1000;
    private const RegexOptions Options = RegexOptions.CultureInvariant | RegexOptions.IgnoreCase;

    [GeneratedRegex(@"\b(?<y>\d{4})-(?<m>\d{1,2})-(?<d>\d{1,2})\b", Options, TimeoutMilliseconds)]
    private static partial Regex IsoDate { get; }

    [GeneratedRegex(@"\b(?<d>\d{1,2})[./-](?<m>\d{1,2})[./-](?<y>\d{4})\b", Options, TimeoutMilliseconds)]
    private static partial Regex LocalDate { get; }

    [GeneratedRegex(@"(?<![\d.,'])(?:\d{1,3}(?:['.,]\d{3})+|\d+)[.,]\d{2}(?!\d|[.,]\d)", Options, TimeoutMilliseconds)]
    private static partial Regex Amount { get; }

    [GeneratedRegex(@"\b(?:total[ei]?|summe|gesamt|importo|montant|amount\s+due|da\s+pagare|a\s+pagare|zu\s+zahlen|\u00e0\s+payer)\b", Options, TimeoutMilliseconds)]
    private static partial Regex TotalKeyword { get; }

    [GeneratedRegex(@"sub-?total|imponibile|netto|net\b|excl", Options, TimeoutMilliseconds)]
    private static partial Regex NetKeyword { get; }

    [GeneratedRegex(@"\b(?:iva|mwst|mw\.?st\.?|tva|vat)\b", Options, TimeoutMilliseconds)]
    private static partial Regex VatKeyword { get; }

    [GeneratedRegex(@"(?:\b(?:iva|mwst|mw\.?st\.?|tva|vat)\b[^\d\r\n]{0,12}(?<r>\d{1,2}(?:[.,]\d{1,2})?)\s*%)|(?:(?<r>\d{1,2}(?:[.,]\d{1,2})?)\s*%\s*(?:iva|mwst|tva|vat)\b)", Options, TimeoutMilliseconds)]
    private static partial Regex VatRate { get; }

    [GeneratedRegex(@"\d{1,2}(?:[.,]\d{1,2})?\s*%", Options, TimeoutMilliseconds)]
    private static partial Regex Percentage { get; }

    [GeneratedRegex(@"(?:p\.?\s?iva|partita\s+iva|vat(?:\s+no\.?)?|uid|mwst[-\s]?nr\.?|iva)[\s:.n\u00b0r-]{0,6}(?<id>(?:IT)?\d{11}|CHE[-.\s]?\d{3}[.\s]?\d{3}[.\s]?\d{3})", Options, TimeoutMilliseconds)]
    private static partial Regex TaxId { get; }

    [GeneratedRegex(@"\b(?:CHF|SFr)\b|\bFr\.", Options, TimeoutMilliseconds)]
    private static partial Regex SwissFranc { get; }

    [GeneratedRegex(@"\bEUR\b|\u20ac", Options, TimeoutMilliseconds)]
    private static partial Regex Euro { get; }

    [GeneratedRegex(@"\bUSD\b|\$", Options, TimeoutMilliseconds)]
    private static partial Regex Dollar { get; }

    [GeneratedRegex(@"\bGBP\b|\u00a3", Options, TimeoutMilliseconds)]
    private static partial Regex Pound { get; }

    [GeneratedRegex(@"\p{L}{3,}", Options, TimeoutMilliseconds)]
    private static partial Regex Word { get; }

    /// <summary>Reads the fields of a receipt text.</summary>
    /// <param name="text">The text, or null when there is none.</param>
    /// <returns>The fields that were found.</returns>
    public static ExpenseReceiptExtraction Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return ExpenseReceiptExtraction.Empty;
        }

        var lines = text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var total = FindTotal(lines);
        return new ExpenseReceiptExtraction(
            FindMerchant(lines),
            FindTaxId(text),
            FindDate(text),
            total,
            FindCurrency(text),
            FindVatRate(text),
            FindVatAmount(lines, total));
    }

    /// <summary>Gets the share of the main fields (merchant, day, total, currency) that were found.</summary>
    /// <param name="extraction">The fields.</param>
    /// <returns>A number from 0 to 1.</returns>
    public static decimal Confidence(ExpenseReceiptExtraction extraction)
    {
        ArgumentNullException.ThrowIfNull(extraction);
        object?[] main = [extraction.MerchantName, extraction.ExpenseDate, extraction.TotalAmount, extraction.Currency];
        return main.Count(value => value is not null) / 4m;
    }

    private static string? FindMerchant(string[] lines)
    {
        var line = lines.FirstOrDefault(l => Word.IsMatch(l) && !IsoDate.IsMatch(l) && !LocalDate.IsMatch(l) && !Amount.IsMatch(l));
        return line is { Length: > 200 } ? line[..200] : line;
    }

    private static string? FindTaxId(string text)
    {
        var match = TaxId.Match(text);
        return match.Success ? match.Groups["id"].Value.Replace(" ", string.Empty, StringComparison.Ordinal).Replace(".", string.Empty, StringComparison.Ordinal).Replace("-", string.Empty, StringComparison.Ordinal).ToUpperInvariant() : null;
    }

    private static DateOnly? FindDate(string text)
    {
        var iso = IsoDate.Match(text);
        if (iso.Success && TryDate(iso, out var isoDate))
        {
            return isoDate;
        }

        var local = LocalDate.Match(text);
        return local.Success && TryDate(local, out var localDate) ? localDate : null;
    }

    private static bool TryDate(Match match, out DateOnly date) =>
        DateOnly.TryParseExact(
            $"{match.Groups["y"].Value}-{match.Groups["m"].Value}-{match.Groups["d"].Value}",
            "yyyy-M-d",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out date);

    private static decimal? FindTotal(string[] lines)
    {
        var candidates = lines
            .Where(l => TotalKeyword.IsMatch(l) && !NetKeyword.IsMatch(l))
            .SelectMany(l => Amounts(l).TakeLast(1))
            .ToList();
        if (candidates.Count > 0)
        {
            return candidates.Max();
        }

        var all = lines.SelectMany(Amounts).ToList();
        return all.Count == 0 ? null : all.Max();
    }

    private static decimal? FindVatAmount(string[] lines, decimal? total)
    {
        var amounts = lines
            .Where(l => VatKeyword.IsMatch(l))
            .SelectMany(l => Amounts(Percentage.Replace(l, string.Empty)).TakeLast(1))
            .Where(a => total is null || a < total)
            .ToList();
        return amounts.Count == 0 ? null : amounts.Max();
    }

    private static decimal? FindVatRate(string text)
    {
        var match = VatRate.Match(text);
        return match.Success ? Number(match.Groups["r"].Value) : null;
    }

    private static string? FindCurrency(string text)
    {
        (Regex Pattern, string Code)[] currencies = [(SwissFranc, "CHF"), (Euro, "EUR"), (Dollar, "USD"), (Pound, "GBP")];
        return currencies.FirstOrDefault(c => c.Pattern.IsMatch(text)).Code;
    }

    private static IEnumerable<decimal> Amounts(string line) =>
        Amount.Matches(line).Select(m => Number(m.Value));

    private static decimal Number(string token)
    {
        var separator = token.LastIndexOfAny(['.', ',']);
        if (separator < 0)
        {
            return decimal.Parse(token, NumberStyles.None, CultureInfo.InvariantCulture);
        }

        var whole = new string([.. token[..separator].Where(char.IsAsciiDigit)]);
        var fraction = token[(separator + 1)..];
        return decimal.Parse($"{(whole.Length == 0 ? "0" : whole)}.{fraction}", NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
    }
}
