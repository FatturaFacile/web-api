// <copyright file="GetNonProfitDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Validates <see cref="GetNonProfitDashboardQuery"/>.</summary>
public sealed class GetNonProfitDashboardQueryValidator : AbstractValidator<GetNonProfitDashboardQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetNonProfitDashboardQueryValidator"/> class.</summary>
    public GetNonProfitDashboardQueryValidator()
    {
        _ = RuleFor(x => x.Year).InclusiveBetween(2000, 2100).OverridePropertyName("year");
    }
}
