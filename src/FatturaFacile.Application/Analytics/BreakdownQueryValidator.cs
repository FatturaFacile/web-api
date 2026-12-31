// <copyright file="BreakdownQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Analytics;

/// <summary>Checks the year.</summary>
public sealed class BreakdownQueryValidator : AbstractValidator<BreakdownQuery>
{
    /// <summary>Initializes a new instance of the <see cref="BreakdownQueryValidator"/> class.</summary>
    public BreakdownQueryValidator()
    {
        _ = RuleFor(q => q.Year).Year();
    }
}
