// <copyright file="GetForecastAccuracyQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Checks the filters of the accuracy report.</summary>
public sealed class GetForecastAccuracyQueryValidator : AbstractValidator<GetForecastAccuracyQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetForecastAccuracyQueryValidator"/> class.</summary>
    public GetForecastAccuracyQueryValidator()
    {
        _ = RuleFor(q => q.Search).MaximumLength(100).OverridePropertyName("search");
    }
}
