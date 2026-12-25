// <copyright file="SaveIntercompanyPeriodRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="SaveIntercompanyPeriodRateCommand"/>.
/// </summary>
public sealed class SaveIntercompanyPeriodRateCommandValidator : AbstractValidator<SaveIntercompanyPeriodRateCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveIntercompanyPeriodRateCommandValidator"/> class.
    /// </summary>
    public SaveIntercompanyPeriodRateCommandValidator()
    {
        _ = RuleFor(c => c.Currency)
            .NotNull().WithMessage("The currency field is required.")
            .Must(v => v is null || (v.Length == 3 && v.All(char.IsAsciiLetter))).WithMessage("The currency field must be 3 letters.")
            .OverridePropertyName("currency");
        _ = RuleFor(c => c.RateType)
            .NotNull().WithMessage("The rate type field is required.")
            .Must(v => v is null || IntercompanyVocabulary.RateTypes.Contains(v, StringComparer.Ordinal)).WithMessage("The selected rate type is invalid.")
            .OverridePropertyName("rate_type");
        _ = RuleFor(c => c.PeriodEnd)
            .NotNull().WithMessage("The period end field is required.")
            .OverridePropertyName("period_end");
        _ = RuleFor(c => c.Rate)
            .NotNull().WithMessage("The rate field is required.")
            .Must(v => v is null or <= 100_000m).WithMessage("The rate field must not be greater than 100000.")
            .OverridePropertyName("rate");
        _ = RuleFor(c => c.Note)
            .Must(v => v is null || v.Length <= 500).WithMessage("The note field must not be greater than 500 characters.")
            .OverridePropertyName("note");
    }
}
