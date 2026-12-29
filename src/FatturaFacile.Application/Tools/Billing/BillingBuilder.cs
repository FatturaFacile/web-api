// <copyright file="BillingBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Application.Tools.Documents;
using FatturaFacile.Application.Tools.PaymentSlip;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>
/// Checks what was entered for an invoice or quote, calculates it and, for an invoice, builds its QR-bill. Texts are
/// rewritten with the characters that can be printed, so that the printed words are the ones in the QR code.
/// </summary>
internal static class BillingBuilder
{
    private const int AdditionalInformationLength = 140;
    private const string Switzerland = "CH";

    /// <summary>Checks and calculates.</summary>
    /// <param name="tool">The tool: invoice or quote.</param>
    /// <param name="input">What was entered.</param>
    /// <param name="title">The word for the document in its language.</param>
    /// <returns>The answer, the content to print and the payment part.</returns>
    public static BillingBuild Build(string tool, BillingInput input, string title)
    {
        List<string> issues = [];
        var totals = BillingCalculation.Calculate(input);
        var print = Print(input, totals, issues);
        CheckContent(input, totals, print.Number, issues);
        var invoice = BillingTools.IsInvoice(tool);
        var iban = IbanValidator.Normalize(input.Iban);
        var reference = invoice ? Reference(input, iban, print.Number, issues) : None();
        var printed = reference.Value.Length == 0 ? string.Empty : SwissQrBillSvgRenderer.FormatReference(reference.Type, reference.Value);
        var found = issues.Distinct(StringComparer.Ordinal).ToList();

        SwissQrBillRequest? bill = null;
        string? information = null;
        string? payload = null;
        if (invoice && found.Count == 0 && input.ClosedOn is null)
        {
            var message = Truncate($"{title} {print.Number}", AdditionalInformationLength);
            bill = new SwissQrBillRequest(iban, print.Sender, totals.Total, input.Currency!, print.Customer, reference.Type, reference.Value, message);
            var vat = input.VatEnabled ? print.VatNumber : null;
            var swico = SwicoBillingInformation.Build(print.Number, input.Date!.Value, vat, totals.VatRows, input.TermDays ?? 0);

            // Message and billing information share 140 characters; the structured part is never cut in the middle.
            information = message.Length + swico.Length <= AdditionalInformationLength ? swico : null;
            payload = QrBillRules.Payload(bill, information);
        }

        var result = new BillingDto(
            found,
            totals.Amounts,
            totals.VatRows,
            totals.Net,
            totals.Tax,
            totals.Total,
            input.Date?.AddDays(input.TermDays ?? 0),
            reference.Type,
            printed,
            payload,
            ToolFileNames.Pdf(title, print.Number));
        return new BillingBuild(result, print, bill, information);
    }

    private static PaymentSlipReference None() => new(QrBillReferenceTypes.None, string.Empty, Issue: null);

    private static PaymentSlipReference Reference(BillingInput input, string iban, string number, List<string> issues)
    {
        var account = iban switch
        {
            "" => PaymentSlipIssues.IbanMissing,
            _ when !IbanValidator.IsValid(iban) => PaymentSlipIssues.IbanInvalid,
            _ when !IbanValidator.IsSwissOrLiechtensteinIban(iban) => PaymentSlipIssues.IbanCountry,
            _ => null,
        };
        if (account is not null)
        {
            // Which reference an account takes is only known once the account is valid.
            issues.Add(account);
            return None();
        }

        var reference = BillingReference.For(input.Reference, number, IbanValidator.IsSwissQrIban(iban));
        if (reference.Issue is not null)
        {
            issues.Add(reference.Issue);
        }

        return reference;
    }

    private static void CheckContent(BillingInput input, BillingTotals totals, string number, List<string> issues)
    {
        if (!number.Any(char.IsAsciiLetterOrDigit))
        {
            issues.Add(BillingIssues.NumberMissing);
        }

        if (input.Date is null)
        {
            issues.Add(BillingIssues.DateMissing);
        }

        if ((input.Lines ?? []).Any(line => line.UnitPrice is not null && line.Quantity is null))
        {
            issues.Add(BillingIssues.LineIncomplete);
        }

        if (totals.Total <= 0m)
        {
            issues.Add(BillingIssues.NoAmount);
        }

        if (totals.Total > BillingLimits.MaximumTotal)
        {
            issues.Add(BillingIssues.TooLarge);
        }
    }

    private static BillingPrint Print(BillingInput input, BillingTotals totals, List<string> issues)
    {
        var sender = Address(input.Sender, requireStreet: true, BillingIssues.SenderIncomplete, issues);
        var customer = Address(input.Customer, requireStreet: false, BillingIssues.CustomerIncomplete, issues);
        var contact = string.Join(" \u00B7 ", new[] { Text(input.SenderEmail, 120, issues), Text(input.SenderPhone, 40, issues) }.Where(part => part.Length > 0));
        var vatNumber = input.VatEnabled ? Text(input.VatNumber, 40, issues) : string.Empty;
        var number = Text(input.Number, BillingLimits.NumberLength, issues);
        var lines = (input.Lines ?? [])
            .Select((line, index) => new BillingPrintLine(
                Block(line.Description, issues),
                line.Quantity,
                line.UnitPrice,
                input.VatEnabled ? line.VatRate ?? 0m : 0m,
                totals.Amounts[index]))
            .Where(line => line.Description.Count > 0 || line.Amount is not null)
            .ToList();
        return new BillingPrint(sender, contact, vatNumber, customer, number, lines, Block(input.Notes, issues));
    }

    private static SwissQrBillAddress Address(PaymentSlipPartyInput? party, bool requireStreet, string incomplete, List<string> issues)
    {
        if (string.IsNullOrWhiteSpace(party?.Name) || string.IsNullOrWhiteSpace(party.PostalCode) || string.IsNullOrWhiteSpace(party.Town)
            || (requireStreet && string.IsNullOrWhiteSpace(party.Street)))
        {
            issues.Add(incomplete);
        }

        var country = (string.IsNullOrWhiteSpace(party?.Country) ? Switzerland : party.Country.Trim()).ToUpperInvariant();
        if (country.Length != 2 || !country.All(char.IsAsciiLetterUpper))
        {
            issues.Add(PaymentSlipIssues.CountryInvalid);
        }

        return new SwissQrBillAddress(
            Text(party?.Name, 70, issues),
            Text(party?.Street, 70, issues),
            Text(party?.HouseNumber, 16, issues),
            Text(party?.PostalCode, 16, issues),
            Text(party?.Town, 35, issues),
            country);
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

    private static IReadOnlyList<string> Block(string? value, List<string> issues)
    {
        var lines = ToolMultilineText.Lines(value);
        if (lines is null)
        {
            issues.Add(PaymentSlipIssues.CharactersUnsupported);
            return [];
        }

        return lines;
    }

    private static string Truncate(string value, int length) => value.Length > length ? value[..length] : value;
}
