// <copyright file="UpsertTranslationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="UpsertTranslationCommand"/>.</summary>
public sealed class UpsertTranslationCommandValidator : AbstractValidator<UpsertTranslationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpsertTranslationCommandValidator"/> class.
    /// </summary>
    public UpsertTranslationCommandValidator()
    {
        _ = RuleFor(c => c.Key).Must(TranslationKeys.IsValid).WithMessage("The key is not valid.").OverridePropertyName("key");
        _ = RuleFor(c => c.Locale).NotEmpty().Must(LocaleCodes.IsSupported).WithMessage("The locale is not supported.").OverridePropertyName("locale");
        _ = RuleFor(c => c.Value).NotEmpty().MaximumLength(TranslationKeys.ValueMaxLength).OverridePropertyName("value");
    }
}
