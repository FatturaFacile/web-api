// <copyright file="GetDeclarationOfIntentSummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Validates <see cref="GetDeclarationOfIntentSummaryQuery"/>: the year is required, an integer from 2000 to 2100.
/// </summary>
public sealed class GetDeclarationOfIntentSummaryQueryValidator : AbstractValidator<GetDeclarationOfIntentSummaryQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetDeclarationOfIntentSummaryQueryValidator"/> class.
    /// </summary>
    public GetDeclarationOfIntentSummaryQueryValidator()
    {
        _ = RuleFor(q => q.Year)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The year field is required.")
            .Must(value => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            .WithMessage("The year field must be an integer.")
            .Must(value => int.Parse(value!, NumberStyles.Integer, CultureInfo.InvariantCulture) is >= DeclarationOfIntent.MinYear and <= DeclarationOfIntent.MaxYear)
            .WithMessage("The year field must be between 2000 and 2100.")
            .OverridePropertyName("year");
    }
}
