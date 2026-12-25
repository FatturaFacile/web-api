// <copyright file="RevenueComparisonQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Analytics;

/// <summary>Checks the year.</summary>
public sealed class RevenueComparisonQueryValidator : AbstractValidator<RevenueComparisonQuery>
{
    /// <summary>Initializes a new instance of the <see cref="RevenueComparisonQueryValidator"/> class.</summary>
    public RevenueComparisonQueryValidator()
    {
        _ = RuleFor(q => q.Year).Year();
    }
}
