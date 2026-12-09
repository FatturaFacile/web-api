// <copyright file="EvaluateCustomsOriginCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// Validates <see cref="EvaluateCustomsOriginCommand"/> with the rules of Laravel "EvaluateCustomsOriginRequest".
/// </summary>
public sealed class EvaluateCustomsOriginCommandValidator : AbstractValidator<EvaluateCustomsOriginCommand>
{
    private const int AuthorizationMaxLength = 50;

    private static readonly string[] Locales = ["it", "de", "fr", "en"];

    /// <summary>
    /// Initializes a new instance of the <see cref="EvaluateCustomsOriginCommandValidator"/> class.
    /// </summary>
    public EvaluateCustomsOriginCommandValidator()
    {
        _ = RuleFor(c => c.Locale)
            .Must(locale => Locales.Contains(locale, StringComparer.Ordinal))
            .WithMessage("The selected locale is invalid.")
            .When(c => c.Locale is not null)
            .OverridePropertyName("locale");
        _ = RuleFor(c => c.CustomsAuthNumber)
            .MaximumLength(AuthorizationMaxLength)
            .WithMessage($"The customs auth number field must not be greater than {AuthorizationMaxLength} characters.")
            .OverridePropertyName("customs_auth_number");
    }
}
