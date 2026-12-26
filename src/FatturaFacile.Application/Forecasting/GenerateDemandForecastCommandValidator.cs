// <copyright file="GenerateDemandForecastCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Checks a demand forecast request.</summary>
public sealed class GenerateDemandForecastCommandValidator : AbstractValidator<GenerateDemandForecastCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GenerateDemandForecastCommandValidator"/> class.</summary>
    public GenerateDemandForecastCommandValidator()
    {
        _ = RuleFor(c => c.PeriodsAhead).InclusiveBetween(1, 12).OverridePropertyName("periods_ahead");
        _ = RuleFor(c => c.ServiceLevel).GreaterThan(0.5m).LessThan(1m).OverridePropertyName("service_level");
    }
}
