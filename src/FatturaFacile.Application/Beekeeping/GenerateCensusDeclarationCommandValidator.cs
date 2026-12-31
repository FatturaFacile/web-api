// <copyright file="GenerateCensusDeclarationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="GenerateCensusDeclarationCommand"/>.
/// </summary>
public sealed class GenerateCensusDeclarationCommandValidator : AbstractValidator<GenerateCensusDeclarationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateCensusDeclarationCommandValidator"/> class.
    /// </summary>
    public GenerateCensusDeclarationCommandValidator()
    {
        _ = RuleFor(x => x.CensusYear).NotNull().OverridePropertyName("census_year").WithMessage("The census year field is required.");
        _ = RuleFor(x => x.CensusYear).InclusiveBetween(2000, 2100).OverridePropertyName("census_year");
        _ = RuleFor(x => x.Country)
            .Must(value => BeekeepingVocabulary.Countries.Contains(value, StringComparer.Ordinal))
            .OverridePropertyName("country")
            .WithMessage("The selected country is invalid.");
    }
}
