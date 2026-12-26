// <copyright file="ListDemandForecastsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Checks the filters of the replenishment grid.</summary>
public sealed class ListDemandForecastsQueryValidator : AbstractValidator<ListDemandForecastsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDemandForecastsQueryValidator"/> class.</summary>
    public ListDemandForecastsQueryValidator()
    {
        _ = RuleFor(q => q.Search).MaximumLength(100).OverridePropertyName("search");
    }
}
