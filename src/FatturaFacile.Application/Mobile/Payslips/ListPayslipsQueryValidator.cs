// <copyright file="ListPayslipsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Mobile;
using FluentValidation;

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// Validates <see cref="ListPayslipsQuery"/>.
/// </summary>
public sealed class ListPayslipsQueryValidator : AbstractValidator<ListPayslipsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPayslipsQueryValidator"/> class.</summary>
    public ListPayslipsQueryValidator()
    {
        _ = RuleFor(q => q.Type)
            .Must(value => PayslipDocumentTypes.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected type is invalid.")
            .When(q => q.Type is not null);
        _ = RuleFor(q => q.Year)
            .InclusiveBetween(2000, 2100)
            .WithMessage("The year field must be between 2000 and 2100.")
            .When(q => q.Year is not null);
        _ = RuleFor(q => q.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("The page field must be at least 1.");
        _ = RuleFor(q => q.PerPage)
            .InclusiveBetween(1, GridRequest.MaxPerPage)
            .WithMessage("The per page field must be between 1 and 200.")
            .OverridePropertyName("per_page");
    }
}
