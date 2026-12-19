// <copyright file="DmsRuleExtractionDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Proposes the usual fields of an invoice or a receipt (number, date, total, currency, VAT number, IBAN) with fixed rules.</summary>
public sealed partial class DmsRuleExtractionDriver : IDmsExtractionDriver
{
    /// <summary>The name of the driver.</summary>
    public const string DriverName = "rules";

    private const int TimeoutMilliseconds = 2000;
    private const string DateFormat = "yyyy-MM-dd";

    [GeneratedRegex(@"\b(?:invoice|fattura|rechnung|facture)\b(?:\s*(?:number|numero|nummer|nr|no|n)(?:\.|°)?)?\s*[:#\-]?\s*(?<n>[A-Za-z0-9][A-Za-z0-9/\-]{2,30})", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, TimeoutMilliseconds)]
    private static partial Regex InvoiceNumberRegex { get; }

    [GeneratedRegex(@"\b(?<y>\d{4})-(?<m>\d{2})-(?<d>\d{2})\b", RegexOptions.ExplicitCapture, TimeoutMilliseconds)]
    private static partial Regex IsoDateRegex { get; }

    [GeneratedRegex(@"\b(?<d>\d{2})[./](?<m>\d{2})[./](?<y>\d{4})\b", RegexOptions.ExplicitCapture, TimeoutMilliseconds)]
    private static partial Regex DayFirstDateRegex { get; }

    [GeneratedRegex(@"\b(?:totale|total|gesamtbetrag|gesamt|montant)\b[^\d\r\n]{0,25}(?<n>\d[\d.,']*)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, TimeoutMilliseconds)]
    private static partial Regex TotalRegex { get; }

    [GeneratedRegex(@"\b(?<c>CHF|EUR|USD)\b|(?<e>€)", RegexOptions.ExplicitCapture, TimeoutMilliseconds)]
    private static partial Regex CurrencyRegex { get; }

    [GeneratedRegex(@"\b(?:CHE-\d{3}\.\d{3}\.\d{3}|IT\d{11})\b", RegexOptions.None, TimeoutMilliseconds)]
    private static partial Regex VatRegex { get; }

    [GeneratedRegex(@"\b[A-Z]{2}\d{2}(?: ?[A-Z0-9]){11,30}\b", RegexOptions.None, TimeoutMilliseconds)]
    private static partial Regex IbanRegex { get; }

    /// <inheritdoc/>
    public Task<DmsExtractionProposal> ProposeAsync(string text, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(text);
        return Task.FromResult(BuildProposal(text));
    }

    private static DmsExtractionProposal BuildProposal(string text)
    {
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        Add(fields, "invoice_number", InvoiceNumber(text));
        Add(fields, "document_date", FirstDate(text));
        Add(fields, "total_amount", Total(text));
        Add(fields, "currency", Currency(text));
        Add(fields, "vat_number", VatRegex.Match(text) is { Success: true } vat ? vat.Value : null);
        Add(fields, "iban", Iban(text));
        return new DmsExtractionProposal(DriverName, fields);
    }

    private static void Add(Dictionary<string, string> fields, string name, string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            fields[name] = value;
        }
    }

    private static string? InvoiceNumber(string text) =>
        InvoiceNumberRegex.Matches(text).Select(m => m.Groups["n"].Value).FirstOrDefault(n => n.Any(char.IsDigit));

    private static string? FirstDate(string text)
    {
        var iso = FirstValid(IsoDateRegex.Matches(text));
        var dayFirst = FirstValid(DayFirstDateRegex.Matches(text));
        return (iso, dayFirst) switch
        {
            (null, _) => dayFirst?.Date,
            (_, null) => iso.Date,
            _ => iso.Index < dayFirst.Index ? iso.Date : dayFirst.Date,
        };
    }

    private static FoundDate? FirstValid(MatchCollection matches)
    {
        foreach (Match match in matches)
        {
            var text = $"{match.Groups["y"].Value}-{match.Groups["m"].Value}-{match.Groups["d"].Value}";
            if (DateOnly.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                return new FoundDate(match.Index, date.ToString(DateFormat, CultureInfo.InvariantCulture));
            }
        }

        return null;
    }

    private static string? Total(string text)
    {
        var amounts = TotalRegex.Matches(text).Select(m => Amount(m.Groups["n"].Value)).Where(a => a is not null).ToList();
        return amounts.Count == 0 ? null : amounts[^1];
    }

    private static string? Amount(string raw)
    {
        var value = raw.Replace("'", string.Empty, StringComparison.Ordinal).TrimEnd('.', ',');
        var decimalAt = value.LastIndexOfAny(['.', ',']);
        var hasDecimals = false;
        if (decimalAt >= 0)
        {
            var separator = value[decimalAt];
            var mixed = value.Contains('.', StringComparison.Ordinal) && value.Contains(',', StringComparison.Ordinal);
            var repeated = value.IndexOf(separator, StringComparison.Ordinal) != decimalAt;
            hasDecimals = !repeated && (mixed || value.Length - decimalAt - 1 is 1 or 2);
        }

        var whole = hasDecimals ? value[..decimalAt] : value;
        var digits = new string([.. whole.Where(char.IsDigit)]);
        return (digits.Length, hasDecimals) switch
        {
            (0, _) => null,
            (_, true) => $"{digits}.{value[(decimalAt + 1)..]}",
            _ => digits,
        };
    }

    private static string? Currency(string text)
    {
        var match = CurrencyRegex.Match(text);
        return (match.Success, match.Groups["e"].Success) switch
        {
            (false, _) => null,
            (_, true) => "EUR",
            _ => match.Groups["c"].Value,
        };
    }

    private static string? Iban(string text) =>
        IbanRegex.Matches(text).Select(m => m.Value.Replace(" ", string.Empty, StringComparison.Ordinal)).FirstOrDefault(IsValidIban);

    private static bool IsValidIban(string iban)
    {
        if (iban.Length is < 15 or > 34)
        {
            return false;
        }

        var remainder = 0;
        foreach (var character in iban[4..] + iban[..4])
        {
            var number = char.IsDigit(character) ? character - '0' : character - 'A' + 10;
            remainder = (number > 9 ? (remainder * 100) + number : (remainder * 10) + number) % 97;
        }

        return remainder == 1;
    }

    private sealed record FoundDate(int Index, string Date);
}
