// <copyright file="SaveRecordTranslationsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="SaveRecordTranslationsCommand"/>.</summary>
public sealed class SaveRecordTranslationsCommandValidator : AbstractValidator<SaveRecordTranslationsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveRecordTranslationsCommandValidator"/> class.
    /// </summary>
    public SaveRecordTranslationsCommandValidator()
    {
        _ = RuleFor(c => c.Translations)
            .NotEmpty()
            .Must((c, translations) => translations?.All(locale => IsValid(c.Resource, locale.Key, locale.Value)) != false)
            .When(c => TranslatableResources.FieldsOf(c.Resource).Count > 0)
            .WithMessage("The translations name supported locales and fields of the resource, with texts up to 5000 characters.")
            .OverridePropertyName("translations");
    }

    private static bool IsValid(string resource, string locale, IReadOnlyDictionary<string, string?>? fields) =>
        LocaleCodes.IsSupported(locale)
        && fields?.All(field => TranslatableResources.FieldsOf(resource).Contains(field.Key, StringComparer.Ordinal)
            && field.Value?.Length is null or <= TranslationKeys.ValueMaxLength) == true;
}
