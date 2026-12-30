// <copyright file="SaveChannelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="SaveChannelCommand"/>.</summary>
public sealed class SaveChannelCommandValidator : AbstractValidator<SaveChannelCommand>
{
    private const int MaxValueLength = 500;

    private const int MaxHostLength = 253;

    private const int MaxSenderNameLength = 100;

    private const int MaxPort = 65535;

    /// <summary>Initializes a new instance of the <see cref="SaveChannelCommandValidator"/> class.</summary>
    public SaveChannelCommandValidator()
    {
        _ = RuleFor(c => c.Input.Driver).Must((c, v) => v is not null && CommunicationDrivers.For(c.Channel).Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("driver").WithMessage("Unsupported driver for this channel.");
        _ = RuleFor(c => c).Custom(CheckCredentials);
    }

    private static string? Problem(string driver, string key, string value)
    {
        return key switch
        {
            _ when !string.Equals(driver, CommunicationDrivers.Smtp, StringComparison.Ordinal) || value.Length == 0 => null,
            CommunicationCredentials.Host when value.Length > MaxHostLength => "The host is too long.",
            CommunicationCredentials.Port when !int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var port) || port is < 1 or > MaxPort => "The port is not valid.",
            CommunicationCredentials.Encryption when !string.Equals(value, "tls", StringComparison.Ordinal) => "Only tls (STARTTLS) is supported.",
            CommunicationCredentials.FromAddress when !CommunicationRules.IsRecipient(CommunicationChannelCodes.Email, value) => "The sender address is not valid.",
            CommunicationCredentials.FromName when value.Length > MaxSenderNameLength || value.AsSpan().IndexOfAny('\r', '\n') >= 0 => "The sender name is not valid.",
            _ => null,
        };
    }

    private static void CheckCredentials(SaveChannelCommand command, ValidationContext<SaveChannelCommand> context)
    {
        var driver = command.Input.Driver ?? string.Empty;
        var keys = CommunicationCredentials.For(driver);
        foreach (var (key, value) in command.Input.Credentials ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal))
        {
            var property = "credentials." + key;
            if (!keys.Contains(key, StringComparer.Ordinal))
            {
                context.AddFailure(property, "The driver has no credential with this name.");
            }
            else if (!CommunicationRules.IsScalar(value, MaxValueLength))
            {
                context.AddFailure(property, "Send a text or a number of at most 500 characters.");
            }
            else if (value.ValueKind != JsonValueKind.Null && Problem(driver, key, value.ToString()) is { } problem)
            {
                context.AddFailure(property, problem);
            }
        }
    }
}
