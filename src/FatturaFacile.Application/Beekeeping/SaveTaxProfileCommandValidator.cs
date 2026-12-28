// <copyright file="SaveTaxProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="SaveTaxProfileCommand"/>.
/// </summary>
public sealed class SaveTaxProfileCommandValidator : AbstractValidator<SaveTaxProfileCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveTaxProfileCommandValidator"/> class.
    /// </summary>
    public SaveTaxProfileCommandValidator()
    {
        _ = RuleFor(x => x.Country)
            .Must(value => BeekeepingVocabulary.Countries.Contains(value, StringComparer.Ordinal))
            .OverridePropertyName("country")
            .WithMessage("The selected country is invalid.");
        _ = RuleFor(x => x.Regime)
            .Must(value => BeekeepingVocabulary.TaxRegimes.Contains(value, StringComparer.Ordinal))
            .OverridePropertyName("regime")
            .WithMessage("The selected regime is invalid.");
        _ = RuleFor(x => x.AnnualTurnover).InclusiveBetween(0m, 999_999_999m).OverridePropertyName("annual_turnover");
        _ = RuleFor(x => x.CompensationOverrides)
            .Must(overrides => overrides!.Values.All(percent => percent is >= 0m and <= 30m))
            .When(x => x.CompensationOverrides is not null)
            .OverridePropertyName("compensation_overrides")
            .WithMessage("The compensation overrides must be between 0 and 30.");
    }
}
