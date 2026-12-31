// <copyright file="UpsertOverridesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="UpsertOverridesCommand"/>.</summary>
public sealed class UpsertOverridesCommandValidator : AbstractValidator<UpsertOverridesCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpsertOverridesCommandValidator"/> class.
    /// </summary>
    public UpsertOverridesCommandValidator()
    {
        _ = RuleFor(c => c.Overrides).NotEmpty().Must(o => o is null || o.Count <= 500).WithMessage("At most 500 texts.");
        _ = RuleForEach(c => c.Overrides).ChildRules(item =>
        {
            _ = item.RuleFor(i => i.ResourceKey).NotEmpty().MaximumLength(255);
            _ = item.RuleFor(i => i.LocaleCode).Must(l => CustomizerLocales.Find(l) is not null).WithMessage("The locale is not supported.");
            _ = item.RuleFor(i => i.Value).NotEmpty().MaximumLength(TranslationKeys.ValueMaxLength);
        });
    }
}
