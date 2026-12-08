// <copyright file="GetTaxWithholdingReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// Validates <see cref="GetTaxWithholdingReportQuery"/>.
/// </summary>
public sealed class GetTaxWithholdingReportQueryValidator : AbstractValidator<GetTaxWithholdingReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetTaxWithholdingReportQueryValidator"/> class.</summary>
    public GetTaxWithholdingReportQueryValidator()
    {
        _ = RuleFor(q => q.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The year field is required.")
            .InclusiveBetween(TaxReportYears.Minimum, TaxReportYears.Maximum).WithMessage("The year field must be between 2000 and 2100.")
            .OverridePropertyName("year");
        _ = RuleFor(q => q.Format)
            .Must(TaxReportFormats.IsValid).WithMessage("The selected format is invalid.")
            .OverridePropertyName("format");
    }
}
