// <copyright file="SaveSignatureTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ElectronicSignature;
using FluentValidation;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates <see cref="SaveSignatureTemplateCommand"/>.</summary>
public sealed class SaveSignatureTemplateCommandValidator : AbstractValidator<SaveSignatureTemplateCommand>
{
    private const int MaxName = 160;
    private const decimal MaxAmount = 999_999_999_999m;
    private const int MaxReminders = 5;
    private const int MaxReminderDay = 60;

    /// <summary>Initializes a new instance of the <see cref="SaveSignatureTemplateCommandValidator"/> class.</summary>
    public SaveSignatureTemplateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Name))
            {
                context.AddFailure("name", "The name field is required.");
            }
            else if (command.Name.Length > MaxName)
            {
                context.AddFailure("name", "The name field must not be greater than 160 characters.");
            }

            OneOf(context, "document_type", command.DocumentType, SignableTypes.All);
            OneOf(context, "required_level", command.RequiredLevel, SignatureLevels.All);
            OneOf(context, "jurisdiction", command.Jurisdiction, SignatureJurisdictions.All);
            OneOf(context, "routing_mode", command.RoutingMode, SignatureRoutingModes.All);
            CheckNumbers(command, context);
            if (command.IsActive is null)
            {
                context.AddFailure("is_active", "The is active field is required.");
            }
        });
    }

    private static void CheckNumbers(SaveSignatureTemplateCommand command, ValidationContext<SaveSignatureTemplateCommand> context)
    {
        if (command.ExpirationDays is not { } days)
        {
            context.AddFailure("expiration_days", "The expiration days field is required.");
        }
        else if (days is < 1 or > SignatureDefaults.MaxExpirationDays)
        {
            context.AddFailure("expiration_days", "The expiration days field must be between 1 and 90.");
        }

        if (command.ReminderDays is { } reminders)
        {
            if (reminders.Count > MaxReminders)
            {
                context.AddFailure("reminder_days", "The reminder days field must not have more than 5 items.");
            }

            for (var index = 0; index < reminders.Count; index++)
            {
                if (reminders[index] is < 1 or > MaxReminderDay)
                {
                    context.AddFailure(string.Create(CultureInfo.InvariantCulture, $"reminder_days.{index}"), "The reminder days must be between 1 and 60.");
                }
            }
        }

        if (command.MinAmount is { } amount && (amount < 0m || amount > MaxAmount))
        {
            context.AddFailure("min_amount", "The min amount field must be between 0 and 999999999999.");
        }

        if (command.AmountCurrency is { } currency)
        {
            if (currency.Length != 3)
            {
                context.AddFailure("amount_currency", "The amount currency field must be 3 characters.");
            }
            else if (!string.Equals(currency, "CHF", StringComparison.Ordinal) && !string.Equals(currency, "EUR", StringComparison.Ordinal))
            {
                context.AddFailure("amount_currency", "The selected amount currency is invalid.");
            }
        }
    }

    private static void OneOf(ValidationContext<SaveSignatureTemplateCommand> context, string key, string? value, IReadOnlyList<string> allowed)
    {
        if (string.IsNullOrEmpty(value))
        {
            context.AddFailure(key, $"The {key.Replace('_', ' ')} field is required.");
        }
        else if (!allowed.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(key, $"The selected {key.Replace('_', ' ')} is invalid.");
        }
    }
}
