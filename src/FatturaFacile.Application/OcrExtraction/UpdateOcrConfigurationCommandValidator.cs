// <copyright file="UpdateOcrConfigurationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.OcrExtraction;
using FluentValidation;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Validates <see cref="UpdateOcrConfigurationCommand"/>.</summary>
public sealed partial class UpdateOcrConfigurationCommandValidator : AbstractValidator<UpdateOcrConfigurationCommand>
{
    private const int TimeoutMilliseconds = 1000;

    /// <summary>Initializes a new instance of the <see cref="UpdateOcrConfigurationCommandValidator"/> class.</summary>
    public UpdateOcrConfigurationCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            CheckProviders(command, context);
            if (command.AutoConfirmConfidenceThreshold is < 50 or > 100)
            {
                context.AddFailure("auto_confirm_confidence_threshold", "The auto confirm confidence threshold field must be between 50 and 100.");
            }

            foreach (var (name, settings) in command.ProviderSettings ?? new Dictionary<string, OcrProviderSettingsInput>(StringComparer.Ordinal))
            {
                CheckSettings(name, settings, context);
            }
        });
    }

    [GeneratedRegex("^[a-z+_]+$", RegexOptions.None, TimeoutMilliseconds)]
    private static partial Regex LanguagesRegex { get; }

    private static void CheckProviders(UpdateOcrConfigurationCommand command, FluentValidation.ValidationContext<UpdateOcrConfigurationCommand> context)
    {
        if (string.IsNullOrWhiteSpace(command.PrimaryProvider))
        {
            context.AddFailure("primary_provider", "The primary provider field is required.");
        }
        else if (!OcrProviders.All.Contains(command.PrimaryProvider, StringComparer.Ordinal))
        {
            context.AddFailure("primary_provider", "The selected primary provider is invalid.");
        }

        if (command.FallbackProvider is { } fallback)
        {
            if (!OcrProviders.All.Contains(fallback, StringComparer.Ordinal))
            {
                context.AddFailure("fallback_provider", "The selected fallback provider is invalid.");
            }
            else if (string.Equals(fallback, command.PrimaryProvider, StringComparison.Ordinal))
            {
                context.AddFailure("fallback_provider", "The fallback provider and primary provider must be different.");
            }
        }
    }

    private static void CheckSettings(string name, OcrProviderSettingsInput settings, FluentValidation.ValidationContext<UpdateOcrConfigurationCommand> context)
    {
        var prefix = "provider_settings." + name + ".";
        if (!OcrProviders.All.Contains(name, StringComparer.Ordinal))
        {
            context.AddFailure("provider_settings." + name, "The selected provider is invalid.");
            return;
        }

        if (settings.Endpoint is { } endpoint
            && (endpoint.Length > 255 || !Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https")))
        {
            context.AddFailure(prefix + "endpoint", "The endpoint field must be a valid http or https URL of at most 255 characters.");
        }

        if (settings.Model is { Length: > 100 })
        {
            context.AddFailure(prefix + "model", "The model field must not be greater than 100 characters.");
        }

        if (settings.ApiKey.Value is { Length: > 500 })
        {
            context.AddFailure(prefix + "api_key", "The api key field must not be greater than 500 characters.");
        }

        if (settings.Languages is { } languages && (languages.Length > 50 || !LanguagesRegex.IsMatch(languages)))
        {
            context.AddFailure(prefix + "languages", "The languages field format is invalid.");
        }
    }
}
