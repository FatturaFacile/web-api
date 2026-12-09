// <copyright file="SignWaiverCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// Validates a signed waiver (Laravel "SignWaiverRequest").
/// </summary>
public sealed class SignWaiverCommandValidator : AbstractValidator<SignWaiverCommand>
{
    private const decimal MinHeight = 40m;

    private const decimal MaxHeight = 250m;

    private const decimal MinWeight = 5m;

    private const decimal MaxWeight = 300m;

    private const int MaxMinors = 100;

    private const int MaxNameLength = 150;

    private const string Base64Png = "data:image/png;base64,";

    private const string Base64Jpeg = "data:image/jpeg;base64,";

    private static readonly SearchValues<char> Base64Characters = SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=");

    /// <summary>
    /// Initializes a new instance of the <see cref="SignWaiverCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public SignWaiverCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c.Signer!.Email)
            .EmailAddress()
            .WithMessage("The signer.email field must be a valid email address.")
            .When(c => !string.IsNullOrEmpty(c.Signer?.Email))
            .OverridePropertyName("signer.email");
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var today = DateOnly.FromDateTime(clock.UtcNow);
            CheckSigner(context, command.Signer, today);
            CheckMinors(context, command.Minors, today);
            CheckSignature(context, command.SignatureData);
            if (command.AcceptedRules is null)
            {
                context.AddFailure("accepted_rules", "The accepted rules field is required.");
            }
            else if (command.AcceptedRules is false)
            {
                context.AddFailure("accepted_rules", "The accepted rules field must be accepted.");
            }

            if (!string.IsNullOrEmpty(command.Locale) && !AdventureParksDefaults.WaiverLocales.Contains(command.Locale, StringComparer.Ordinal))
            {
                context.AddFailure("locale", "The selected locale is invalid.");
            }
        });
    }

    private static string Label(string name) => name.Replace('_', ' ');

    private static void Required(ValidationContext<SignWaiverCommand> context, string? value, string name, int max)
    {
        if (string.IsNullOrEmpty(value))
        {
            context.AddFailure(name, $"The {Label(name)} field is required.");
        }
        else if (value.Length > max)
        {
            context.AddFailure(name, $"The {Label(name)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void Measure(ValidationContext<SignWaiverCommand> context, decimal? value, string name, decimal min, decimal max)
    {
        if (value is null)
        {
            context.AddFailure(name, $"The {Label(name)} field is required.");
        }
        else if (value < min || value > max)
        {
            context.AddFailure(name, $"The {Label(name)} field must be between {min.ToString(CultureInfo.InvariantCulture)} and {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    private static void Before(ValidationContext<SignWaiverCommand> context, DateOnly? value, string name, DateOnly today, bool required)
    {
        if (value is null)
        {
            if (required)
            {
                context.AddFailure(name, $"The {Label(name)} field is required.");
            }
        }
        else if (value >= today)
        {
            context.AddFailure(name, $"The {Label(name)} field must be a date before today.");
        }
    }

    private static void CheckSigner(ValidationContext<SignWaiverCommand> context, WaiverSignerInput? signer, DateOnly today)
    {
        if (signer is null)
        {
            context.AddFailure("signer", "The signer field is required.");
            return;
        }

        Required(context, signer.FullName, "signer.full_name", MaxNameLength);
        Required(context, signer.FiscalCode, "signer.fiscal_code", 20);
        Required(context, signer.Phone, "signer.phone", Ticket.ContactPhoneMaxLength);
        if (string.IsNullOrEmpty(signer.Email))
        {
            context.AddFailure("signer.email", "The signer.email field is required.");
        }
        else if (signer.Email.Length > Ticket.ContactEmailMaxLength)
        {
            context.AddFailure("signer.email", "The signer.email field must not be greater than 190 characters.");
        }

        Before(context, signer.BirthDate, "signer.birth_date", today, required: false);
        Measure(context, signer.HeightCm, "signer.height_cm", MinHeight, MaxHeight);
        Measure(context, signer.WeightKg, "signer.weight_kg", MinWeight, MaxWeight);
    }

    private static void CheckMinors(ValidationContext<SignWaiverCommand> context, IReadOnlyList<WaiverMinorInput>? minors, DateOnly today)
    {
        if (minors is null)
        {
            return;
        }

        if (minors.Count > MaxMinors)
        {
            context.AddFailure("minors", "The minors field must not have more than 100 items.");
        }

        for (var index = 0; index < minors.Count; index++)
        {
            var path = string.Create(CultureInfo.InvariantCulture, $"minors.{index}");
            var minor = minors[index];
            Required(context, minor.FullName, path + ".full_name", MaxNameLength);
            Before(context, minor.BirthDate, path + ".birth_date", today, required: true);
            Measure(context, minor.HeightCm, path + ".height_cm", MinHeight, MaxHeight);
            Measure(context, minor.WeightKg, path + ".weight_kg", MinWeight, MaxWeight);
        }
    }

    private static void CheckSignature(ValidationContext<SignWaiverCommand> context, string? data)
    {
        if (string.IsNullOrEmpty(data))
        {
            context.AddFailure("signature_data", "The signature data field is required.");
            return;
        }

        if (data.Length > AdventureParksDefaults.SignatureMaxLength)
        {
            context.AddFailure("signature_data", "The signature data field must not be greater than 700000 characters.");
        }

        if (!IsImageDataUri(data))
        {
            context.AddFailure("signature_data", "The signature data field format is invalid.");
        }
    }

    private static bool IsImageDataUri(string data)
    {
        string? prefix = null;
        if (data.StartsWith(Base64Png, StringComparison.Ordinal))
        {
            prefix = Base64Png;
        }
        else if (data.StartsWith(Base64Jpeg, StringComparison.Ordinal))
        {
            prefix = Base64Jpeg;
        }

        return prefix is not null
            && data.Length > prefix.Length
            && data.AsSpan(prefix.Length).IndexOfAnyExcept(Base64Characters) < 0;
    }
}
