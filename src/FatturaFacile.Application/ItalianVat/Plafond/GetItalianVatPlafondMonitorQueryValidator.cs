// <copyright file="GetItalianVatPlafondMonitorQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Validates <see cref="GetItalianVatPlafondMonitorQuery"/>.
/// </summary>
public sealed class GetItalianVatPlafondMonitorQueryValidator : AbstractValidator<GetItalianVatPlafondMonitorQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetItalianVatPlafondMonitorQueryValidator"/> class.
    /// </summary>
    public GetItalianVatPlafondMonitorQueryValidator()
    {
        _ = RuleFor(q => q.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The year field is required.")
            .InclusiveBetween(DeclarationOfIntent.MinYear, DeclarationOfIntent.MaxYear).WithMessage("The year field must be between 2000 and 2100.")
            .OverridePropertyName("year");
    }
}
