// <copyright file="QrContentBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Common.Validation;

namespace FatturaFacile.Application.Tools.QrGenerator;

/// <summary>Builds the text of a QR code in the formats phones and banking applications read.</summary>
public static partial class QrContentBuilder
{
    /// <summary>The largest EPC069-12 content, in bytes.</summary>
    public const int EpcMaximumBytes = 331;

    private const decimal MinimumAmount = 0.01m;
    private const decimal MaximumAmount = 999_999_999.99m;
    private const string OpenNetwork = "nopass";

    // A scheme followed by "//", or one of the schemes without an authority: "example.com:8080" is not one.
    [GeneratedRegex(@"^(?:[a-z][a-z0-9+.\-]*://|(?:mailto|tel|sms|geo|bitcoin):)", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SchemePattern { get; }

    [GeneratedRegex(@"^[A-Z]{6}[A-Z0-9]{2}(?:[A-Z0-9]{3})?\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BicPattern { get; }

    /// <summary>Builds the content.</summary>
    /// <param name="input">What was entered.</param>
    /// <returns>The content, or what is missing or wrong.</returns>
    public static QrContentDto Build(QrContentInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        List<string> issues = [];
        var payload = input.Kind switch
        {
            QrContentKinds.Web => Web(input.WebAddress, issues),
            QrContentKinds.Text => Free(input.Text, issues),
            QrContentKinds.Wifi => Wifi(input, issues),
            QrContentKinds.Email => Email(input, issues),
            QrContentKinds.Phone => Telephone(input.Phone, issues),
            QrContentKinds.Sms => Sms(input, issues),
            _ => Epc(input, issues),
        };
        return new QrContentDto(issues.Count == 0 ? payload : null, issues);
    }

    private static string Web(string? address, List<string> issues)
    {
        var value = (address ?? string.Empty).Trim();
        if (value.Length == 0)
        {
            issues.Add(QrContentIssues.Empty);
        }
        else if (value.Any(char.IsWhiteSpace))
        {
            issues.Add(QrContentIssues.AddressInvalid);
        }

        return SchemePattern.IsMatch(value) ? value : "https://" + value;
    }

    private static string Free(string? text, List<string> issues)
    {
        var value = (text ?? string.Empty).ReplaceLineEndings("\n");
        if (string.IsNullOrWhiteSpace(value))
        {
            issues.Add(QrContentIssues.Empty);
        }

        return value;
    }

    private static string Wifi(QrContentInput input, List<string> issues)
    {
        var security = input.Security ?? "WPA";
        var open = string.Equals(security, OpenNetwork, StringComparison.Ordinal);
        if (string.IsNullOrWhiteSpace(input.Ssid))
        {
            issues.Add(QrContentIssues.SsidMissing);
        }

        if (!open && string.IsNullOrEmpty(input.Password))
        {
            issues.Add(QrContentIssues.PasswordMissing);
        }

        var password = open ? string.Empty : $"P:{EscapeWifi(input.Password)};";
        var hidden = input.Hidden ? "H:true;" : string.Empty;
        return $"WIFI:T:{security};S:{EscapeWifi(input.Ssid)};{password}{hidden};";
    }

    private static string EscapeWifi(string? value)
    {
        var escaped = new StringBuilder();
        foreach (var character in value ?? string.Empty)
        {
            if ("\\;,:\"".Contains(character, StringComparison.Ordinal))
            {
                _ = escaped.Append('\\');
            }

            _ = escaped.Append(character);
        }

        return escaped.ToString();
    }

    private static string Email(QrContentInput input, List<string> issues)
    {
        var recipient = (input.Recipient ?? string.Empty).Trim();
        if (recipient.Length == 0)
        {
            issues.Add(QrContentIssues.Empty);
        }
        else if (!ToolEmails.IsValid(recipient))
        {
            issues.Add(QrContentIssues.EmailInvalid);
        }

        var parameters = new[] { ("subject", input.Subject?.Trim()), ("body", input.Text?.ReplaceLineEndings("\r\n")) }
            .Where(p => !string.IsNullOrEmpty(p.Item2))
            .Select(p => $"{p.Item1}={Uri.EscapeDataString(p.Item2!)}");
        var query = string.Join('&', parameters);
        var address = Uri.EscapeDataString(recipient).Replace("%40", "@", StringComparison.Ordinal);
        return query.Length == 0 ? "mailto:" + address : $"mailto:{address}?{query}";
    }

    private static string Dialled(string? phone, List<string> issues)
    {
        var number = string.Concat((phone ?? string.Empty).Where(c => char.IsAsciiDigit(c) || c == '+'));
        if (string.IsNullOrWhiteSpace(phone))
        {
            issues.Add(QrContentIssues.Empty);
        }
        else if (!number.Any(char.IsAsciiDigit))
        {
            issues.Add(QrContentIssues.PhoneInvalid);
        }

        return number;
    }

    private static string Telephone(string? phone, List<string> issues) => "tel:" + Dialled(phone, issues);

    private static string Sms(QrContentInput input, List<string> issues) =>
        $"SMSTO:{Dialled(input.Phone, issues)}:{(input.Text ?? string.Empty).ReplaceLineEndings("\n")}";

    private static string Epc(QrContentInput input, List<string> issues)
    {
        var name = OneLine(input.Name);
        var iban = IbanValidator.Normalize(input.Iban);
        var bic = OneLine(input.Bic).Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        if (name.Length == 0 && iban.Length == 0)
        {
            issues.Add(QrContentIssues.Empty);
            return string.Empty;
        }

        CheckTransfer(name, iban, bic, input.Amount, issues);
        var amount = input.Amount is { } value ? "EUR" + value.ToString("0.00", CultureInfo.InvariantCulture) : string.Empty;

        // Service tag, version, UTF-8, SEPA credit transfer, BIC, name, IBAN, amount, purpose, reference, message.
        string[] lines = ["BCD", "002", "1", "SCT", bic, name, iban, amount, string.Empty, string.Empty, OneLine(input.Remittance)];
        var payload = string.Join('\n', lines).TrimEnd('\n');
        if (Encoding.UTF8.GetByteCount(payload) > EpcMaximumBytes)
        {
            issues.Add(QrContentIssues.TooLong);
        }

        return payload;
    }

    private static void CheckTransfer(string name, string iban, string bic, decimal? amount, List<string> issues)
    {
        if (name.Length == 0)
        {
            issues.Add(QrContentIssues.NameMissing);
        }

        if (!IbanValidator.IsValid(iban))
        {
            issues.Add(QrContentIssues.IbanInvalid);
        }

        if (bic.Length > 0 && !BicPattern.IsMatch(bic))
        {
            issues.Add(QrContentIssues.BicInvalid);
        }

        if (amount is { } value && (value < MinimumAmount || value > MaximumAmount || decimal.Round(value, 2, MidpointRounding.ToZero) != value))
        {
            issues.Add(QrContentIssues.AmountInvalid);
        }
    }

    private static string OneLine(string? value) => (value ?? string.Empty).ReplaceLineEndings(" ").Trim();
}
