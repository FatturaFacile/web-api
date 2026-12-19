// <copyright file="CreateSignatureEnvelopeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.ValueObjects;
using FluentValidation;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates <see cref="CreateSignatureEnvelopeCommand"/>.</summary>
public sealed partial class CreateSignatureEnvelopeCommandValidator : AbstractValidator<CreateSignatureEnvelopeCommand>
{
    private const int MaxFileBytes = 15360 * 1024;
    private const decimal MaxAmount = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="CreateSignatureEnvelopeCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public CreateSignatureEnvelopeCommandValidator(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            CheckDocument(command, context);
            CheckEnvelope(command, context, clock.GetUtcNow().UtcDateTime);
            CheckRecipients(command, context);
        });
    }

    [GeneratedRegex(@"^\+[1-9]\d{6,14}$", RegexOptions.None, matchTimeoutMilliseconds: 250)]
    private static partial Regex PhonePattern { get; }

    private static void CheckDocument(CreateSignatureEnvelopeCommand command, ValidationContext<CreateSignatureEnvelopeCommand> context)
    {
        var upload = string.Equals(command.SignableType, SignableTypes.Upload, StringComparison.Ordinal);
        if (string.IsNullOrEmpty(command.SignableType))
        {
            context.AddFailure("signable_type", "The signable type field is required.");
        }
        else if (!SignableTypes.All.Contains(command.SignableType, StringComparer.Ordinal))
        {
            context.AddFailure("signable_type", "The selected signable type is invalid.");
        }

        if (!upload && command.SignableId is null)
        {
            context.AddFailure("signable_id", "The signable id field is required.");
        }

        if (upload && command.File is null)
        {
            context.AddFailure("file", "The file field is required.");
        }

        if (command.File is { Content.Length: > MaxFileBytes })
        {
            context.AddFailure("file", "The file field must not be greater than 15360 kilobytes.");
        }

        if (command.Amount is { } amount && (amount < 0m || amount > MaxAmount))
        {
            context.AddFailure("amount", "The amount field must be between 0 and 999999999999.");
        }

        if (command.Currency is { Length: not 3 })
        {
            context.AddFailure("currency", "The currency field must be 3 characters.");
        }
    }

    private static void CheckEnvelope(CreateSignatureEnvelopeCommand command, ValidationContext<CreateSignatureEnvelopeCommand> context, DateTime now)
    {
        CheckLength(context, "title", command.Title, 200);
        CheckLength(context, "subject", command.Subject, 200);
        CheckLength(context, "message", command.Message, 2000);
        OneOf(context, "required_level", command.RequiredLevel, SignatureLevels.All, required: true);
        OneOf(context, "jurisdiction", command.Jurisdiction, SignatureJurisdictions.All, required: true);
        OneOf(context, "routing_mode", command.RoutingMode, SignatureRoutingModes.All, required: false);
        if (command.ExpirationDays is { } days && (days < 1 || days > SignatureDefaults.MaxExpirationDays))
        {
            context.AddFailure("expiration_days", "The expiration days field must be between 1 and 90.");
        }

        if (command.ExpiresAt is { } expires && expires <= now)
        {
            context.AddFailure("expires_at", "The expires at field must be a date after now.");
        }

        if (command.ReminderDays is { } reminders)
        {
            if (reminders.Count > 5)
            {
                context.AddFailure("reminder_days", "The reminder days field must not have more than 5 items.");
            }

            for (var index = 0; index < reminders.Count; index++)
            {
                if (reminders[index] is < 1 or > 60)
                {
                    context.AddFailure(string.Create(CultureInfo.InvariantCulture, $"reminder_days.{index}"), "The reminder days must be between 1 and 60.");
                }
            }
        }

        if (command.Locale is { } locale && LocaleCode.ResolveBestMatch(locale) is null)
        {
            context.AddFailure("locale", "The selected locale is invalid.");
        }
    }

    private static void CheckRecipients(CreateSignatureEnvelopeCommand command, ValidationContext<CreateSignatureEnvelopeCommand> context)
    {
        if (command.Recipients is not { Count: > 0 } recipients)
        {
            context.AddFailure("recipients", "The recipients field is required.");
            return;
        }

        if (recipients.Count > SignatureDefaults.MaxRecipients)
        {
            context.AddFailure("recipients", "The recipients field must not have more than 20 items.");
        }

        for (var index = 0; index < recipients.Count; index++)
        {
            CheckRecipient(recipients[index], string.Create(CultureInfo.InvariantCulture, $"recipients.{index}"), context);
        }
    }

    private static void CheckRecipient(SignatureRecipientInput recipient, string path, ValidationContext<CreateSignatureEnvelopeCommand> context)
    {
        if (string.IsNullOrWhiteSpace(recipient.FullName))
        {
            context.AddFailure(path + ".full_name", "The full name field is required.");
        }
        else
        {
            CheckLength(context, path + ".full_name", recipient.FullName, 160);
        }

        if (string.IsNullOrWhiteSpace(recipient.Email))
        {
            context.AddFailure(path + ".email", "The email field is required.");
        }
        else if (recipient.Email.Length > 190 || !new EmailAddressAttribute().IsValid(recipient.Email.Trim()))
        {
            context.AddFailure(path + ".email", "The email field must be a valid email address.");
        }

        if (!string.IsNullOrEmpty(recipient.Phone) && !PhonePattern.IsMatch(recipient.Phone))
        {
            context.AddFailure(path + ".phone", "The phone field format is invalid.");
        }

        OneOf(context, path + ".role", recipient.Role, SignatureRecipientRoles.All, required: false);
        OneOf(context, path + ".auth_method", recipient.AuthMethod, SignatureAuthMethods.All, required: false);
        if (recipient.SigningOrder is { } order && (order < 1 || order > 50))
        {
            context.AddFailure(path + ".signing_order", "The signing order field must be between 1 and 50.");
        }

        if (recipient.Identity is { } identity)
        {
            CheckLength(context, path + ".identity_metadata.fiscal_code", identity.FiscalCode, 32);
            CheckLength(context, path + ".identity_metadata.ahv_number", identity.AhvNumber, 32);
            if (identity.Country is { Length: not 2 })
            {
                context.AddFailure(path + ".identity_metadata.country", "The country field must be 2 characters.");
            }
        }

        if (recipient.SignatureBox is { } box)
        {
            CheckBox(box, path + ".signature_box", context);
        }
    }

    private static void CheckBox(SignatureBox box, string path, ValidationContext<CreateSignatureEnvelopeCommand> context)
    {
        if (box.Page is not { } page)
        {
            context.AddFailure(path + ".page", "The page field is required.");
        }
        else if (page is < 1 or > 1000)
        {
            context.AddFailure(path + ".page", "The page field must be between 1 and 1000.");
        }

        Range(context, path + ".x", box.X, 0d, 1d);
        Range(context, path + ".y", box.Y, 0d, 1d);
        Range(context, path + ".width", box.Width, 0.05d, 1d);
        Range(context, path + ".height", box.Height, 0.03d, 1d);
    }

    private static string Name(string key) => key[(key.LastIndexOf('.', StringComparison.Ordinal) + 1)..];

    private static void Range(ValidationContext<CreateSignatureEnvelopeCommand> context, string key, double? value, double min, double max)
    {
        if (value is not { } number)
        {
            context.AddFailure(key, $"The {Name(key)} field is required.");
        }
        else if (number < min || number > max)
        {
            context.AddFailure(key, string.Create(CultureInfo.InvariantCulture, $"The {Name(key)} field must be between {min} and {max}."));
        }
    }

    private static void CheckLength(ValidationContext<CreateSignatureEnvelopeCommand> context, string key, string? value, int maximum)
    {
        if (value is not null && value.Length > maximum)
        {
            context.AddFailure(key, string.Create(CultureInfo.InvariantCulture, $"The {Name(key).Replace('_', ' ')} field must not be greater than {maximum} characters."));
        }
    }

    private static void OneOf(ValidationContext<CreateSignatureEnvelopeCommand> context, string key, string? value, IReadOnlyList<string> allowed, bool required)
    {
        if (string.IsNullOrEmpty(value))
        {
            if (required)
            {
                context.AddFailure(key, $"The {Name(key).Replace('_', ' ')} field is required.");
            }
        }
        else if (!allowed.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(key, $"The selected {Name(key).Replace('_', ' ')} is invalid.");
        }
    }
}
