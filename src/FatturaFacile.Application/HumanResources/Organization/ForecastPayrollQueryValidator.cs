// <copyright file="ForecastPayrollQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Validates <see cref="ForecastPayrollQuery"/>.</summary>
public sealed class ForecastPayrollQueryValidator : AbstractValidator<ForecastPayrollQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ForecastPayrollQueryValidator"/> class.</summary>
    public ForecastPayrollQueryValidator()
    {
        _ = RuleFor(x => x.PeriodCode)
            .Matches(@"^\d{4}-(0[1-9]|1[0-2])\z")
            .When(x => x.PeriodCode is not null)
            .OverridePropertyName("period_code")
            .WithMessage("The period code field must match the format yyyy-MM.");
    }
}
