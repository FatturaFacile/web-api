// <copyright file="ListDictionaryEntriesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="ListDictionaryEntriesQuery"/>.</summary>
public sealed class ListDictionaryEntriesQueryValidator : AbstractValidator<ListDictionaryEntriesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListDictionaryEntriesQueryValidator"/> class.
    /// </summary>
    public ListDictionaryEntriesQueryValidator()
    {
        _ = RuleFor(q => q.Search).MaximumLength(200);
        _ = RuleFor(q => q.Key).MaximumLength(255);
        _ = RuleFor(q => q.ModuleScope).MaximumLength(60);
        _ = RuleFor(q => q.Locale).Must(l => string.IsNullOrEmpty(l) || CustomizerLocales.Find(l) is not null).WithMessage("The locale is not supported.");
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1);
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 200);
    }
}
