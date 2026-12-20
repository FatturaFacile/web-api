// <copyright file="UpdateArubaConfigurationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ArubaEInvoicing;
using FluentValidation;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Validates <see cref="UpdateArubaConfigurationCommand"/>.</summary>
public sealed class UpdateArubaConfigurationCommandValidator : AbstractValidator<UpdateArubaConfigurationCommand>
{
    private const int MaxCredential = 190;
    private const int CodiceDestinatarioLength = 7;
    private const int MaxVat = 20;
    private const int CountryLength = 2;

    /// <summary>Initializes a new instance of the <see cref="UpdateArubaConfigurationCommandValidator"/> class.</summary>
    public UpdateArubaConfigurationCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Environment is null)
            {
                context.AddFailure("environment", "The environment field is required.");
            }
            else if (!ArubaEnvironments.All.Contains(command.Environment, StringComparer.Ordinal))
            {
                context.AddFailure("environment", "The selected environment is invalid.");
            }

            if (command.Username is { Length: > MaxCredential })
            {
                context.AddFailure("username", "The username field must not be greater than 190 characters.");
            }

            if (command.Password is { Length: > MaxCredential })
            {
                context.AddFailure("password", "The password field must not be greater than 190 characters.");
            }

            if (command.CodiceDestinatario is { } code && (code.Length != CodiceDestinatarioLength || !code.All(char.IsAsciiLetterOrDigit)))
            {
                context.AddFailure("codice_destinatario", "The codice destinatario field must be 7 letters or digits.");
            }

            if (command.SenderVatCode.Value is { Length: > MaxVat })
            {
                context.AddFailure("sender_vat_code", "The sender vat code field must not be greater than 20 characters.");
            }

            if (command.SenderCountryCode is { } country && (country.Length != CountryLength || !country.All(char.IsAsciiLetter)))
            {
                context.AddFailure("sender_country_code", "The sender country code field must be 2 letters.");
            }

            if (command.Tier is { } tier && (tier < 0 || tier >= ArubaTier.All.Count))
            {
                context.AddFailure("tier", string.Create(CultureInfo.InvariantCulture, $"The tier field must be between 0 and {ArubaTier.All.Count - 1}."));
            }
        });
    }
}
