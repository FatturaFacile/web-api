// <copyright file="SaveContactAddressCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Addresses;

/// <summary>
/// Validates <see cref="SaveContactAddressCommand"/> with the rules of Laravel "ContactAddressRequest": the type, street,
/// postal code, city and country are required on creation and "sometimes" on update.
/// </summary>
public sealed partial class SaveContactAddressCommandValidator : OptionalFieldValidator<SaveContactAddressCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveContactAddressCommandValidator"/> class.
    /// </summary>
    public SaveContactAddressCommandValidator()
    {
        RequiredChoice(c => c.Type, "type", ContactAddressTypes.All, c => c.AddressId is null);
        Text(c => c.Label, "label", ContactAddress.LabelMaxLength);
        Text(c => c.RecipientName, "recipient_name", ContactAddress.TextMaxLength);
        RequiredText(c => c.Street, "street", ContactAddress.TextMaxLength, c => IsPresentOrCreate(c, c.Street.HasValue));
        Text(c => c.HouseNumber, "house_number", ContactAddress.CodeMaxLength);
        RequiredText(c => c.PostalCode, "postal_code", ContactAddress.CodeMaxLength, c => IsPresentOrCreate(c, c.PostalCode.HasValue));
        RequiredText(c => c.City, "city", ContactAddress.TextMaxLength, c => IsPresentOrCreate(c, c.City.HasValue));
        Text(c => c.StateCanton, "state_canton", ContactAddress.StateMaxLength);
        _ = RuleFor(c => c.Country.Value)
            .Must(country => country is not null && CountryPattern.IsMatch(country))
            .WithMessage("The country field must be 2 characters.")
            .When(c => IsPresentOrCreate(c, c.Country.HasValue))
            .OverridePropertyName("country");
    }

    [GeneratedRegex("^[A-Za-z]{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CountryPattern { get; }

    private static bool IsPresentOrCreate(SaveContactAddressCommand command, bool present) => command.AddressId is null || present;
}
