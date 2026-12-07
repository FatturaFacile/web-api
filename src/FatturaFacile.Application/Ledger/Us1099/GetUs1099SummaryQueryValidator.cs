// <copyright file="GetUs1099SummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Validates <see cref="GetUs1099SummaryQuery"/> (Laravel "Us1099Controller@summary"): the year is required and between 2000 and
/// 2100.
/// </summary>
public sealed class GetUs1099SummaryQueryValidator : AbstractValidator<GetUs1099SummaryQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetUs1099SummaryQueryValidator"/> class.
    /// </summary>
    public GetUs1099SummaryQueryValidator()
    {
        _ = RuleFor(q => q.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The year field is required.")
            .InYearRange()
            .OverridePropertyName("year");
    }
}
