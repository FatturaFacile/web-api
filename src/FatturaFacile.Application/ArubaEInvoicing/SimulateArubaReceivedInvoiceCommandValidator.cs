// <copyright file="SimulateArubaReceivedInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Validates <see cref="SimulateArubaReceivedInvoiceCommand"/>.</summary>
public sealed class SimulateArubaReceivedInvoiceCommandValidator : AbstractValidator<SimulateArubaReceivedInvoiceCommand>
{
    private const int CountryLength = 2;
    private const int MaxCode = 20;

    /// <summary>Initializes a new instance of the <see cref="SimulateArubaReceivedInvoiceCommandValidator"/> class.</summary>
    public SimulateArubaReceivedInvoiceCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Country is { } country)
            {
                if (country.Length != CountryLength)
                {
                    context.AddFailure("country_receiver", "The country receiver field must be 2 characters.");
                }

                if (!country.All(char.IsAsciiLetter))
                {
                    context.AddFailure("country_receiver", "The country receiver field must only contain letters.");
                }
            }

            if (command.VatCode is { Length: > MaxCode })
            {
                context.AddFailure("vatcode_receiver", "The vatcode receiver field must not be greater than 20 characters.");
            }

            if (command.FiscalCode is { Length: > MaxCode })
            {
                context.AddFailure("fiscalcode_receiver", "The fiscalcode receiver field must not be greater than 20 characters.");
            }
        });
    }
}
