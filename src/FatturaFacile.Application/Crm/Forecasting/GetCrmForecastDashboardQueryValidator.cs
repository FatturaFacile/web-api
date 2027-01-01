// <copyright file="GetCrmForecastDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Validates <see cref="GetCrmForecastDashboardQuery"/>.</summary>
public sealed class GetCrmForecastDashboardQueryValidator : AbstractValidator<GetCrmForecastDashboardQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCrmForecastDashboardQueryValidator"/> class.</summary>
    public GetCrmForecastDashboardQueryValidator()
    {
        _ = RuleFor(q => q.Granularity).Must(v => v == null || string.Equals(v, "month", StringComparison.Ordinal) || string.Equals(v, "quarter", StringComparison.Ordinal)).OverridePropertyName("granularity").WithMessage("The granularity is not valid.");
        _ = RuleFor(q => q.Year).InclusiveBetween(2000, 2100).OverridePropertyName("year");
        _ = RuleFor(q => q.Quarter).InclusiveBetween(1, 4).OverridePropertyName("quarter");
        _ = RuleFor(q => q.Month).InclusiveBetween(1, 12).OverridePropertyName("month");
    }
}
