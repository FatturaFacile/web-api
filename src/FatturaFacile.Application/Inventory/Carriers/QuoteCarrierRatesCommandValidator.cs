// <copyright file="QuoteCarrierRatesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Mail;
using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Validates <see cref="QuoteCarrierRatesCommand"/> (the legacy "QuoteShipmentRatesRequest").
/// </summary>
public sealed class QuoteCarrierRatesCommandValidator : AbstractValidator<QuoteCarrierRatesCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="QuoteCarrierRatesCommandValidator"/> class.
    /// </summary>
    public QuoteCarrierRatesCommandValidator()
    {
        this.BetweenInt(c => c.PackagesCount.Value, "packages_count", 1, 99);
        this.Between(c => c.GrossWeightKg.Value, "gross_weight_kg", min: 0m, max: null);
        _ = RuleFor(c => c.Recipient.Value)
            .NotNull()
            .WithMessage("The recipient field is required.")
            .OverridePropertyName("recipient");
        _ = When(c => c.Recipient.Value is not null, () => RuleFor(c => c.Recipient.Value!).Custom((recipient, context) => CheckRecipient(recipient, context)));
    }

    private static void CheckRecipient(CarrierRecipient recipient, ValidationContext<QuoteCarrierRatesCommand> context)
    {
        Text(context, "recipient.name", recipient.Name, 150, required: true);
        Text(context, "recipient.address", recipient.Address, 255, required: true);
        Text(context, "recipient.city", recipient.City, 100, required: true);
        Text(context, "recipient.postal_code", recipient.PostalCode, 20, required: true);
        if (string.IsNullOrEmpty(recipient.Country))
        {
            context.AddFailure("recipient.country", "The recipient.country field is required.");
        }
        else if (recipient.Country.Length != 2)
        {
            context.AddFailure("recipient.country", "The recipient.country field must be 2 characters.");
        }

        Text(context, "recipient.phone", recipient.Phone, 50, required: false);
        if (!string.IsNullOrEmpty(recipient.Email) && !IsEmail(recipient.Email))
        {
            context.AddFailure("recipient.email", "The recipient.email field must be a valid email address.");
        }
    }

    private static void Text(ValidationContext<QuoteCarrierRatesCommand> context, string name, string? value, int max, bool required)
    {
        if (string.IsNullOrEmpty(value))
        {
            if (required)
            {
                context.AddFailure(name, $"The {name} field is required.");
            }
        }
        else if (value.Length > max)
        {
            context.AddFailure(name, $"The {name} field must not be greater than {max.ToString(System.Globalization.CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static bool IsEmail(string value) =>
        MailAddress.TryCreate(value, out var address) && string.Equals(address.Address, value, StringComparison.Ordinal) && address.Host.Contains('.', StringComparison.Ordinal);
}
