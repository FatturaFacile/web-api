// <copyright file="PaymentFlowRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>
/// The rules of the flows (Laravel "PaymentFlowRules"): the debtor and creditor IBANs, the currencies, the CUC, the amounts, the
/// character set and the structured references. The result maps a field path to its messages.
/// </summary>
public static partial class PaymentFlowRules
{
    private const int NameMaxLength = 70;
    private const int RemittanceMaxLength = 140;
    private const decimal MaxAmount = 999_999_999.99m;

    private static readonly string[] SepaCountries =
    [
        "AD", "AT", "BE", "BG", "CH", "CY", "CZ", "DE", "DK", "EE", "ES", "FI", "FR", "GB", "GR", "HR", "HU", "IE", "IS",
        "IT", "LI", "LT", "LU", "LV", "MC", "MT", "NL", "NO", "PL", "PT", "RO", "SE", "SI", "SK", "SM", "VA",
    ];

    [GeneratedRegex("^[A-Z0-9]{8}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CucPattern { get; }

    [GeneratedRegex("^[A-Za-z0-9 .,;:'+\\-/()?*\\[\\]{}\\\\`´~!\"#%&<>=@_$£À-ÿ]*$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Charset { get; }

    /// <summary>Checks the payments of a file.</summary>
    /// <param name="flow">The flow.</param>
    /// <param name="debtorIban">The IBAN of the account that pays.</param>
    /// <param name="lines">The payments, with normalized IBANs and currencies.</param>
    /// <param name="cuc">The CUC.</param>
    /// <returns>The issues, empty when the file can be made.</returns>
    public static IDictionary<string, List<string>> Check(PaymentFlowDefinition flow, string debtorIban, IReadOnlyList<PaymentFlowLineInput> lines, string? cuc)
    {
        ArgumentNullException.ThrowIfNull(flow);
        ArgumentNullException.ThrowIfNull(debtorIban);
        ArgumentNullException.ThrowIfNull(lines);
        var issues = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        CheckDebtor(issues, flow, IbanChecks.Normalize(debtorIban));
        if (flow.RequiresCuc && string.IsNullOrEmpty(cuc))
        {
            Add(issues, "cuc", "The CBI flow needs the CUC (CBI unique code) of the company.");
        }
        else if (!string.IsNullOrEmpty(cuc) && !CucPattern.IsMatch(cuc))
        {
            Add(issues, "cuc", "The CUC must be 8 letters or digits.");
        }

        for (var index = 0; index < lines.Count; index++)
        {
            CheckLine(issues, flow, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".", lines[index]);
        }

        if (lines.Select(l => l.Currency).Distinct(StringComparer.Ordinal).Skip(1).Any())
        {
            Add(issues, "lines", "All the payments of a file must be in the same currency.");
        }

        return issues;
    }

    private static void Add(IDictionary<string, List<string>> issues, string path, string message)
    {
        if (!issues.TryGetValue(path, out var messages))
        {
            issues[path] = messages = [];
        }

        messages.Add(message);
    }

    private static void CheckDebtor(IDictionary<string, List<string>> issues, PaymentFlowDefinition flow, string iban)
    {
        if (!IbanChecks.IsChecksumValid(iban))
        {
            Add(issues, "bank_account_id", "The IBAN of the account to debit is not valid.");
        }
        else if (flow.RequiresCuc && !iban.StartsWith("IT", StringComparison.Ordinal))
        {
            Add(issues, "bank_account_id", "The account to debit must be an IT account for this flow.");
        }
        else if (flow.IsSwiss && !iban.StartsWith("CH", StringComparison.Ordinal) && !iban.StartsWith("LI", StringComparison.Ordinal))
        {
            Add(issues, "bank_account_id", "The account to debit must be a CH/LI account for this flow.");
        }
    }

    private static void CheckLine(IDictionary<string, List<string>> issues, PaymentFlowDefinition flow, string prefix, PaymentFlowLineInput line)
    {
        var currency = line.Currency ?? string.Empty;
        if (!flow.Currencies.Contains(currency, StringComparer.Ordinal))
        {
            Add(issues, prefix + "currency", $"The currency {currency} is not allowed for this flow.");
        }

        var amount = line.Amount ?? 0m;
        if (amount < 0.01m || amount > MaxAmount || decimal.Round(amount, 2, MidpointRounding.ToZero) != amount)
        {
            Add(issues, prefix + "amount", "The amount must be between 0.01 and 999999999.99 with at most two decimals.");
        }

        var iban = line.RecipientIban ?? string.Empty;
        if (!IbanChecks.IsChecksumValid(iban))
        {
            Add(issues, prefix + "recipient_iban", "The IBAN of the recipient is not valid.");
        }
        else if (!flow.IsSwiss && !SepaCountries.Contains(iban[..2], StringComparer.Ordinal))
        {
            Add(issues, prefix + "recipient_iban", $"The country {iban[..2]} is not part of the SEPA area.");
        }

        CheckTexts(issues, prefix, line);
    }

    private static void CheckTexts(IDictionary<string, List<string>> issues, string prefix, PaymentFlowLineInput line)
    {
        var name = line.RecipientName ?? string.Empty;
        var remittance = line.RemittanceReference ?? string.Empty;
        if (name.Length > NameMaxLength)
        {
            Add(issues, prefix + "recipient_name", "The recipient name is longer than 70 characters.");
        }

        if (!Charset.IsMatch(name))
        {
            Add(issues, prefix + "recipient_name", "The text has characters a payment file does not allow.");
        }

        if (!Charset.IsMatch(remittance))
        {
            Add(issues, prefix + "remittance_reference", "The text has characters a payment file does not allow.");
        }

        if (remittance.Length > RemittanceMaxLength)
        {
            Add(issues, prefix + "remittance_reference", "The remittance information is longer than 140 characters.");
        }

        var reference = (line.StructuredCreditorRef ?? string.Empty).Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        if (reference.Length > 0 && !(reference.All(char.IsAsciiDigit) ? QrBillChecks.IsValidQrReference(reference) : QrBillChecks.IsValidCreditorReference(reference)))
        {
            Add(issues, prefix + "structured_creditor_ref", "The structured reference is neither a valid QR reference nor an ISO 11649 reference.");
        }
    }
}
