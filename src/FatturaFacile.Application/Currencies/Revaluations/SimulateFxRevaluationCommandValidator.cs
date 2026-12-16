// <copyright file="SimulateFxRevaluationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Currencies.Rates;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>Validates a simulation.</summary>
public sealed class SimulateFxRevaluationCommandValidator : AbstractValidator<SimulateFxRevaluationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateFxRevaluationCommandValidator"/> class.</summary>
    public SimulateFxRevaluationCommandValidator()
    {
        _ = RuleFor(c => c.PeriodEnd).NotNull().WithMessage("The period end field is required.").OverridePropertyName("period_end");
        _ = RuleFor(c => c.PeriodType)
            .NotEmpty().WithMessage("The period type field is required.")
            .Must(t => t is null || CurrencyRevaluationPeriodTypes.All.Contains(t, StringComparer.Ordinal)).WithMessage("The period type is not valid.")
            .OverridePropertyName("period_type");
        _ = RuleForEach(c => c.Currencies).Must(RateQueryRules.IsCurrency).WithMessage("The currency must be a three letter code.").OverridePropertyName("currencies");
    }
}
