// <copyright file="PaymentSlipBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>
/// Turns what was entered into a QR-bill. Texts are rewritten with the characters the slip can print, so that the printed
/// words are the ones in the QR code.
/// </summary>
internal static class PaymentSlipBuilder
{
    private const decimal MinimumAmount = 0.01m;
    private const decimal MaximumAmount = 999_999_999.99m;
    private const string Switzerland = "CH";

    /// <summary>Checks the input and builds the slip.</summary>
    /// <param name="input">What was entered.</param>
    /// <returns>The description of the slip, and the request to print when nothing is wrong.</returns>
    public static (PaymentSlipDto Slip, SwissQrBillRequest? Request) Build(PaymentSlipInput input)
    {
        List<string> issues = [];
        var creditor = Address(input.Creditor, PaymentSlipIssues.CreditorIncomplete, issues);
        var debtor = IsEmpty(input.Debtor) ? null : Address(input.Debtor, PaymentSlipIssues.DebtorIncomplete, issues);
        var iban = IbanValidator.Normalize(input.Iban);
        var accountIssue = AccountIssue(iban);
        if (accountIssue is not null)
        {
            issues.Add(accountIssue);
        }

        if (input.Amount is { } amount && (amount < MinimumAmount || amount > MaximumAmount || decimal.Round(amount, 2, MidpointRounding.ToZero) != amount))
        {
            issues.Add(PaymentSlipIssues.AmountInvalid);
        }

        var message = Text(input.Message, 140, issues);

        // Which reference an account takes is only known once the account is valid.
        var reference = accountIssue is null
            ? PaymentSlipReference.For(input.Reference, input.AutoReference, IbanValidator.IsSwissQrIban(iban))
            : new PaymentSlipReference(QrBillReferenceTypes.None, string.Empty, Issue: null);
        if (reference.Issue is not null)
        {
            issues.Add(reference.Issue);
        }

        var printed = reference.Value.Length == 0 ? string.Empty : SwissQrBillSvgRenderer.FormatReference(reference.Type, reference.Value);
        var found = issues.Distinct(StringComparer.Ordinal).ToList();
        if (found.Count > 0)
        {
            return (new PaymentSlipDto(found, reference.Type, printed, Payload: null), null);
        }

        var request = new SwissQrBillRequest(iban, creditor, input.Amount, input.Currency ?? "CHF", debtor, reference.Type, reference.Value, message.Length == 0 ? null : message);
        return (new PaymentSlipDto(found, reference.Type, printed, QrBillRules.Payload(request, billInformation: null)), request);
    }

    private static string? AccountIssue(string iban) => iban switch
    {
        "" => PaymentSlipIssues.IbanMissing,
        _ when !IbanValidator.IsValid(iban) => PaymentSlipIssues.IbanInvalid,
        _ when !IbanValidator.IsSwissOrLiechtensteinIban(iban) => PaymentSlipIssues.IbanCountry,
        _ => null,
    };

    private static bool IsEmpty(PaymentSlipPartyInput? party) =>
        party is null || new[] { party.Name, party.Street, party.HouseNumber, party.PostalCode, party.Town }.All(string.IsNullOrWhiteSpace);

    private static SwissQrBillAddress Address(PaymentSlipPartyInput? party, string incomplete, List<string> issues)
    {
        var name = Text(party?.Name, 70, issues);
        var postalCode = Text(party?.PostalCode, 16, issues);
        var town = Text(party?.Town, 35, issues);
        if (string.IsNullOrWhiteSpace(party?.Name) || string.IsNullOrWhiteSpace(party.PostalCode) || string.IsNullOrWhiteSpace(party.Town))
        {
            issues.Add(incomplete);
        }

        var country = (string.IsNullOrWhiteSpace(party?.Country) ? Switzerland : party.Country.Trim()).ToUpperInvariant();
        if (country.Length != 2 || !country.All(char.IsAsciiLetterUpper))
        {
            issues.Add(PaymentSlipIssues.CountryInvalid);
        }

        return new SwissQrBillAddress(name, Text(party?.Street, 70, issues), Text(party?.HouseNumber, 16, issues), postalCode, town, country);
    }

    private static string Text(string? value, int maximum, List<string> issues)
    {
        // Rewriting can lengthen a text ("€" becomes "EUR"), so the limit is checked afterwards.
        var text = ToolLatinText.Transliterate(value);
        if (text is null)
        {
            issues.Add(PaymentSlipIssues.CharactersUnsupported);
            return string.Empty;
        }

        if (text.Length > maximum)
        {
            issues.Add(PaymentSlipIssues.TextTooLong);
        }

        return text;
    }
}
