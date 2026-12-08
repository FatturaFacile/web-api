// <copyright file="GetStampDutyQuarterlyReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// Validates <see cref="GetStampDutyQuarterlyReportQuery"/>.
/// </summary>
public sealed class GetStampDutyQuarterlyReportQueryValidator : AbstractValidator<GetStampDutyQuarterlyReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetStampDutyQuarterlyReportQueryValidator"/> class.</summary>
    public GetStampDutyQuarterlyReportQueryValidator()
    {
        _ = RuleFor(q => q.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The year field is required.")
            .InclusiveBetween(TaxReportYears.Minimum, TaxReportYears.Maximum).WithMessage("The year field must be between 2000 and 2100.")
            .OverridePropertyName("year");
        _ = RuleFor(q => q.Quarter)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The quarter field is required.")
            .InclusiveBetween(1, 4).WithMessage("The quarter must be between 1 and 4.")
            .OverridePropertyName("quarter");
        _ = RuleFor(q => q.Format)
            .Must(TaxReportFormats.IsValid).WithMessage("The selected format is invalid.")
            .OverridePropertyName("format");
    }
}
