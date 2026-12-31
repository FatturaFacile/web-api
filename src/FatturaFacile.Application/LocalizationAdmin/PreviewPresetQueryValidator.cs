// <copyright file="PreviewPresetQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="PreviewPresetQuery"/>.</summary>
public sealed class PreviewPresetQueryValidator : AbstractValidator<PreviewPresetQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewPresetQueryValidator"/> class.
    /// </summary>
    public PreviewPresetQueryValidator()
    {
        _ = RuleFor(q => q.Locale).Must(l => string.IsNullOrEmpty(l) || CustomizerLocales.Find(l) is not null).WithMessage("The locale is not supported.");
    }
}
