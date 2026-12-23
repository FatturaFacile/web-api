// <copyright file="GetCrossBorderSummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Validates <see cref="GetCrossBorderSummaryQuery"/>.</summary>
public sealed class GetCrossBorderSummaryQueryValidator : AbstractValidator<GetCrossBorderSummaryQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCrossBorderSummaryQueryValidator"/> class.</summary>
    public GetCrossBorderSummaryQueryValidator()
    {
        _ = RuleFor(q => q.Year).InclusiveBetween(2000, 2100);
        _ = RuleFor(q => q.Quarter).InclusiveBetween(1, 4);
    }
}
