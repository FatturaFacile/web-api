// <copyright file="GetStatutoryLookupsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;
using FluentValidation;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Validates <see cref="GetStatutoryLookupsQuery"/>.</summary>
public sealed class GetStatutoryLookupsQueryValidator : AbstractValidator<GetStatutoryLookupsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetStatutoryLookupsQueryValidator"/> class.</summary>
    public GetStatutoryLookupsQueryValidator()
    {
        _ = RuleFor(q => q.Locale)
            .Must(v => v is null || StatutoryVocabulary.Languages.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("locale")
            .WithMessage("The selected locale is invalid.");
    }
}
