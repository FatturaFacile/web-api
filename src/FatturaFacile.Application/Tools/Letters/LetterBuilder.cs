// <copyright file="LetterBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.Tools.Documents;
using FatturaFacile.Application.Tools.PaymentSlip;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Checks what was entered for a letter and rewrites it with the characters that can be printed.</summary>
internal static class LetterBuilder
{
    private const string Switzerland = "CH";

    /// <summary>Checks a letter.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="title">The word for "letter" in the language of the letter.</param>
    /// <returns>The answer and the content to print.</returns>
    public static (LetterDto Letter, LetterPrint Print) Build(LetterInput input, string title)
    {
        List<string> issues = [];
        if (string.IsNullOrWhiteSpace(input.Sender?.Name))
        {
            issues.Add(LetterIssues.SenderIncomplete);
        }

        var recipient = input.Recipient;
        if (string.IsNullOrWhiteSpace(recipient?.Name) || string.IsNullOrWhiteSpace(recipient.PostalCode) || string.IsNullOrWhiteSpace(recipient.Town))
        {
            issues.Add(LetterIssues.RecipientIncomplete);
        }

        if (input.Date is null)
        {
            issues.Add(LetterIssues.DateMissing);
        }

        if (string.IsNullOrWhiteSpace(input.Subject) && string.IsNullOrWhiteSpace(input.Body))
        {
            issues.Add(LetterIssues.ContentMissing);
        }

        var print = Print(input, issues);
        var found = issues.Distinct(StringComparer.Ordinal).ToList();
        var date = input.Date?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        return (new LetterDto(found, ToolFileNames.Pdf(title, print.Recipient.Name, date)), print);
    }

    private static LetterPrint Print(LetterInput input, List<string> issues)
    {
        var sender = Address(input.Sender, issues);
        var contact = string.Join(" \u00B7 ", new[] { Text(input.SenderEmail, issues), Text(input.SenderPhone, issues) }.Where(part => part.Length > 0));
        var recipient = Address(input.Recipient, issues);
        var body = ToolMultilineText.Lines(input.Body);
        if (body is null)
        {
            issues.Add(PaymentSlipIssues.CharactersUnsupported);
        }

        return new LetterPrint(
            sender,
            contact,
            recipient,
            Text(input.Place, issues),
            Text(input.Subject, issues),
            Text(input.Salutation, issues),
            body ?? [],
            Text(input.Closing, issues),
            Text(input.Signature, issues));
    }

    private static SwissQrBillAddress Address(PaymentSlipPartyInput? party, List<string> issues)
    {
        var country = (string.IsNullOrWhiteSpace(party?.Country) ? Switzerland : party.Country.Trim()).ToUpperInvariant();
        if (country.Length != 2 || !country.All(char.IsAsciiLetterUpper))
        {
            issues.Add(PaymentSlipIssues.CountryInvalid);
        }

        return new SwissQrBillAddress(
            Text(party?.Name, issues),
            Text(party?.Street, issues),
            Text(party?.HouseNumber, issues),
            Text(party?.PostalCode, issues),
            Text(party?.Town, issues),
            country);
    }

    private static string Text(string? value, List<string> issues)
    {
        var text = ToolLatinText.Transliterate(value);
        if (text is null)
        {
            issues.Add(PaymentSlipIssues.CharactersUnsupported);
            return string.Empty;
        }

        return text;
    }
}
