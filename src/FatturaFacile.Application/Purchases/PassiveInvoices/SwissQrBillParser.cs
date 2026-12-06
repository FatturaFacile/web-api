// <copyright file="SwissQrBillParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Decodes the text payload of a Swiss QR-bill (SIX Swiss Payment Standards, SPC 0200; Laravel "SwissQrBillParserService
/// ::parsePayload"). Scanning images and PDFs is not part of the endpoint: the client sends the decoded text.
/// </summary>
public static partial class SwissQrBillParser
{
    /// <summary>
    /// The code of the error raised for a payload that is not a Swiss QR-bill.
    /// </summary>
    public const string InvalidPayloadCode = "invalid_qr_bill";

    private const int MinimumLines = 31;
    private const int CreditorOffset = 4;

    [GeneratedRegex(@"\r\n|\r|\n", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LineBreak { get; }

    [GeneratedRegex(@"^\d{1,9}\.\d{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex AmountPattern { get; }

    /// <summary>
    /// Reads a QR-bill payload.
    /// </summary>
    /// <param name="payload">The text of the QR code.</param>
    /// <returns>The bill, with the violations of the standard it carries.</returns>
    /// <exception cref="BusinessRuleViolationException">The payload is not a Swiss QR-bill at all (code "invalid_qr_bill").</exception>
    public static ParsedQrBill Parse(string payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        var lines = LineBreak.Split(payload.Trim('\r', '\n'));
        if (lines.Length < MinimumLines || !string.Equals(lines[0].Trim(), "SPC", StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException(InvalidPayloadCode, "The text is not a Swiss QR-bill (SPC).");
        }

        string Line(int index) => index < lines.Length ? lines[index].Trim() : string.Empty;
        var errors = new List<string>();
        if (!string.Equals(Line(1), "0200", StringComparison.Ordinal))
        {
            errors.Add("unsupported_version");
        }

        if (!string.Equals(Line(2), "1", StringComparison.Ordinal))
        {
            errors.Add("unsupported_coding");
        }

        if (!string.Equals(Line(30), "EPD", StringComparison.Ordinal))
        {
            errors.Add("missing_trailer");
        }

        var iban = IbanChecks.Normalize(Line(3));
        var referenceType = Line(27);
        var reference = Line(28).Length > 0 ? string.Concat(Line(28).Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant() : null;
        if (!QrBillReferenceTypes.All.Contains(referenceType, StringComparer.Ordinal))
        {
            errors.Add("invalid_reference_type");
        }
        else
        {
            var check = QrBillChecks.CheckReference(iban, IsNone(referenceType) ? null : reference);
            if (!string.Equals(check.Type, referenceType, StringComparison.Ordinal))
            {
                errors.Add("invalid_reference");
            }

            errors.AddRange(check.Errors);
        }

        var amount = ReadAmount(Line(18), errors);
        var currency = Line(19).ToUpperInvariant();
        if (currency is not ("CHF" or "EUR"))
        {
            errors.Add("invalid_currency");
        }

        var name = Field(lines, CreditorOffset + 1);
        var country = Field(lines, CreditorOffset + 6);
        if (name is null || country is null)
        {
            errors.Add("missing_creditor_address");
        }

        return new ParsedQrBill(
            iban,
            IbanChecks.IsValidQrIban(iban),
            name,
            country,
            amount,
            currency,
            referenceType,
            IsNone(referenceType) ? null : reference,
            Line(29).Length > 0 ? Line(29) : null,
            [.. errors.Distinct(StringComparer.Ordinal)]);
    }

    private static bool IsNone(string referenceType) => string.Equals(referenceType, QrBillReferenceTypes.None, StringComparison.Ordinal);

    private static decimal? ReadAmount(string text, List<string> errors)
    {
        if (text.Length == 0)
        {
            return null;
        }

        if (!AmountPattern.IsMatch(text))
        {
            errors.Add("invalid_amount");
            return null;
        }

        return decimal.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture);
    }

    private static string? Field(string[] lines, int index)
    {
        var value = index < lines.Length ? lines[index].Trim() : string.Empty;
        return value.Length == 0 ? null : value;
    }
}
