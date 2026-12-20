// <copyright file="SaveDocumentSigningSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.DocumentTrust;
using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="SaveDocumentSigningSettingsCommand"/>.</summary>
public sealed class SaveDocumentSigningSettingsCommandValidator : AbstractValidator<SaveDocumentSigningSettingsCommand>
{
    /// <summary>The longest certificate or key.</summary>
    public const int MaxPemLength = 20000;

    /// <summary>The longest passphrase.</summary>
    public const int MaxPassphraseLength = 255;

    /// <summary>Initializes a new instance of the <see cref="SaveDocumentSigningSettingsCommandValidator"/> class.</summary>
    public SaveDocumentSigningSettingsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var cades = string.Equals(command.Driver, SigningDrivers.Cades, StringComparison.Ordinal);
            if (string.IsNullOrWhiteSpace(command.Driver))
            {
                context.AddFailure("driver", "The driver field is required.");
            }
            else if (!SigningDrivers.All.Contains(command.Driver, StringComparer.Ordinal))
            {
                context.AddFailure("driver", "The selected driver is invalid.");
            }

            Pem(command.Certificate, "certificate", cades, context);
            Pem(command.PrivateKey, "private_key", cades, context);
            if (command.Passphrase is { } passphrase && passphrase.Length > MaxPassphraseLength)
            {
                context.AddFailure("passphrase", string.Create(CultureInfo.InvariantCulture, $"The passphrase field must not be greater than {MaxPassphraseLength} characters."));
            }
        });
    }

    private static void Pem(string? value, string field, bool required, ValidationContext<SaveDocumentSigningSettingsCommand> context)
    {
        var label = field.Replace('_', ' ');
        if (string.IsNullOrWhiteSpace(value))
        {
            if (required)
            {
                context.AddFailure(field, $"The {label} field is required when driver is cades.");
            }
        }
        else if (value.Length > MaxPemLength)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {label} field must not be greater than {MaxPemLength} characters."));
        }
    }
}
