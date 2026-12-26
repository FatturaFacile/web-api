// <copyright file="GetConfidenceBandsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Checks a confidence band request.</summary>
public sealed class GetConfidenceBandsQueryValidator : AbstractValidator<GetConfidenceBandsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetConfidenceBandsQueryValidator"/> class.</summary>
    public GetConfidenceBandsQueryValidator()
    {
        _ = RuleFor(q => q.HorizonDays)
            .Must(v => v is null or ForecastingRules.ShortHorizonDays or ForecastingRules.LongHorizonDays)
            .WithMessage("The selected horizon days is invalid.")
            .OverridePropertyName("horizon_days");
    }
}
