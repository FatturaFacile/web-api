// <copyright file="SaveCustomsSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Customs;
using FluentValidation;

namespace FatturaFacile.Application.Customs;

/// <summary>Validates <see cref="SaveCustomsSettingsCommand"/>.</summary>
public sealed partial class SaveCustomsSettingsCommandValidator : AbstractValidator<SaveCustomsSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCustomsSettingsCommandValidator"/> class.</summary>
    public SaveCustomsSettingsCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    [GeneratedRegex("^[0-9]{1,8}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex AccountPattern { get; }

    private static void Validate(SaveCustomsSettingsCommand command, ValidationContext<SaveCustomsSettingsCommand> context)
    {
        CustomsChecks.OneOf(context, "channel", command.Channel, CustomsChannels.All);
        if (command.AutoRetrieve is { HasValue: true, Value: null })
        {
            CustomsChecks.Required(context, "auto_retrieve");
        }

        CustomsChecks.Text(context, "trader_identification_number", command.TraderIdentificationNumber, 17);
        CustomsChecks.Range(context, "declarant_number", command.DeclarantNumber.Value, 0, 999_999);
        CustomsChecks.Text(context, "declarant_name", command.DeclarantName, 35);
        CustomsChecks.Text(context, "declarant_street", command.DeclarantStreet, 35);
        CustomsChecks.Text(context, "declarant_postal_code", command.DeclarantPostalCode, 9);
        CustomsChecks.Text(context, "declarant_city", command.DeclarantCity, 35);
        CustomsChecks.Country(context, "declarant_country", command.DeclarantCountry.Value);
        Account(context, "customs_account", command.CustomsAccount);
        Account(context, "vat_account", command.VatAccount);
        CustomsChecks.Text(context, "vat_number", command.VatNumber, 12);
        CustomsChecks.Range(context, "receipt_role", command.ReceiptRole.Value, 0, 2);
    }

    private static void Account(ValidationContext<SaveCustomsSettingsCommand> context, string field, Optional<string?> value)
    {
        if (value.Value is { } text && !AccountPattern.IsMatch(text))
        {
            context.AddFailure(field, $"The {CustomsChecks.Label(field)} field must be between 1 and 8 digits.");
        }
    }
}
