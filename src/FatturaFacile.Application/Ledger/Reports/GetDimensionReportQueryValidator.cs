// <copyright file="GetDimensionReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Validates <see cref="GetDimensionReportQuery"/> (Laravel "DimensionReportRequest"): the dimension is one of the three, the range is
/// required.
/// </summary>
public sealed class GetDimensionReportQueryValidator : AbstractValidator<GetDimensionReportQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetDimensionReportQueryValidator"/> class.
    /// </summary>
    public GetDimensionReportQueryValidator()
    {
        _ = RuleFor(q => q.Dimension)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The dimension field is required.")
            .Must(ReportDimensions.IsValid)
            .WithMessage("The selected dimension is invalid.")
            .OverridePropertyName("dimension");
        _ = RuleFor(q => q.From).NotNull().WithMessage("The from field is required.").OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The to field is required.")
            .Must((query, to) => query.From is null || to >= query.From)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
    }
}
