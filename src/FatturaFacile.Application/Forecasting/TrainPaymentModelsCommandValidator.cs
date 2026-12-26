// <copyright file="TrainPaymentModelsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Checks a training request.</summary>
public sealed class TrainPaymentModelsCommandValidator : AbstractValidator<TrainPaymentModelsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TrainPaymentModelsCommandValidator"/> class.</summary>
    public TrainPaymentModelsCommandValidator()
    {
        _ = RuleFor(c => c.HalfLifeDays).InclusiveBetween(7, 365).OverridePropertyName("half_life_days");
        _ = RuleFor(c => c.LookbackMonths).InclusiveBetween(6, 60).OverridePropertyName("lookback_months");
    }
}
