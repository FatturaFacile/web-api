// <copyright file="GetModelo390QueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Validates <see cref="GetModelo390Query"/>: the year is required and between 2000 and 2100.
/// </summary>
public sealed class GetModelo390QueryValidator : AbstractValidator<GetModelo390Query>
{
    private const int FirstYear = 2000;
    private const int LastYear = 2100;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetModelo390QueryValidator"/> class.
    /// </summary>
    public GetModelo390QueryValidator()
    {
        _ = RuleFor(q => q.Year)
            .NotNull()
            .WithMessage("The year field is required.")
            .OverridePropertyName("year");
        _ = RuleFor(q => q.Year)
            .Must(year => year >= FirstYear)
            .When(q => q.Year is not null)
            .WithMessage("The year field must be at least 2000.")
            .OverridePropertyName("year");
        _ = RuleFor(q => q.Year)
            .Must(year => year <= LastYear)
            .When(q => q.Year is not null)
            .WithMessage("The year field must not be greater than 2100.")
            .OverridePropertyName("year");
    }
}
