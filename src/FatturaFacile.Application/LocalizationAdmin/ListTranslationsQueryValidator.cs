// <copyright file="ListTranslationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="ListTranslationsQuery"/>.</summary>
public sealed class ListTranslationsQueryValidator : AbstractValidator<ListTranslationsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListTranslationsQueryValidator"/> class.
    /// </summary>
    public ListTranslationsQueryValidator()
    {
        _ = RuleFor(q => q.Locale).NotEmpty().Must(LocaleCodes.IsSupported).WithMessage("The locale is not supported.").OverridePropertyName("locale");
        _ = RuleFor(q => q.Group).MaximumLength(100).OverridePropertyName("group");
        _ = RuleFor(q => q.Search).MaximumLength(200).OverridePropertyName("search");
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 200).OverridePropertyName("per_page");
    }
}
