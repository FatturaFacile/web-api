// <copyright file="QrBillRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Turns validated QR-bill fields into a slip, enforcing every rule that decides whether a bank accepts it: the IBAN family
/// against the reference type, the amount range and the length of the additional information.
/// </summary>
public static class QrBillRules
{
    private const decimal MinimumAmount = 0.01m;
    private const int AdditionalInformationMaxLength = 140;

    /// <summary>
    /// Builds the request of a slip.
    /// </summary>
    /// <param name="command">The validated fields.</param>
    /// <returns>The request, with the account and the reference normalized.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">A rule is violated.</exception>
    public static SwissQrBillRequest Build(GenerateQrBillCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var account = IbanValidator.Normalize(command.Iban);
        var reference = (command.Reference ?? string.Empty).Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        decimal? amount = command.Amount is null ? null : decimal.Parse(command.Amount, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
        var creditor = Address(command.Creditor!);
        var debtor = command.Debtor is null ? null : Address(command.Debtor);

        if (!IbanValidator.IsSwissOrLiechtensteinIban(account))
        {
            throw SwissFiscalErrors.InvalidQrBill("the creditor IBAN must be a valid CH or LI IBAN");
        }

        if (amount < MinimumAmount)
        {
            throw SwissFiscalErrors.InvalidQrBill("the amount must be between 0.01 and 999999999.99");
        }

        CheckReference(command.ReferenceType!, reference, IbanValidator.IsSwissQrIban(account));
        return (command.Message?.Length ?? 0) + (command.BillInformation?.Length ?? 0) > AdditionalInformationMaxLength
            ? throw SwissFiscalErrors.InvalidQrBill("message and billing information together exceed 140 characters")
            : new SwissQrBillRequest(account, creditor, amount, command.Currency!, debtor, command.ReferenceType!, reference, command.Message);
    }

    /// <summary>
    /// Builds the content of the Swiss QR code: one field per line, the billing information last when stated.
    /// </summary>
    /// <param name="request">The slip.</param>
    /// <param name="billInformation">The billing information.</param>
    /// <returns>The payload.</returns>
    public static string Payload(SwissQrBillRequest request, string? billInformation)
    {
        var payload = SwissQrBillPayloadBuilder.Build(request).Replace(SwissQrBillPayloadBuilder.Separator, "\n", StringComparison.Ordinal);
        var information = (billInformation ?? string.Empty).Replace('\r', ' ').Replace('\n', ' ').Trim();
        return information.Length == 0 ? payload : payload + "\n" + information;
    }

    private static void CheckReference(string type, string reference, bool isQrAccount)
    {
        var problem = type switch
        {
            QrBillReferenceTypes.QrReference when !isQrAccount => "a QR reference requires a QR-IBAN",
            QrBillReferenceTypes.QrReference when !QrBillChecks.IsValidQrReference(reference) => "the QR reference must have 27 digits and a valid check digit",
            QrBillReferenceTypes.CreditorReference when isQrAccount => "a creditor reference (SCOR) requires a regular IBAN, not a QR-IBAN",
            QrBillReferenceTypes.CreditorReference when !QrBillChecks.IsValidCreditorReference(reference) => "the creditor reference must be a valid ISO 11649 reference",
            QrBillReferenceTypes.None when isQrAccount => "a QR-IBAN requires a QR reference",
            QrBillReferenceTypes.None when reference.Length > 0 => "reference type NON must not carry a reference",
            _ => null,
        };
        if (problem is not null)
        {
            throw SwissFiscalErrors.InvalidQrBill(problem);
        }
    }

    private static SwissQrBillAddress Address(QrBillParty party)
    {
        var country = party.Country!.ToUpperInvariant();
        return country.All(char.IsAsciiLetterUpper)
            ? new SwissQrBillAddress(party.Name!, party.Street, party.BuildingNumber, party.PostalCode!, party.Town!, country)
            : throw SwissFiscalErrors.InvalidQrBill("the country must be a two-letter ISO 3166 code");
    }
}
