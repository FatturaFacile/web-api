// <copyright file="SaveOaiSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="SaveOaiSettingsCommand"/>.</summary>
public sealed class SaveOaiSettingsCommandValidator : AbstractValidator<SaveOaiSettingsCommand>
{
    private const int TokenMin = 8;
    private const int TokenMax = 4000;
    private const int TimeoutMin = 5;
    private const int TimeoutMax = 120;

    /// <summary>Initializes a new instance of the <see cref="SaveOaiSettingsCommandValidator"/> class.</summary>
    public SaveOaiSettingsCommandValidator()
    {
        _ = RuleFor(c => c.Environment)
            .Must(v => OaiEnvironments.All.Contains(v, StringComparer.Ordinal))
            .When(c => c.Environment is not null)
            .WithMessage("The selected environment is invalid.")
            .OverridePropertyName("environment");
        _ = RuleFor(c => c.ApiToken)
            .Must(v => v!.Trim().Length is >= TokenMin and <= TokenMax)
            .When(c => !string.IsNullOrWhiteSpace(c.ApiToken))
            .WithMessage("The api token field must be between 8 and 4000 characters.")
            .OverridePropertyName("api_token");
        _ = RuleFor(c => c.TimeoutSeconds)
            .Must(v => v is >= TimeoutMin and <= TimeoutMax)
            .When(c => c.TimeoutSeconds is not null)
            .WithMessage("The timeout seconds field must be between 5 and 120.")
            .OverridePropertyName("timeout_seconds");
        _ = RuleFor(c => c.EnabledCountries)
            .Must(v => v!.Count is >= 1 and <= 4 && v.All(c => OaiCountries.Configurable.Contains(c, StringComparer.Ordinal)))
            .When(c => c.EnabledCountries is not null)
            .WithMessage("The selected enabled countries are invalid.")
            .OverridePropertyName("enabled_countries");
    }
}
