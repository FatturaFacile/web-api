// <copyright file="PreviewYearEndQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates <see cref="PreviewYearEndQuery"/>.</summary>
public sealed class PreviewYearEndQueryValidator : AbstractValidator<PreviewYearEndQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewYearEndQueryValidator"/> class.</summary>
    public PreviewYearEndQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) => YearEndChecks.Validate(query.Input, context));
    }
}
