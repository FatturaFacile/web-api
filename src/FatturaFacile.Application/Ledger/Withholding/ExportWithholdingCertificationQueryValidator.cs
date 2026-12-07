// <copyright file="ExportWithholdingCertificationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Validates <see cref="ExportWithholdingCertificationQuery"/>: the year is required and between 2000 and 2100.
/// </summary>
public sealed class ExportWithholdingCertificationQueryValidator : AbstractValidator<ExportWithholdingCertificationQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExportWithholdingCertificationQueryValidator"/> class.
    /// </summary>
    public ExportWithholdingCertificationQueryValidator()
    {
        _ = RuleFor(q => q.Year)
            .NotNull()
            .WithMessage("The year field is required.")
            .OverridePropertyName("year");
        _ = RuleFor(q => q.Year)
            .InclusiveBetween(CalculateTaxSettlementCommandValidator.MinYear, CalculateTaxSettlementCommandValidator.MaxYear)
            .When(q => q.Year is not null)
            .WithMessage($"The year field must be between {CalculateTaxSettlementCommandValidator.MinYear} and {CalculateTaxSettlementCommandValidator.MaxYear}.")
            .OverridePropertyName("year");
    }
}
