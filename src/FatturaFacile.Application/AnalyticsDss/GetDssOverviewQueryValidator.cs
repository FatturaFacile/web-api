// <copyright file="GetDssOverviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Validates <see cref="GetDssOverviewQuery"/>.</summary>
public sealed class GetDssOverviewQueryValidator : AbstractValidator<GetDssOverviewQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetDssOverviewQueryValidator"/> class.</summary>
    /// <param name="filter">The filter validator.</param>
    public GetDssOverviewQueryValidator(DssFilterInputValidator filter)
    {
        _ = RuleFor(q => q.Filter).SetValidator(filter).OverridePropertyName(string.Empty);
    }
}
